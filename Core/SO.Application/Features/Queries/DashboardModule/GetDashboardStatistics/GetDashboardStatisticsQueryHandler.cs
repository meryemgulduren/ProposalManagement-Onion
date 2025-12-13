using MediatR;
using SO.Application.DTOs.Dashboard;
using SO.Application.Features.Queries.DashboardModule.GetDashboardStatistics;
using SO.Application.Abstractions.Services.ProposalModule;
using SO.Application.Abstractions.Services.AccountModule;
using SO.Application.DTOs.ProposalModule.Proposal;
using SO.Application.DTOs.AccountModule.Account;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using SO.Domain.Enums;

namespace SO.Application.Features.Queries.DashboardModule.GetDashboardStatistics
{
    public class GetDashboardStatisticsQueryHandler : IRequestHandler<GetDashboardStatisticsQueryRequest, GetDashboardStatisticsQueryResponse>
    {
        private readonly IProposalService _proposalService;
        private readonly IAccountService _accountService;
        private readonly ILogger<GetDashboardStatisticsQueryHandler> _logger;

        public GetDashboardStatisticsQueryHandler(IProposalService proposalService, IAccountService accountService, ILogger<GetDashboardStatisticsQueryHandler> logger)
        {
            _proposalService = proposalService;
            _accountService = accountService;
            _logger = logger;
        }

        public async Task<GetDashboardStatisticsQueryResponse> Handle(GetDashboardStatisticsQueryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Starting dashboard statistics generation for user: {UserId}, IsAdmin: {IsAdmin}", 
                    request.CurrentUserId, request.IsAdmin);

                // Kullanıcıya göre veri filtreleme
                var allProposals = await _proposalService.GetAllProposalsAsync();
                var allAccounts = await _accountService.GetAllAccountsAsync();

                // Dashboard'da sadece kullanıcının kendi verilerini göster
                var userProposals = allProposals?.Where(p => p.CreatedById == request.CurrentUserId).ToList() ?? new List<ListProposal>();
                var userAccounts = allAccounts?.Where(a => a.CreatedById == request.CurrentUserId).ToList() ?? new List<ListAccount>();

                _logger.LogInformation($"Retrieved {userProposals.Count} user proposals and {userAccounts.Count} user accounts");

                var dashboardStats = new DashboardStatisticsDto
                {
                    DraftProposalsCount = userProposals.Count(p => IsStatus(p, ProposalStatus.Draft)),
                    SentProposalsCount = userProposals.Count(p => IsStatus(p, ProposalStatus.Sent)),
                    ApprovedProposalsCount = userProposals.Count(p => IsStatus(p, ProposalStatus.Approved)),
                    RejectedProposalsCount = userProposals.Count(p => IsStatus(p, ProposalStatus.Rejected)),
                    CancelledProposalsCount = userProposals.Count(p => IsStatus(p, ProposalStatus.Cancelled)),
                    TotalRevenue = userProposals.Sum(p => p.TotalAmount),
                    BusinessActivities = await GenerateBusinessActivitiesAsync(userProposals, userAccounts)
                };

                var commercialProposals = userProposals.Where(IsCommercialProposal).ToList();
                var commercialWins = commercialProposals.Count(p => IsStatus(p, ProposalStatus.Approved));
                var commercialValidDeals = commercialProposals.Count(p =>
                    IsStatus(p, ProposalStatus.Approved, ProposalStatus.Sent, ProposalStatus.Rejected));

                dashboardStats.CommercialWonCount = commercialWins;
                dashboardStats.CommercialValidDealsCount = commercialValidDeals;

                dashboardStats.CommercialConversionRate = CalculateConversionRate(commercialWins, commercialValidDeals);
                dashboardStats.CommercialConversionLevel = GetConversionLevel(dashboardStats.CommercialConversionRate);
                dashboardStats.CommercialConversionMessage = GetConversionMessage(dashboardStats.CommercialConversionRate);

                var totalProposals = dashboardStats.DraftProposalsCount + dashboardStats.SentProposalsCount + dashboardStats.ApprovedProposalsCount + dashboardStats.RejectedProposalsCount + dashboardStats.CancelledProposalsCount;
                _logger.LogInformation($"Generated dashboard stats: {totalProposals} proposals (Draft:{dashboardStats.DraftProposalsCount}, Sent:{dashboardStats.SentProposalsCount}, Approved:{dashboardStats.ApprovedProposalsCount}, Rejected:{dashboardStats.RejectedProposalsCount}, Cancelled:{dashboardStats.CancelledProposalsCount}), {dashboardStats.BusinessActivities.Count} activities");

                return new GetDashboardStatisticsQueryResponse
                {
                    Statistics = dashboardStats
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard statistics");
                // Hata durumunda boş istatistik döndür
                return new GetDashboardStatisticsQueryResponse
                {
                    Statistics = new DashboardStatisticsDto()
                };
            }
        }

        private async Task<List<BusinessActivityItem>> GenerateBusinessActivitiesAsync(IEnumerable<ListProposal> proposals, IEnumerable<ListAccount> accounts)
        {
            var activities = new List<BusinessActivityItem>();
            var now = DateTime.UtcNow;

            _logger.LogInformation($"GenerateBusinessActivitiesAsync started. Proposals: {proposals?.Count() ?? 0}, Accounts: {accounts?.Count() ?? 0}");

            try
            {
                if (proposals != null && proposals.Any())
                {
                    _logger.LogInformation($"Processing {proposals.Count()} proposals for business activities");

                    // Son oluşturulan proposal'lar (en son 5 tane)
                    var recentProposals = proposals
                        .OrderByDescending(p => p.CreatedDate)
                        .Take(5);

                    _logger.LogInformation($"Found {recentProposals.Count()} recent proposals");

                    foreach (var proposal in recentProposals)
                    {
                        var timeAgo = GetTimeAgo(proposal.CreatedDate, now);
                        var activity = new BusinessActivityItem
                        {
                            Id = proposal.Id.ToString(),
                            Title = $"Teklif Oluşturuldu: {proposal.ProposalName}",
                            Description = $"{proposal.CompanyName} şirketi için yeni teklif {proposal.Status} durumuyla oluşturuldu",
                            IconClass = "fas fa-file-contract",
                            IconColor = "bg-primary",
                            ActivityDate = proposal.CreatedDate,
                            TimeAgo = timeAgo,
                            ActivityType = "Teklif",
                            RelatedEntityName = proposal.ProposalName,
                            Status = "Oluşturuldu",
                            UserName = proposal.PreparedBy ?? "System"
                        };
                        
                        activities.Add(activity);
                        _logger.LogInformation($"Added activity: {activity.Title} for {activity.RelatedEntityName}");
                    }

                    // Son güncellenen proposal'lar (en son 3 tane)
                    var updatedProposals = proposals
                        .Where(p => p.UpdatedDate.HasValue && p.UpdatedDate != p.CreatedDate)
                        .OrderByDescending(p => p.UpdatedDate)
                        .Take(3);

                    _logger.LogInformation($"Found {updatedProposals.Count()} updated proposals");

                    foreach (var proposal in updatedProposals)
                    {
                        var timeAgo = GetTimeAgo(proposal.UpdatedDate.Value, now);
                        var activity = new BusinessActivityItem
                        {
                            Id = proposal.Id.ToString(),
                            Title = $"Teklif Güncellendi: {proposal.ProposalName}",
                            Description = $"{proposal.CompanyName} şirketi için teklif güncellendi. Mevcut durum: {proposal.Status}",
                            IconClass = "fas fa-edit",
                            IconColor = "bg-info",
                            ActivityDate = proposal.UpdatedDate.Value,
                            TimeAgo = timeAgo,
                            ActivityType = "Teklif",
                            RelatedEntityName = proposal.ProposalName,
                            Status = "Güncellendi",
                            UserName = proposal.PreparedBy ?? "System"
                        };
                        
                        activities.Add(activity);
                        _logger.LogInformation($"Added activity: {activity.Title} for {activity.RelatedEntityName}");
                    }

                    // Onaylanan proposal'lar (en son 2 tane)
                    var approvedProposals = proposals
                        .Where(p => p.Status == "Approved")
                        .OrderByDescending(p => p.UpdatedDate ?? p.CreatedDate)
                        .Take(2);

                    _logger.LogInformation($"Found {approvedProposals.Count()} approved proposals");

                    foreach (var proposal in approvedProposals)
                    {
                        var approvalDate = proposal.UpdatedDate ?? proposal.CreatedDate;
                        var timeAgo = GetTimeAgo(approvalDate, now);
                        var activity = new BusinessActivityItem
                        {
                            Id = proposal.Id.ToString(),
                            Title = $"Proposal Approved: {proposal.ProposalName}",
                            Description = $"Proposal for {proposal.CompanyName} has been approved",
                            IconClass = "fas fa-check-circle",
                            IconColor = "bg-success",
                            ActivityDate = approvalDate,
                            TimeAgo = timeAgo,
                            ActivityType = "Teklif",
                            RelatedEntityName = proposal.ProposalName,
                            Status = "Approved",
                            UserName = proposal.PreparedBy ?? "System"
                        };
                        
                        activities.Add(activity);
                        _logger.LogInformation($"Added activity: {activity.Title} for {activity.RelatedEntityName}");
                    }

                    // Draft proposal'lar (en son 2 tane)
                    var draftProposals = proposals
                        .Where(p => p.Status == "Draft")
                        .OrderByDescending(p => p.CreatedDate)
                        .Take(2);

                    _logger.LogInformation($"Found {draftProposals.Count()} draft proposals");

                    foreach (var proposal in draftProposals)
                    {
                        var timeAgo = GetTimeAgo(proposal.CreatedDate, now);
                        var activity = new BusinessActivityItem
                        {
                            Id = proposal.Id.ToString(),
                            Title = $"Taslak Teklif: {proposal.ProposalName}",
                            Description = $"{proposal.CompanyName} şirketi için taslak teklif incelemeye hazır",
                            IconClass = "fas fa-clock",
                            IconColor = "bg-warning",
                            ActivityDate = proposal.CreatedDate,
                            TimeAgo = timeAgo,
                            ActivityType = "Teklif",
                            RelatedEntityName = proposal.ProposalName,
                            Status = "Taslak",
                            UserName = proposal.PreparedBy ?? "System"
                        };
                        
                        activities.Add(activity);
                        _logger.LogInformation($"Added activity: {activity.Title} for {activity.RelatedEntityName}");
                    }
                }
                else
                {
                    _logger.LogWarning("No proposals found in database");
                }

                if (accounts != null && accounts.Any())
                {
                    _logger.LogInformation($"Processing {accounts.Count()} accounts for business activities");

                    // Yeni eklenen müşteriler (en son 3 tane)
                    var newAccounts = accounts
                        .OrderByDescending(a => a.CreatedDate)
                        .Take(3);

                    _logger.LogInformation($"Found {newAccounts.Count()} new accounts");

                    foreach (var account in newAccounts)
                    {
                        var timeAgo = GetTimeAgo(account.CreatedDate, now);
                        var activity = new BusinessActivityItem
                        {
                            Id = account.Id.ToString(),
                            Title = $"New Client: {account.CompanyName}",
                            Description = $"New strategic client {account.CompanyName} has been successfully onboarded",
                            IconClass = "fas fa-user-plus",
                            IconColor = "bg-warning",
                            ActivityDate = account.CreatedDate,
                            TimeAgo = timeAgo,
                            ActivityType = "Account",
                            RelatedEntityName = account.CompanyName,
                            Status = "Oluşturuldu",
                            UserName = "System"
                        };
                        
                        activities.Add(activity);
                        _logger.LogInformation($"Added activity: {activity.Title} for {activity.RelatedEntityName}");
                    }

                    // Aktif müşteriler (en son 2 tane)
                    var activeAccounts = accounts
                        .Where(a => a.IsActive)
                        .OrderByDescending(a => a.CreatedDate)
                        .Take(2);

                    _logger.LogInformation($"Found {activeAccounts.Count()} active accounts");

                    foreach (var account in activeAccounts)
                    {
                        var timeAgo = GetTimeAgo(account.CreatedDate, now);
                        var activity = new BusinessActivityItem
                        {
                            Id = account.Id.ToString(),
                            Title = $"Active Client: {account.CompanyName}",
                            Description = $"Client {account.CompanyName} is actively engaged in projects",
                            IconClass = "fas fa-users",
                            IconColor = "bg-success",
                            ActivityDate = account.CreatedDate,
                            TimeAgo = timeAgo,
                            ActivityType = "Account",
                            RelatedEntityName = account.CompanyName,
                            Status = "Active",
                            UserName = "System"
                        };
                        
                        activities.Add(activity);
                        _logger.LogInformation($"Added activity: {activity.Title} for {activity.RelatedEntityName}");
                    }
                }
                else
                {
                    _logger.LogWarning("No accounts found in database");
                }

                // Eğer hiç aktivite yoksa, demo aktivite ekle
                if (!activities.Any())
                {
                    _logger.LogInformation("No real activities found, adding demo activities");
                    var demoActivity = new BusinessActivityItem
                    {
                        Id = Guid.NewGuid().ToString(),
                        Title = "Welcome to Proposal Management System",
                        Description = "Your dashboard is ready. Start by creating your first proposal or adding a new client!",
                        IconClass = "fas fa-rocket",
                        IconColor = "bg-primary",
                        ActivityDate = now,
                        TimeAgo = "Just now",
                        ActivityType = "System",
                        RelatedEntityName = "Dashboard",
                        Status = "Ready",
                        UserName = "System"
                    };
                    
                    activities.Add(demoActivity);
                    _logger.LogInformation($"Added demo activity: {demoActivity.Title}");
                }

                // Tarihe göre sırala (en yeni en üstte) ve en fazla 10 tane göster
                var result = activities
                    .OrderByDescending(a => a.ActivityDate)
                    .Take(10)
                    .ToList();

                _logger.LogInformation($"Generated {result.Count} business activities total");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating business activities");
                return new List<BusinessActivityItem>
                {
                    new BusinessActivityItem
                    {
                        Id = Guid.NewGuid().ToString(),
                        Title = "System Ready",
                        Description = "Dashboard system is operational and ready to track activities",
                        IconClass = "fas fa-check-circle",
                        IconColor = "bg-success",
                        ActivityDate = now,
                        TimeAgo = "Just now",
                        ActivityType = "System",
                        RelatedEntityName = "Dashboard",
                        Status = "Ready",
                        UserName = "System"
                    }
                };
            }
        }

        private static bool IsCommercialProposal(ListProposal proposal)
        {
            if (proposal == null)
                return false;

            if (!string.IsNullOrWhiteSpace(proposal.ProposalCode) &&
                proposal.ProposalCode.Contains(".KRM.", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(proposal.ProposalName) &&
                proposal.ProposalName.Contains("Kurumsal", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return true;
        }

        private static bool IsStatus(ListProposal proposal, params ProposalStatus[] statuses)
        {
            if (proposal == null || proposal.Status == null)
                return false;

            return statuses.Any(status =>
                string.Equals(proposal.Status, status.ToString(), StringComparison.OrdinalIgnoreCase));
        }

        private static decimal CalculateConversionRate(int wins, int totalValid)
        {
            if (totalValid == 0 || wins == 0)
            {
                return 0;
            }

            var rate = (decimal)wins / totalValid * 100m;
            return Math.Round(rate, 1, MidpointRounding.AwayFromZero);
        }

        private static string GetConversionLevel(decimal rate)
        {
            if (rate >= 70m)
                return "success";
            if (rate >= 40m)
                return "warning";
            return "danger";
        }

        private static string GetConversionMessage(decimal rate)
        {
            if (rate >= 70m)
                return "Mükemmel performans! Hedefleri tutturuyoruz. 🔥";
            if (rate >= 40m)
                return "Stabil gidiyoruz, tempoyu koruyalım. 👍";
            return "Daha yolun başındayız, aksiyon alalım! 🚀";
        }

        private string GetTimeAgo(DateTime activityDate, DateTime now)
        {
            var timeSpan = now - activityDate;

            if (timeSpan.TotalMinutes < 1)
            {
                return "Şimdi";
            }
            else if (timeSpan.TotalMinutes < 60)
            {
                var minutes = (int)timeSpan.TotalMinutes;
                return minutes == 1 ? "1 dakika önce" : $"{minutes} dakika önce";
            }
            else if (timeSpan.TotalHours < 24)
            {
                var hours = (int)timeSpan.TotalHours;
                return hours == 1 ? "1 saat önce" : $"{hours} saat önce";
            }
            else if (timeSpan.TotalDays < 7)
            {
                var days = (int)timeSpan.TotalDays;
                return days == 1 ? "1 gün önce" : $"{days} gün önce";
            }
            else if (timeSpan.TotalDays < 30)
            {
                var weeks = (int)(timeSpan.TotalDays / 7);
                return weeks == 1 ? "1 hafta önce" : $"{weeks} hafta önce";
            }
            else if (timeSpan.TotalDays < 365)
            {
                var months = (int)(timeSpan.TotalDays / 30);
                return months == 1 ? "1 ay önce" : $"{months} ay önce";
            }
            else
            {
                var years = (int)(timeSpan.TotalDays / 365);
                return years == 1 ? "1 yıl önce" : $"{years} yıl önce";
            }
        }
    }
}
