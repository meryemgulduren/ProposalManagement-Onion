using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Identity;
using SO.Application.Abstractions.Services;
using SO.Application.Constants;
using SO.Domain.Entities.Identity;
using SO.Application.Features.Commands.ProposalModule.Proposal.CreateProposal;
using SO.Application.Features.Commands.ProposalModule.Proposal.UpdateProposalSummary;
using SO.Application.Features.Commands.ProposalModule.Proposal.UpdateProposal;
using SO.Application.Features.Commands.ProposalModule.Proposal.DeleteProposal;
using SO.Application.Features.Queries.AccountModule.Account.GetAllAccount;
using SO.Application.Features.Queries.ProposalModule.Proposal.GetAllProposal;
using SO.Application.Features.Queries.ProposalModule.Proposal.GetByIdProposal;
using SO.Application.Abstractions.Storage;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SO.Web.Authorization;
using System.Text.Json;
using System.Collections.Generic;
using SO.Application.DTOs.ProposalModule.ProposalRisk;
using SO.Application.DTOs.ProposalModule.Proposal;
using SO.Application.DTOs.ProposalModule.WorkPlan;
using SO.Application.DTOs.Dashboard;
using AppAuthorizationService = SO.Application.Abstractions.Services.IAuthorizationService;
using SO.Application.DTOs.ProposalModule.CompetitionCompany;
using SO.Application.DTOs.ProposalModule.BusinessPartner;
using SO.Application.Repositories;
using SO.Application.Abstractions.Services.ProposalModule;
using SO.Application.Features.Commands.ProposalModule.TechnicalSection.CreateTechnicalSection;
using Microsoft.EntityFrameworkCore;
using SO.Application.DTOs.ProposalModule.Expense;
using SO.Domain.Entities.ProposalModule;
using System.Globalization;
using Microsoft.AspNetCore.Hosting;

namespace SO.Web.Controllers
{
    public class ProposalsController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IDocumentExportService _documentExportService;
        private readonly ILogger<ProposalsController> _logger;
        private readonly UserManager<AppUser> _userManager;
        private readonly AppAuthorizationService _authorizationService;
        private readonly IBusinessPartnerService _businessPartnerService;
        private readonly ICompetitionCompanyService _competitionCompanyService;
        private readonly IProposalRiskService _proposalRiskService;
        private readonly ICorporateProposalService _corporateProposalService;
        private readonly IAppAuthorizationService _appAuthorization;
        private readonly IExpenseService _expenseService;
        private readonly ICurrencyExchangeService _currencyExchangeService;
        private readonly ISubcontractorExpenseService _subcontractorExpenseService;
        private readonly IUnplannedExpenseService _unplannedExpenseService;
        private readonly IWorkPlanService _workPlanService;
        private readonly IReadRepository<Proposal> _proposalReadRepository;
        private readonly IWriteRepository<ProposalNote> _proposalNoteWriteRepository;
        private readonly IStorageService _storageService;
        private readonly IWriteRepository<ProposalAttachment> _attachmentWriteRepository;
        private readonly IReadRepository<ProposalAttachment> _attachmentReadRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProposalsController(
            IMediator mediator, 
            IDocumentExportService documentExportService,
            ILogger<ProposalsController> logger,
            UserManager<AppUser> userManager,
            AppAuthorizationService authorizationService,
            IBusinessPartnerService businessPartnerService,
            ICompetitionCompanyService competitionCompanyService,
            IProposalRiskService proposalRiskService,
            ICorporateProposalService corporateProposalService,
            IAppAuthorizationService appAuthorization,
            IExpenseService expenseService,
            ICurrencyExchangeService currencyExchangeService,
            ISubcontractorExpenseService subcontractorExpenseService,
            IUnplannedExpenseService unplannedExpenseService,
            IWorkPlanService workPlanService,
            IReadRepository<Proposal> proposalReadRepository,
            IWriteRepository<ProposalNote> proposalNoteWriteRepository,
            IStorageService storageService,
            IWriteRepository<ProposalAttachment> attachmentWriteRepository,
            IReadRepository<ProposalAttachment> attachmentReadRepository,
            IWebHostEnvironment webHostEnvironment)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
            _documentExportService = documentExportService ?? throw new ArgumentNullException(nameof(documentExportService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _authorizationService = authorizationService ?? throw new ArgumentNullException(nameof(authorizationService));
            _businessPartnerService = businessPartnerService ?? throw new ArgumentNullException(nameof(businessPartnerService));
            _competitionCompanyService = competitionCompanyService ?? throw new ArgumentNullException(nameof(competitionCompanyService));
            _proposalRiskService = proposalRiskService ?? throw new ArgumentNullException(nameof(proposalRiskService));
            _corporateProposalService = corporateProposalService ?? throw new ArgumentNullException(nameof(corporateProposalService));
            _appAuthorization = appAuthorization ?? throw new ArgumentNullException(nameof(appAuthorization));
            _expenseService = expenseService ?? throw new ArgumentNullException(nameof(expenseService));
            _currencyExchangeService = currencyExchangeService ?? throw new ArgumentNullException(nameof(currencyExchangeService));
            _subcontractorExpenseService = subcontractorExpenseService ?? throw new ArgumentNullException(nameof(subcontractorExpenseService));
            _unplannedExpenseService = unplannedExpenseService ?? throw new ArgumentNullException(nameof(unplannedExpenseService));
            _workPlanService = workPlanService ?? throw new ArgumentNullException(nameof(workPlanService));
            _proposalReadRepository = proposalReadRepository ?? throw new ArgumentNullException(nameof(proposalReadRepository));
            _proposalNoteWriteRepository = proposalNoteWriteRepository ?? throw new ArgumentNullException(nameof(proposalNoteWriteRepository));
            _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
            _attachmentWriteRepository = attachmentWriteRepository ?? throw new ArgumentNullException(nameof(attachmentWriteRepository));
            _attachmentReadRepository = attachmentReadRepository ?? throw new ArgumentNullException(nameof(attachmentReadRepository));
            _webHostEnvironment = webHostEnvironment ?? throw new ArgumentNullException(nameof(webHostEnvironment));
        }

        #region Helper Methods

        private async Task<(string? userId, bool canViewAll, AppUser? user)> GetCurrentUserInfoAsync()
        {
            if (!User.Identity?.IsAuthenticated ?? true) return (null, false, null);

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return (null, false, null);

            var isAdmin = await _userManager.IsInRoleAsync(currentUser, "Admin") || 
                         await _userManager.IsInRoleAsync(currentUser, "SuperAdmin");

            return (currentUser.Id, isAdmin, currentUser);
        }

        private async Task<SelectList> GetAccountListAsync(string? currentUserId, bool canViewAll)
        {
            var response = await _mediator.Send(new GetAllAccountQueryRequest
            {
                CurrentUserId = currentUserId,
                IsAdmin = canViewAll
            });
            
            var accounts = response.Result as List<SO.Application.DTOs.AccountModule.Account.ListAccount>;
            return new SelectList(accounts, "Id", "CompanyName");
        }

        private async Task<string?> GetNewProposalIdAsync()
        {
            var (userId, canViewAll, _) = await GetCurrentUserInfoAsync();
            var response = await _mediator.Send(new GetAllProposalQueryRequest 
            { 
                CurrentUserId = userId, 
                IsAdmin = canViewAll 
            });
            
            var proposals = response.Result as List<SO.Application.DTOs.ProposalModule.Proposal.ListProposal>;
            return proposals?.OrderByDescending(p => p.ProposalDate).First()?.Id.ToString();
        }

        private bool IsCorporateProposal(string? proposalName)
        {
            return proposalName?.Contains("Kurumsal", StringComparison.OrdinalIgnoreCase) == true;
        }

        private async Task<IActionResult> HandleCRUDAsync<TDto, TService>(TService service, string entityName, Func<Task<object>> operation, string operationName)
        {
            try
            {
                var result = await operation();
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error {operationName.ToLower()} {entityName}");
                return Json(new { success = false, message = $"{entityName} {operationName.ToLower()} sırasında hata oluştu" });
            }
        }

        private async Task<IActionResult> HandleQueryAsync<T>(Func<Task<T>> query, string entityName, T emptyResult)
        {
            try
            {
                var result = await query();
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting {entityName}");
                return Json(emptyResult);
            }
        }

        #endregion

        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> Index()
        {
            try
            {
                var (currentUserId, canViewAll, currentUser) = await GetCurrentUserInfoAsync();
                
                ViewBag.IsAdmin = canViewAll;
                ViewBag.CurrentUser = currentUser?.UserName;
                ViewBag.IsAuthenticated = User.Identity?.IsAuthenticated ?? false;
                
                var request = new GetAllProposalQueryRequest
                {
                    CurrentUserId = currentUserId,
                    IsAdmin = canViewAll
                };
                
                var response = await _mediator.Send(request);
                return View(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading proposals index page");
                return View("Error");
            }
        }

        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> GetAllProposals()
        {
            try
            {
                var (currentUserId, canViewAll, _) = await GetCurrentUserInfoAsync();
                
                var request = new GetAllProposalQueryRequest
                {
                    CurrentUserId = currentUserId,
                    IsAdmin = canViewAll
                };
                
                var response = await _mediator.Send(request);
                var proposals = response.Result as System.Collections.Generic.List<SO.Application.DTOs.ProposalModule.Proposal.ListProposal>;
                
                var result = proposals?.Select(p => new
                {
                    id = p.Id,
                    proposalCode = p.ProposalCode,
                    proposalName = p.ProposalName,
                    companyName = p.CompanyName,
                    proposalDate = p.ProposalDate,
                    totalAmount = p.TotalAmount,
                    currency = p.Currency,
                    status = p.Status.ToString(),
                    preparedBy = p.PreparedBy
                }).ToList();

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all proposals");
                return Json(new { error = "An error occurred while retrieving proposals" });
            }
        }

        [HttpGet]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> Create()
        {
            try
            {
                var (currentUserId, canViewAll, currentUser) = await GetCurrentUserInfoAsync();
                ViewBag.CurrentUserName = currentUser?.UserName;
                ViewBag.Accounts = await GetAccountListAsync(currentUserId, canViewAll);
                
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create proposal page");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> Create(CreateProposalCommandRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var (currentUserId, canViewAll, _) = await GetCurrentUserInfoAsync();
                    ViewBag.Accounts = await GetAccountListAsync(currentUserId, canViewAll);
                    return View(request);
                }

                await _mediator.Send(request);

                var newProposalId = await GetNewProposalIdAsync();
                
                var type = Request.Query["type"].ToString();
                if (!string.IsNullOrEmpty(type) && type.Equals("corporate", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction(nameof(CorporateSummary), new { id = newProposalId });
                }

                return RedirectToAction(nameof(Edit), new { id = newProposalId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating proposal: {Message}", ex.Message);
                var (currentUserId, canViewAll, _) = await GetCurrentUserInfoAsync();
                ViewBag.Accounts = await GetAccountListAsync(currentUserId, canViewAll);
                if (ex.Message.Contains("Validation error"))
                {
                    ModelState.AddModelError("", ex.Message);
                }
                else if (ex.Message.Contains("Account ID must be a valid GUID"))
                {
                    ModelState.AddModelError("AccountId", "Please select a valid client");
                }
                else
                {
                    ModelState.AddModelError("", "An error occurred while creating the proposal. Please try again.");
                }
                return View(request);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> CreateAjax([FromBody] CreateProposalCommandRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Validation failed", errors = ModelState });
                }

                await _mediator.Send(request);

                var newProposalId = await GetNewProposalIdAsync();

                return Json(new { success = true, message = "Proposal created successfully", id = newProposalId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating proposal via AJAX");
                return Json(new { success = false, message = "An error occurred while creating the proposal" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> DeleteNote([FromBody] NoteActionRequest request)
        {
            if (request == null || request.NoteId == Guid.Empty)
            {
                return Json(new { success = false, message = "Not bilgisi gereklidir." });
            }

            try
            {
                var (currentUserId, _, _) = await GetCurrentUserInfoAsync();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Json(new { success = false, message = "Yetki bulunmuyor." });
                }

                var note = await _proposalNoteWriteRepository.Table
                    .Include(n => n.Proposal)
                    .FirstOrDefaultAsync(n => n.Id == request.NoteId);

                if (note == null)
                {
                    return Json(new { success = false, message = "Not bulunamadı." });
                }

                if (note.CreatedByUserId != currentUserId)
                {
                    return Json(new { success = false, message = "Sadece kendi notlarınızı silebilirsiniz." });
                }

                _proposalNoteWriteRepository.Remove(note);
                await _proposalNoteWriteRepository.SaveAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting proposal note {NoteId}", request.NoteId);
                return Json(new { success = false, message = "Not silinirken hata oluştu." });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> UpdateNote([FromBody] UpdateNoteRequest request)
        {
            if (request == null || request.NoteId == Guid.Empty || string.IsNullOrWhiteSpace(request.Content))
            {
                return Json(new { success = false, message = "Not içeriği gereklidir." });
            }

            try
            {
                var (currentUserId, _, _) = await GetCurrentUserInfoAsync();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Json(new { success = false, message = "Yetki bulunmuyor." });
                }

                var note = await _proposalNoteWriteRepository.Table
                    .Include(n => n.Proposal)
                    .FirstOrDefaultAsync(n => n.Id == request.NoteId);

                if (note == null)
                {
                    return Json(new { success = false, message = "Not bulunamadı." });
                }

                if (note.CreatedByUserId != currentUserId)
                {
                    return Json(new { success = false, message = "Sadece kendi notlarınızı düzenleyebilirsiniz." });
                }

                note.NoteContent = request.Content.Trim();
                note.ModifiedDate = DateTime.UtcNow;
                note.ModifiedById = currentUserId;

                _proposalNoteWriteRepository.Update(note);
                await _proposalNoteWriteRepository.SaveAsync();

                var culture = CultureInfo.GetCultureInfo("tr-TR");

                return Json(new
                {
                    success = true,
                    note = new
                    {
                        id = note.Id,
                        content = note.NoteContent,
                        author = note.CreatedByUserName,
                        createdAt = note.CreatedAt.ToString("dd MMM yyyy HH:mm", culture),
                        initials = BuildInitials(note.CreatedByUserName)
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating proposal note {NoteId}", request.NoteId);
                return Json(new { success = false, message = "Not güncellenirken hata oluştu." });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Proposal ID is required");
            }

            try
            {
                var (currentUserId, canViewAll, _) = await GetCurrentUserInfoAsync();

                var proposalResponse = await _mediator.Send(new GetByIdProposalQueryRequest { Id = id });
                if (proposalResponse.Result == null)
                {
                    return Json(new { success = false, message = "Proposal not found" });
                }

                var proposal = proposalResponse.Result as SO.Application.DTOs.ProposalModule.Proposal.SingleProposal;
                
                if (!canViewAll)
                {
                    if (string.IsNullOrEmpty(proposal.CreatedById) || proposal.CreatedById != currentUserId)
                    {
                        return Json(new { success = false, message = "You don't have permission to delete this proposal" });
                    }
                }

                await _mediator.Send(new DeleteProposalCommandRequest { Id = id });
                return Json(new { success = true, message = "Proposal deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting proposal: {ProposalId}", id);
                return Json(new { success = false, message = $"An error occurred while deleting the proposal: {ex.Message}" });
            }
        }

        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> GetById(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Proposal ID is required");
            }

            try
            {
                var (currentUserId, canViewAll, _) = await GetCurrentUserInfoAsync();

                var proposalResponse = await _mediator.Send(new GetByIdProposalQueryRequest { Id = id });
                if (proposalResponse.Result == null)
                {
                    return NotFound("Proposal not found");
                }

                var proposal = proposalResponse.Result as SO.Application.DTOs.ProposalModule.Proposal.SingleProposal;
                if (proposal == null)
                {
                    return NotFound("Proposal not found");
                }

                // Authorization: if user cannot view all, only allow their own proposals
                if (!canViewAll)
                {
                    if (string.IsNullOrEmpty(proposal.CreatedById) || proposal.CreatedById != currentUserId)
                    {
                        return Forbid();
                    }
                }

                return Json(new
                {
                    id = proposal.Id,
                    proposalName = proposal.ProposalName,
                    companyName = proposal.CompanyName,
                    preparedBy = proposal.PreparedBy,
                    proposalDate = proposal.ProposalDate,
                    status = proposal.Status.ToString(),
                    projectDescription = proposal.ProjectDescription,
                    // StatementOfNeed alanı yok; mevcut modal'daki "İhtiyaç Beyanı" için GeneralNote'u kullanıyoruz
                    statementOfNeed = proposal.GeneralNote
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting proposal details for preview: {ProposalId}", id);
                return StatusCode(500, "An error occurred while retrieving the proposal details");
            }
        }

        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound("Proposal ID is required");
            }

            try
            {
                _logger.LogInformation("Loading proposal for edit: {ProposalId}", id);
                var response = await _mediator.Send(new GetByIdProposalQueryRequest { Id = id });
                
                if (response.Result == null)
                {
                    _logger.LogWarning("Proposal not found: {ProposalId}", id);
                    return NotFound("Proposal not found");
                }

                var proposal = response.Result as SO.Application.DTOs.ProposalModule.Proposal.SingleProposal;
                
                // Kurumsal teklif kontrolü - ProposalName'de "Kurumsal" kelimesi varsa kurumsal teklif
                if (proposal?.ProposalName?.Contains("Kurumsal", StringComparison.OrdinalIgnoreCase) == true)
                {
                    _logger.LogInformation("Redirecting corporate proposal to CorporateSummary: {ProposalId}", id);
                    return RedirectToAction(nameof(CorporateSummary), new { id = id });
                }

                // Ticari teklif için yeni UI'ya yönlendir
                _logger.LogInformation("Redirecting commercial proposal to CommercialGeneral: {ProposalId}", id);
                return RedirectToAction(nameof(CommercialGeneral), new { id = id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading edit proposal page: {ProposalId}", id);
                return View("Error");
            }
        }

        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> Preview(Guid id)
        {
            if (id == Guid.Empty)
            {
                return NotFound();
            }

            try
            {
                var (currentUserId, canViewAll, _) = await GetCurrentUserInfoAsync();

                if (!canViewAll && string.IsNullOrEmpty(currentUserId))
                {
                    return Forbid();
                }

                var proposal = await LoadProposalAggregateAsync(id, currentUserId, canViewAll);
                if (proposal == null)
                {
                    return NotFound();
                }
                var model = await BuildSingleProposalAsync(proposal);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading proposal preview page: {ProposalId}", id);
                return View("Error");
            }
        }

        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public IActionResult CorporateSummary(string id) => LoadCorporateStep(id, 1);

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> AddNote([FromBody] AddProposalNoteRequest request)
        {
            if (request == null || request.ProposalId == Guid.Empty || string.IsNullOrWhiteSpace(request.NoteContent))
            {
                return Json(new { success = false, message = "Not içeriği gereklidir." });
            }

            try
            {
                var (currentUserId, canViewAll, user) = await GetCurrentUserInfoAsync();
                if (!canViewAll && string.IsNullOrEmpty(currentUserId))
                {
                    return Json(new { success = false, message = "Yetki bulunmuyor." });
                }

                var proposal = await LoadProposalAggregateAsync(request.ProposalId, currentUserId, canViewAll);
                if (proposal == null)
                {
                    return Json(new { success = false, message = "Teklif bulunamadı." });
                }

                var trimmedContent = request.NoteContent.Trim();
                if (string.IsNullOrEmpty(trimmedContent))
                {
                    return Json(new { success = false, message = "Not içeriği gereklidir." });
                }

                var note = new ProposalNote
                {
                    ProposalId = request.ProposalId,
                    NoteContent = trimmedContent,
                    CreatedAt = DateTime.UtcNow,
                    CreatedByUserId = currentUserId,
                    CreatedByUserName = user?.FullName ?? user?.UserName ?? "Bilinmeyen Kullanıcı"
                };

                await _proposalNoteWriteRepository.AddAsync(note);
                await _proposalNoteWriteRepository.SaveAsync();

                var culture = CultureInfo.GetCultureInfo("tr-TR");
                var turkeyTimeZone = GetTurkeyTimeZone();
                var turkeyTime = TimeZoneInfo.ConvertTimeFromUtc(note.CreatedAt, turkeyTimeZone);

                return Json(new
                {
                    success = true,
                    note = new
                    {
                        id = note.Id,
                        content = note.NoteContent,
                        author = note.CreatedByUserName,
                        createdAt = turkeyTime.ToString("dd MMM yyyy HH:mm", culture),
                        initials = BuildInitials(note.CreatedByUserName)
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding proposal note for proposal {ProposalId}", request.ProposalId);
                return Json(new { success = false, message = "Not kaydedilirken bir hata oluştu." });
            }
        }

        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> Detail(Guid id)
        {
            if (id == Guid.Empty)
            {
                return NotFound();
            }

            try
            {
                var (currentUserId, canViewAll, _) = await GetCurrentUserInfoAsync();

                if (!canViewAll && string.IsNullOrEmpty(currentUserId))
                {
                    return Forbid();
                }

                var proposal = await LoadProposalAggregateAsync(id, currentUserId, canViewAll);

                if (proposal == null)
                {
                    return NotFound();
                }

                var proposalModel = await BuildSingleProposalAsync(proposal);

                // Gerçek giderleri hesapla (İş Planı + Diğer Giderler)
                decimal CalculateWorkPlanTotal(WorkBreakdownItem item)
                {
                    decimal total = item.TotalAmount ?? 0m;
                    if (item.Children != null && item.Children.Any())
                    {
                        total += item.Children.Sum(CalculateWorkPlanTotal);
                    }
                    return total;
                }

                var workPlanTotal = proposalModel.WorkPlans?.Sum(CalculateWorkPlanTotal) ?? 0m;
                
                var expensesTotal = proposalModel.Expenses?.Sum(e => 
                {
                    if (e.TotalPrice.HasValue)
                        return e.TotalPrice.Value;
                    if (e.Quantity.HasValue && e.UnitPrice.HasValue)
                        return e.Quantity.Value * e.UnitPrice.Value;
                    return 0m;
                }) ?? 0m;

                var totalExpenses = workPlanTotal + expensesTotal;

                var detailViewModel = new ProposalDetailViewModel
                {
                    Proposal = proposalModel,
                    SubTotal = totalExpenses // Toplam giderler (İş Planı + Diğer Giderler)
                };

                detailViewModel.VatAmount = detailViewModel.SubTotal * detailViewModel.VatRate;
                detailViewModel.GrandTotal = detailViewModel.SubTotal + detailViewModel.VatAmount;
                var turkeyTimeZone = GetTurkeyTimeZone();

                detailViewModel.Notes = proposal.Notes?
                    .OrderByDescending(n => n.CreatedAt)
                    .Select(n => new ProposalNoteDto
                    {
                        Id = n.Id,
                        NoteContent = n.NoteContent,
                        CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(n.CreatedAt, turkeyTimeZone),
                        CreatedByUserName = n.CreatedByUserName,
                        Initials = BuildInitials(n.CreatedByUserName),
                        CreatedByUserId = n.CreatedByUserId
                    })
                    .ToList() ?? new List<ProposalNoteDto>();

                // Attachments yükle
                var attachments = new List<ProposalAttachmentItem>();
                try
                {
                    var attachmentEntities = await _attachmentReadRepository.Table
                        .Where(a => a.ProposalId == id && !a.IsDeleted)
                        .OrderByDescending(a => a.CreatedDate)
                        .ToListAsync();

                    var userIds = attachmentEntities.Where(a => !string.IsNullOrEmpty(a.CreatedById)).Select(a => a.CreatedById).Distinct().ToList();
                    var users = new Dictionary<string, AppUser>();
                    
                    if (userIds.Any())
                    {
                        foreach (var userId in userIds)
                        {
                            var user = await _userManager.FindByIdAsync(userId);
                            if (user != null)
                            {
                                users[userId] = user;
                            }
                        }
                    }

                    attachments = attachmentEntities.Select(a =>
                    {
                        var uploadedByUser = !string.IsNullOrEmpty(a.CreatedById) && users.ContainsKey(a.CreatedById) 
                            ? users[a.CreatedById] 
                            : null;
                        return new ProposalAttachmentItem
                        {
                            Id = a.Id,
                            FileName = a.FileName,
                            OriginalFileName = a.OriginalFileName,
                            FileType = a.FileType,
                            FileSizeInKb = (long)(a.FileSizeInBytes / 1024.0),
                            UploadedAt = TimeZoneInfo.ConvertTimeFromUtc(a.CreatedDate, turkeyTimeZone),
                            UploadedBy = uploadedByUser?.FullName ?? uploadedByUser?.UserName ?? "Bilinmeyen"
                        };
                    }).ToList();
                    
                    detailViewModel.Attachments = attachments;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Attachments yüklenirken hata oluştu: {ProposalId}", id);
                    detailViewModel.Attachments = new List<ProposalAttachmentItem>();
                }

                // Activities oluştur (Notes ve Attachments dahil)
                // Notes ve Attachments entity'lerini direkt kullan (UTC tarihleri için)
                var notesForActivities = proposal.Notes?.OrderByDescending(n => n.CreatedAt).ToList() ?? new List<ProposalNote>();
                var attachmentsForActivities = await _attachmentReadRepository.Table
                    .Where(a => a.ProposalId == id && !a.IsDeleted)
                    .OrderByDescending(a => a.CreatedDate)
                    .ToListAsync();
                
                detailViewModel.Activities = await BuildProposalActivitiesAsync(
                    proposal, 
                    proposalModel, 
                    notesForActivities, 
                    attachmentsForActivities, 
                    turkeyTimeZone);

                return View(detailViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading proposal detail page: {ProposalId}", id);
                return View("Error");
            }
        }
        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public IActionResult CorporateInitiatorSponsor(string id) => LoadCorporateStep(id, 2);
        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public IActionResult CorporateCustomersDeliverables(string id) => LoadCorporateStep(id, 3);
        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public IActionResult CorporateProjectApproach(string id) => LoadCorporateStep(id, 4);
        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public IActionResult CorporateResourceRequirements(string id) => LoadCorporateStep(id, 5);
        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public IActionResult CorporateSuccessCriteria(string id) => LoadCorporateStep(id, 6);
        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public IActionResult CorporateCriticalSuccessFactors(string id) => LoadCorporateStep(id, 7);

        private IActionResult LoadCorporateStep(string id, int step)
        {
            if (string.IsNullOrEmpty(id)) return NotFound("Proposal ID is required");
            ViewBag.ProposalId = id;
            ViewBag.CurrentStep = step;
            return View();
        }

        private async Task<Proposal?> LoadProposalAggregateAsync(Guid id, string? currentUserId, bool canViewAll)
        {
            var query = _proposalReadRepository.Table
                .Include(p => p.Account).ThenInclude(a => a.Addresses)
                .Include(p => p.ContactPerson).ThenInclude(cp => cp.Address)
                .Include(p => p.CompetitionCompanies)
                .Include(p => p.BusinessPartners)
                .Include(p => p.ProposalRisks)
                .Include(p => p.TechnicalSections)
                .Include(p => p.WorkPlanItems)
                .Include(p => p.Expenses)
                .Include(p => p.SubcontractorExpenses)
                .Include(p => p.UnplannedExpenses)
                .Include(p => p.Notes)
                .AsNoTracking()
                .Where(p => p.Id == id);

            if (!canViewAll && !string.IsNullOrEmpty(currentUserId))
            {
                query = query.Where(p => p.CreatedById == currentUserId);
            }

            return await query.FirstOrDefaultAsync();
        }

        private async Task<SingleProposal> BuildSingleProposalAsync(Proposal proposal)
        {
            var accountAddresses = proposal.Account?.Addresses;
            var defaultAccountAddress = accountAddresses?.FirstOrDefault(a => a.isDefault) ?? accountAddresses?.FirstOrDefault();
            var contactAddress = proposal.ContactPerson?.Address;

            var customerName = proposal.ContactPerson?.Name ?? proposal.Account?.CompanyName ?? "Belirtilmemiş";
            var customerPhone = proposal.ContactPerson?.Phone ?? defaultAccountAddress?.Phone ?? proposal.Account?.PhoneNumber;
            var customerEmail = proposal.ContactPerson?.Email ?? proposal.Account?.Email;
            var customerAddress = contactAddress?.AddressLine1
                ?? defaultAccountAddress?.AddressLine1
                ?? proposal.Account?.Addresses?.FirstOrDefault()?.AddressLine1;

            var workPlanTree = BuildWorkBreakdownTree(proposal.WorkPlanItems);

            var singleProposal = new SingleProposal
            {
                Id = proposal.Id,
                AccountId = proposal.AccountId,
                ProposalCode = proposal.ProposalCode,
                ProposalName = proposal.ProposalName,
                CompanyName = proposal.Account?.CompanyName ?? string.Empty,
                PreparedBy = proposal.PreparedBy,
                Status = proposal.Status.ToString(),
                ProposalDate = proposal.ProposalDate,
                CurrentStep = proposal.CurrentStep,
                ProjectDescription = proposal.ProjectDescription,
                OfferDurationDays = proposal.OfferDurationDays,
                DeliveryDurationDays = proposal.DeliveryDurationDays,
                OfferOwner = proposal.OfferOwner,
                QuantityValue = proposal.QuantityValue,
                QuantityUnit = proposal.QuantityUnit,
                GeneralNote = proposal.GeneralNote,
                AddressId = proposal.AddressId,
                ContactPersonId = proposal.ContactPersonId,
                CustomerName = customerName,
                CustomerPhone = customerPhone ?? string.Empty,
                CustomerEmail = customerEmail ?? string.Empty,
                CustomerAddress = customerAddress ?? string.Empty,
                CustomerFax = contactAddress?.Fax ?? defaultAccountAddress?.Fax,
                TargetPrice = proposal.TargetPrice,
                PaymentMethod = proposal.PaymentMethod,
                PaymentTerm = proposal.PaymentTerm,
                CommercialNote = proposal.CommercialNote,
                ValidUntilDate = proposal.ValidUntilDate,
                TotalAmount = proposal.TotalAmount,
                Currency = string.IsNullOrWhiteSpace(proposal.Currency) ? "TRY" : proposal.Currency,
                CreatedById = proposal.CreatedById,
                CreatedDate = proposal.CreatedDate,
                UpdatedDate = proposal.ModifiedDate,
                Competitors = proposal.CompetitionCompanies?
                    .Select(c => new ListCommercialCompetitor
                    {
                        CompanyName = c.CompanyName,
                        OfferedPrice = c.CompetedPrice,
                        Note = c.Notes
                    })
                    .ToList() ?? new List<ListCommercialCompetitor>(),
                Partners = proposal.BusinessPartners?
                    .Select(bp => new ListCommercialPartner
                    {
                        CompanyName = bp.PartnerName,
                        Role = bp.Role,
                        Note = bp.Notes
                    })
                    .ToList() ?? new List<ListCommercialPartner>(),
                Risks = proposal.ProposalRisks?
                    .Where(r => !string.IsNullOrWhiteSpace(r.Title) || !string.IsNullOrWhiteSpace(r.Description))
                    .Select(r => new ProposalRiskItem
                    {
                        Title = r.Title,
                        Description = r.Description,
                        IsApplicable = r.IsApplicable
                    })
                    .ToList() ?? new List<ProposalRiskItem>(),
                TechnicalSections = proposal.TechnicalSections?
                    .OrderBy(ts => ts.MainTitle)
                    .ThenBy(ts => ts.SubTitle)
                    .Select(ts => new TechnicalSectionItem
                    {
                        MainTitle = ts.MainTitle,
                        SubTitle = ts.SubTitle,
                        Description = ts.Description
                    })
                    .ToList() ?? new List<TechnicalSectionItem>(),
                WorkPlans = workPlanTree,
                Expenses = BuildExpenseItems(proposal)
            };

            if (string.IsNullOrWhiteSpace(singleProposal.PreparedBy) && !string.IsNullOrEmpty(proposal.CreatedById))
            {
                var createdUser = await _userManager.FindByIdAsync(proposal.CreatedById);
                if (createdUser != null)
                {
                    singleProposal.PreparedBy = createdUser.FullName ?? createdUser.UserName ?? singleProposal.PreparedBy;
                }
            }

            return singleProposal;
        }

        private static List<ExpenseItem> BuildExpenseItems(Proposal proposal)
        {
            var expenses = new List<ExpenseItem>();

            if (proposal.Expenses?.Any() == true)
            {
                expenses.AddRange(proposal.Expenses.Select(e => new ExpenseItem
                {
                    Category = e.Category,
                    Type = e.Type,
                    Description = e.Description,
                    UnitPrice = e.UnitPrice,
                    TotalPrice = e.TotalPrice,
                    Currency = e.CurrencyType,
                    Source = "Genel Gider",
                    Notes = e.Notes
                }));
            }

            if (proposal.SubcontractorExpenses?.Any() == true)
            {
                expenses.AddRange(proposal.SubcontractorExpenses.Select(se => new ExpenseItem
                {
                    Category = se.Category,
                    Type = se.Type,
                    Description = se.Description,
                    Quantity = se.Quantity,
                    UnitPrice = se.UnitPrice,
                    TotalPrice = se.TotalPrice,
                    Currency = "TRY",
                    Source = "Alt Yüklenici",
                    Notes = se.Notes
                }));
            }

            if (proposal.UnplannedExpenses?.Any() == true)
            {
                expenses.AddRange(proposal.UnplannedExpenses.Select(ue => new ExpenseItem
                {
                    Category = ue.ExpenseType,
                    Type = ue.RequestedBy,
                    Description = ue.Description,
                    UnitPrice = ue.PlannedCost,
                    TotalPrice = ue.ActualCost ?? ue.PlannedCost,
                    Currency = ue.ActualCurrency ?? ue.PlannedCurrency,
                    Source = "Öngörülmeyen",
                    Notes = ue.Reason
                }));
            }

            return expenses;
        }

        private static List<WorkBreakdownItem> BuildWorkBreakdownTree(IEnumerable<SO.Domain.Entities.ProposalModule.WorkPlanItem>? items)
        {
            if (items == null)
            {
                return new List<WorkBreakdownItem>();
            }

            var filtered = items
                .Where(wp => !wp.IsDeleted)
                .OrderBy(wp => wp.DisplayOrder)
                .ThenBy(wp => wp.Code, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (filtered.Count == 0)
            {
                return new List<WorkBreakdownItem>();
            }

            var lookup = filtered.ToDictionary(
                wp => wp.Id,
                wp => new WorkBreakdownItem
                {
                    Id = wp.Id,
                    ParentId = wp.ParentId,
                    Code = wp.Code,
                    Description = wp.Description,
                    Resources = wp.Resources,
                    SystemKey = wp.SystemKey,
                    IsSystemRoot = wp.IsSystemRoot,
                    ResponsiblePersonKey = wp.ResponsibleKey,
                    ResponsiblePersonName = wp.ResponsibleName,
                    ResponsibleUnitRate = wp.UnitRate,
                    WorkingHours = wp.WorkingHours,
                    OvertimeHours = wp.OvertimeHours,
                    WeekendHours = wp.WeekendHours,
                    PerDiem = wp.PerDiem,
                    TotalAmount = wp.TotalAmount,
                    StartMonth = wp.StartMonth,
                    DurationMonths = wp.DurationMonths,
                    Children = new List<WorkBreakdownItem>()
                });

            var roots = new List<WorkBreakdownItem>();

            foreach (var node in lookup.Values.OrderBy(n => n.Code, StringComparer.OrdinalIgnoreCase))
            {
                if (node.ParentId.HasValue && lookup.TryGetValue(node.ParentId.Value, out var parent))
                {
                    parent.Children.Add(node);
                }
                else
                {
                    roots.Add(node);
                }
            }

            return roots
                .OrderBy(n => n.Code, StringComparer.OrdinalIgnoreCase)
                .Select(SortWorkBreakdownNode)
                .ToList();
        }

        private static WorkBreakdownItem SortWorkBreakdownNode(WorkBreakdownItem node)
        {
            if (node.Children == null || node.Children.Count == 0)
            {
                node.Children = new List<WorkBreakdownItem>();
                return node;
            }

            node.Children = node.Children
                .OrderBy(child => child.Code, StringComparer.OrdinalIgnoreCase)
                .Select(SortWorkBreakdownNode)
                .ToList();

            return node;
        }

        private async Task<List<BusinessActivityItem>> BuildProposalActivitiesAsync(
            Proposal proposal, 
            SingleProposal viewModel, 
            List<ProposalNote> notes, 
            List<ProposalAttachment> attachments,
            TimeZoneInfo turkeyTimeZone)
        {
            var activities = new List<BusinessActivityItem>();

            void AddActivity(string title, string description, string icon, string iconColor, DateTime utcDate, string status, string userName = "")
            {
                // ActivityDate'i local time olarak sakla (view'da kullanmak için)
                var localDate = TimeZoneInfo.ConvertTimeFromUtc(utcDate, turkeyTimeZone);
                
                activities.Add(new BusinessActivityItem
                {
                    Id = proposal.Id.ToString(),
                    Title = title,
                    Description = description,
                    IconClass = icon,
                    IconColor = iconColor,
                    ActivityDate = localDate, // Local time olarak sakla
                    TimeAgo = CalculateTimeAgo(utcDate, turkeyTimeZone),
                    ActivityType = "Proposal",
                    RelatedEntityName = viewModel.ProposalName,
                    Status = status,
                    UserName = !string.IsNullOrEmpty(userName) ? userName : viewModel.PreparedBy
                });
            }

            // 1. Teklif oluşturuldu - Gerçek kullanıcı bilgisi ile
            var createdByUser = !string.IsNullOrEmpty(proposal.CreatedById) 
                ? await _userManager.FindByIdAsync(proposal.CreatedById) 
                : null;
            var createdByUserName = createdByUser?.FullName ?? createdByUser?.UserName ?? proposal.CreatedBy ?? viewModel.PreparedBy;
            AddActivity("Teklif oluşturuldu", $"Oluşturan: {createdByUserName}", "fas fa-plus-circle", "text-info", proposal.CreatedDate, "Created", createdByUserName);

            // 2. Teklif güncellendi - Gerçek kullanıcı bilgisi ile
            if (proposal.ModifiedDate != default(DateTime) && proposal.ModifiedDate > proposal.CreatedDate)
            {
                var modifiedByUser = !string.IsNullOrEmpty(proposal.ModifiedById) 
                    ? await _userManager.FindByIdAsync(proposal.ModifiedById) 
                    : null;
                var modifiedByUserName = modifiedByUser?.FullName ?? modifiedByUser?.UserName ?? proposal.ModifiedBy ?? "Bilinmeyen";
                var modifiedDateLocal = TimeZoneInfo.ConvertTimeFromUtc(proposal.ModifiedDate, turkeyTimeZone);
                AddActivity("Teklif güncellendi", $"Güncelleyen: {modifiedByUserName}", "fas fa-pen", "text-primary", proposal.ModifiedDate, "Updated", modifiedByUserName);
            }

            // 3. Status'e göre aktivite
            var status = proposal.Status.ToString();
            var referenceDate = proposal.ModifiedDate != default(DateTime) && proposal.ModifiedDate > proposal.CreatedDate 
                ? proposal.ModifiedDate 
                : proposal.CreatedDate;

            if (status.Equals("Approved", StringComparison.OrdinalIgnoreCase))
            {
                AddActivity("Teklif onaylandı", $"{viewModel.CompanyName} tarafından onaylandı.", "fas fa-check-circle", "text-success", referenceDate, "Approved");
            }
            else if (status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
            {
                AddActivity("Teklif reddedildi", "Teklif müşteri tarafından reddedildi.", "fas fa-times-circle", "text-danger", referenceDate, "Rejected");
            }
            else if (status.Equals("Sent", StringComparison.OrdinalIgnoreCase))
            {
                AddActivity("Teklif gönderildi", "Teklif müşteriye iletildi.", "fas fa-paper-plane", "text-warning", referenceDate, "Sent");
            }
            else if (status.Equals("Pending", StringComparison.OrdinalIgnoreCase) || status.Equals("PendingApproval", StringComparison.OrdinalIgnoreCase))
            {
                AddActivity("Onay bekliyor", "Teklif onay bekliyor.", "fas fa-clock", "text-warning", referenceDate, "Pending");
            }

            // 4. Notlar - Her not bir aktivite
            if (notes != null && notes.Any())
            {
                foreach (var note in notes.OrderByDescending(n => n.CreatedAt))
                {
                    // note.CreatedAt zaten UTC (entity'den geliyor)
                    var noteUser = !string.IsNullOrEmpty(note.CreatedById) 
                        ? await _userManager.FindByIdAsync(note.CreatedById) 
                        : null;
                    var noteUserName = noteUser?.FullName ?? noteUser?.UserName ?? note.CreatedByUserName ?? "Bilinmeyen";
                    var notePreview = note.NoteContent.Length > 100 ? note.NoteContent.Substring(0, 100) + "..." : note.NoteContent;
                    AddActivity("Not eklendi", notePreview, "fas fa-sticky-note", "text-secondary", note.CreatedAt, "NoteAdded", noteUserName);
                }
            }

            // 5. Dosya yüklemeleri - Her dosya bir aktivite
            if (attachments != null && attachments.Any())
            {
                foreach (var attachment in attachments.OrderByDescending(a => a.CreatedDate))
                {
                    // attachment.CreatedDate zaten UTC (entity'den geliyor)
                    var attachmentUser = !string.IsNullOrEmpty(attachment.CreatedById) 
                        ? await _userManager.FindByIdAsync(attachment.CreatedById) 
                        : null;
                    var attachmentUserName = attachmentUser?.FullName ?? attachmentUser?.UserName ?? "Bilinmeyen";
                    var fileSizeKb = (long)(attachment.FileSizeInBytes / 1024.0);
                    AddActivity("Dosya yüklendi", $"{attachment.OriginalFileName} ({fileSizeKb} KB)", "fas fa-file-upload", "text-info", attachment.CreatedDate, "FileUploaded", attachmentUserName);
                }
            }

            return activities
                .OrderByDescending(a => a.ActivityDate)
                .ToList();
        }

        private string CalculateTimeAgo(DateTime utcDate, TimeZoneInfo turkeyTimeZone)
        {
            // UTC tarihi local time'a çevir
            var localDate = TimeZoneInfo.ConvertTimeFromUtc(utcDate, turkeyTimeZone);
            var nowLocal = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, turkeyTimeZone);
            
            var span = nowLocal - localDate;

            if (span.TotalMinutes < 1) return "Az önce";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} dakika önce";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours} saat önce";
            if (span.TotalDays < 30) return $"{(int)span.TotalDays} gün önce";

            return localDate.ToString("dd MMM yyyy", new System.Globalization.CultureInfo("tr-TR"));
        }

        private static string BuildInitials(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "??";
            }

            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
            {
                return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpperInvariant();
            }

            return string.Concat(parts.Take(2).Select(p => char.ToUpperInvariant(p[0])));
        }

        private static TimeZoneInfo GetTurkeyTimeZone()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");
            }
            catch
            {
                // Linux/Mac için alternatif
                try
                {
                    return TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
                }
                catch
                {
                    // Fallback: UTC+3 offset
                    return TimeZoneInfo.CreateCustomTimeZone("Turkey Time", TimeSpan.FromHours(3), "Turkey Time", "Turkey Time");
                }
            }
        }

        [HttpGet]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> GetCriticalSuccessFactors(string proposalId)
        {
            if (string.IsNullOrEmpty(proposalId)) return BadRequest("Proposal ID is required");
            var data = await _corporateProposalService.GetCriticalSuccessFactorsAsync(proposalId);
            return Json(new { success = true, data });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> UpsertCriticalSuccessFactors([FromBody] SO.Application.DTOs.ProposalModule.Corporate.CorporateCriticalSuccessFactorsDto dto)
        {
            await _corporateProposalService.UpsertCriticalSuccessFactorsAsync(dto);
            return Json(new { success = true });
        }

        // Kurumsal özet GET
        [HttpGet]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> CreateCorporateSummary(string proposalId)
        {
            if (string.IsNullOrEmpty(proposalId))
                return BadRequest("Proposal ID is required");

            var summary = await _corporateProposalService.GetProjectSummaryAsync(proposalId);
            return Json(new { success = true, data = summary });
        }

        // Kurumsal özet POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> UpsertCorporateSummary([FromBody] SO.Application.Features.Commands.ProposalModule.Corporate.UpsertCorporateProjectSummary.UpsertCorporateProjectSummaryCommand command)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Validation failed", errors = ModelState });

            var result = await _mediator.Send(command);
            return Json(new { success = result.Succeeded, id = result.Id, message = result.Message });
        }

        [HttpGet]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> GetInitiatorSponsor(string proposalId)
        {
            if (string.IsNullOrEmpty(proposalId))
                return BadRequest("Proposal ID is required");

            var data = await _corporateProposalService.GetInitiatorSponsorAsync(proposalId);
            return Json(new { success = true, data });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> UpsertInitiatorSponsor([FromBody] UpsertInitiatorSponsorRequest request)
        {
            try
            {
                // Build Initiator - only if Name is not empty
                SO.Application.Features.Commands.ProposalModule.Corporate.UpsertCorporateInitiatorSponsor.InitiatorSponsorModel? initiator = null;
                if (request.Initiator != null && !string.IsNullOrWhiteSpace(request.Initiator.Name))
                {
                    initiator = new SO.Application.Features.Commands.ProposalModule.Corporate.UpsertCorporateInitiatorSponsor.InitiatorSponsorModel
                    {
                        Name = request.Initiator.Name,
                        Role = !string.IsNullOrWhiteSpace(request.Initiator.Role) ? request.Initiator.Role : "Proje Başlatıcısı",
                        Responsibilities = request.Initiator.Responsibilities
                    };
                }

                // Build Sponsor - only if Name is not empty
                SO.Application.Features.Commands.ProposalModule.Corporate.UpsertCorporateInitiatorSponsor.InitiatorSponsorModel? sponsor = null;
                if (request.Sponsor != null && !string.IsNullOrWhiteSpace(request.Sponsor.Name))
                {
                    sponsor = new SO.Application.Features.Commands.ProposalModule.Corporate.UpsertCorporateInitiatorSponsor.InitiatorSponsorModel
                    {
                        Name = request.Sponsor.Name,
                        Role = !string.IsNullOrWhiteSpace(request.Sponsor.Role) ? request.Sponsor.Role : "Proje Destekçisi",
                        Responsibilities = request.Sponsor.Responsibilities
                    };
                }

                var command = new SO.Application.Features.Commands.ProposalModule.Corporate.UpsertCorporateInitiatorSponsor.UpsertCorporateInitiatorSponsorCommand
                {
                    ProposalId = request.ProposalId,
                    Initiator = initiator,
                    Sponsor = sponsor
                };

                var result = await _mediator.Send(command);
                return Json(new { success = result.Succeeded, message = result.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting initiator/sponsor: {ProposalId}", request?.ProposalId);
                return Json(new { success = false, message = "Kayıt sırasında hata oluştu" });
            }
        }

        [HttpGet]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> GetCustomersDeliverables(string proposalId)
        {
            if (string.IsNullOrEmpty(proposalId)) return BadRequest("Proposal ID is required");
            var data = await _corporateProposalService.GetCustomersAndDeliverablesAsync(proposalId);
            return Json(new { success = true, data });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> UpsertCustomersDeliverables([FromBody] SO.Application.Features.Commands.ProposalModule.Corporate.UpsertCorporateCustomersDeliverables.UpsertCorporateCustomersDeliverablesCommand command)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Validation failed", errors = ModelState });
            var result = await _mediator.Send(command);
            return Json(new { success = result.Succeeded, message = result.Message });
        }

        [HttpGet]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> GetProjectApproach(string proposalId)
        {
            if (string.IsNullOrEmpty(proposalId)) return BadRequest("Proposal ID is required");
            var data = await _corporateProposalService.GetProjectApproachAsync(proposalId);
            return Json(new { success = true, data });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> UpsertProjectApproach([FromBody] SO.Application.DTOs.ProposalModule.Corporate.CorporateProjectApproachDto dto)
        {
            await _corporateProposalService.UpsertProjectApproachAsync(dto);
            return Json(new { success = true });
        }

        [HttpGet]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> GetResourceRequirements(string proposalId)
        {
            if (string.IsNullOrEmpty(proposalId)) return BadRequest("Proposal ID is required");
            var data = await _corporateProposalService.GetResourceRequirementsAsync(proposalId);
            return Json(new { success = true, data });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> UpsertResourceRequirements([FromBody] SO.Application.DTOs.ProposalModule.Corporate.CorporateResourceRequirementsDto dto)
        {
            await _corporateProposalService.UpsertResourceRequirementsAsync(dto);
            return Json(new { success = true });
        }

        [HttpGet]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> GetSuccessCriteria(string proposalId)
        {
            if (string.IsNullOrEmpty(proposalId)) return BadRequest("Proposal ID is required");
            var data = await _corporateProposalService.GetSuccessCriteriaAsync(proposalId);
            return Json(new { success = true, data });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> UpsertSuccessCriteria([FromBody] SO.Application.DTOs.ProposalModule.Corporate.CorporateSuccessCriteriaDto dto)
        {
            await _corporateProposalService.UpsertSuccessCriteriaAsync(dto);
            return Json(new { success = true });
        }

        // Eski adım bazlı partial yükleme yapısı kaldırıldı.

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> UpdateSummary(string id, UpdateProposalSummaryCommandRequest request)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Proposal ID is required");
            }

            try
            {
                var form = await Request.ReadFormAsync();
                
                request.Id = id;
                
                request.CurrentStep = int.TryParse(form["CurrentStep"], out var currentStep) ? currentStep : 1;
                request.NextStep = int.TryParse(form["NextStep"], out var nextStep) ? nextStep : 1;
                
                request.ProposalName = form["ProposalName"].ToString();
                request.ProjectDescription = form["ProjectDescription"].ToString();
                
                // Teklif Süresi
                var offerDaysStr = form["OfferDurationDays"].ToString();
                request.OfferDurationDays = int.TryParse(offerDaysStr, out var offerDays) ? offerDays : (int?)null;
                
                // Teslim Süresi  
                var deliveryDaysStr = form["DeliveryDurationDays"].ToString();
                request.DeliveryDurationDays = int.TryParse(deliveryDaysStr, out var deliveryDays) ? deliveryDays : (int?)null;
                
                request.OfferOwner = form["OfferOwner"].ToString();
                request.QuantityValue = form["QuantityValue"].ToString();
                request.QuantityUnit = string.IsNullOrWhiteSpace(form["QuantityUnit"].ToString()) ? "Adet" : form["QuantityUnit"].ToString();
                request.GeneralNote = form["GeneralNote"].ToString();
                
                request.AddressId = form["AddressId"].ToString();
                
                request.TargetPrice = form["TargetPrice"].ToString();
                request.PaymentMethod = form["PaymentMethod"].ToString();
                request.PaymentTerm = form["PaymentTerm"].ToString();
                request.ValidUntilDate = DateTime.TryParse(form["ValidUntilDate"], out var validDate) ? validDate : null;
                request.CommercialNote = form["CommercialNote"].ToString();

                await _mediator.Send(request);

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    string successMessage = request.CurrentStep switch
                    {
                        1 => "Genel tanım bilgileri başarıyla kaydedildi!",
                        2 => "Ticari bilgiler başarıyla kaydedildi!",
                        3 => "Riskler başarıyla kaydedildi!",
                        _ => "Bilgiler başarıyla kaydedildi!"
                    };
                    
                    return Json(new { 
                        success = true, 
                        message = successMessage
                    });
                }
                
                TempData["SuccessMessage"] = "Ticari bilgiler başarıyla kaydedildi!";
                var from = Request.Form["from"].ToString();
                var open = from == "commercial" ? "commercial" : null;
                return RedirectToAction(nameof(Edit), new { id = id, open = open });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating summary: {ProposalId}", id);
                return View("Error");
            }
        }

        // Export Methods - Optimized
        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> ExportToWord(string id) => await ExportProposal(id, false);

        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> ExportCorporateToWord(string id) => await ExportProposal(id, true);

        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> ExportCommercialToWord(string id) => await ExportProposal(id, false);

        private async Task<IActionResult> ExportProposal(string id, bool isCorporate)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest("Proposal ID is required");
            if (!Guid.TryParse(id, out var proposalId)) return BadRequest("Invalid Proposal ID format");

            try
            {
                var bytes = isCorporate 
                    ? await _documentExportService.ExportCorporateProposalToWordAsync(proposalId)
                    : await _documentExportService.ExportProposalToWordAsync(proposalId);

                var proposal = await _mediator.Send(new GetByIdProposalQueryRequest { Id = id });
                var name = (proposal.Result as SO.Application.DTOs.ProposalModule.Proposal.SingleProposal)?.ProposalName ?? (isCorporate ? "Kurumsal_Teklif" : "Ticari_Teklif");
                var prefix = isCorporate ? "Kurumsal" : "Ticari";
                var fileName = $"{prefix}_Teklif_{name.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.docx";
                
                return File(bytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error exporting {(isCorporate ? "corporate" : "commercial")} proposal to Word: {id}");
                return BadRequest($"An error occurred while exporting the {(isCorporate ? "corporate" : "commercial")} proposal");
            }
        }

        // Competition Company CRUD
        [HttpGet]
        public async Task<IActionResult> GetCompetitionCompanies(string proposalId) => 
            await HandleAsync(async () => {
                if (string.IsNullOrEmpty(proposalId) || !Guid.TryParse(proposalId, out _))
                    return BadRequest("Invalid proposal ID");
                var result = await _competitionCompanyService.GetCompetitionCompaniesByProposalIdAsync(proposalId);
                return Json(result);
            }, "Error getting competition companies");

        [HttpPost]
        public async Task<IActionResult> CreateCompetitionCompany([FromBody] CreateCompetitionCompany request) =>
            await HandleAsync(async () => {
                await _competitionCompanyService.CreateCompetitionCompanyAsync(request);
                return Json(new { success = true, message = "Competition company created successfully" });
            }, "Error creating competition company");

        [HttpPut]
        public async Task<IActionResult> UpdateCompetitionCompany([FromBody] UpdateCompetitionCompany request) =>
            await HandleAsync(async () => {
                await _competitionCompanyService.UpdateCompetitionCompanyAsync(request);
                return Json(new { success = true, message = "Competition company updated successfully" });
            }, $"Error updating competition company: {request.Id}");

        [HttpDelete]
        public async Task<IActionResult> DeleteCompetitionCompany(string id) =>
            await HandleAsync(async () => {
                if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out _))
                    return BadRequest("Invalid company ID");
                await _competitionCompanyService.DeleteCompetitionCompanyAsync(id);
                return Json(new { success = true, message = "Competition company deleted successfully" });
            }, $"Error deleting competition company: {id}");

        private async Task<IActionResult> HandleAsync(Func<Task<IActionResult>> action, string errorMessage)
        {
            try { return await action(); }
            catch (Exception ex)
            {
                _logger.LogError(ex, errorMessage);
                return Json(new { success = false, message = errorMessage.Split(':').First() });
            }
        }

        // Business Partner CRUD (same pattern as CompetitionCompany)
        [HttpGet]
        public async Task<IActionResult> GetBusinessPartners(string proposalId) => 
            await HandleAsync(async () => {
                if (string.IsNullOrEmpty(proposalId) || !Guid.TryParse(proposalId, out _))
                    return BadRequest("Invalid proposal ID");
                var result = await _businessPartnerService.GetBusinessPartnersByProposalIdAsync(proposalId);
                return Json(result);
            }, "Error getting business partners");

        [HttpPost]
        public async Task<IActionResult> CreateBusinessPartner([FromBody] CreateBusinessPartner request) =>
            await HandleAsync(async () => {
                await _businessPartnerService.CreateBusinessPartnerAsync(request);
                return Json(new { success = true, message = "Business partner created successfully" });
            }, "Error creating business partner");

        [HttpPut]
        public async Task<IActionResult> UpdateBusinessPartner([FromBody] UpdateBusinessPartner request) =>
            await HandleAsync(async () => {
                await _businessPartnerService.UpdateBusinessPartnerAsync(request);
                return Json(new { success = true, message = "Business partner updated successfully" });
            }, $"Error updating business partner: {request.Id}");

        [HttpDelete]
        public async Task<IActionResult> DeleteBusinessPartner(string id) =>
            await HandleAsync(async () => {
                if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out _))
                    return BadRequest("Invalid partner ID");
                await _businessPartnerService.DeleteBusinessPartnerAsync(id);
                return Json(new { success = true, message = "Business partner deleted successfully" });
            }, $"Error deleting business partner: {id}");

        #region Proposal Status Management

        [HttpPost]
        public async Task<IActionResult> UpdateProposalStatus(string proposalId, int status)
        {
            if (string.IsNullOrEmpty(proposalId) || !Guid.TryParse(proposalId, out Guid id))
            {
                return Json(new { success = false, message = "Invalid proposal ID" });
            }

            try
            {
                var proposal = await _mediator.Send(new GetByIdProposalQueryRequest { Id = proposalId });
                
                if (proposal?.Result == null)
                {
                    return Json(new { success = false, message = "Proposal not found" });
                }

                var proposalDto = proposal.Result as SO.Application.DTOs.ProposalModule.Proposal.SingleProposal;
                
                // Use UpdateProposal command through MediatR (CQRS pattern)
                var updateCommand = new UpdateProposalCommandRequest
                {
                    Id = proposalId,
                    ProposalName = proposalDto?.ProposalName ?? "",
                    Status = ((SO.Domain.Enums.ProposalStatus)status).ToString()
                };

                await _mediator.Send(updateCommand);
                return Json(new { success = true, message = "Status updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating proposal status: {ProposalId}", proposalId);
                return Json(new { success = false, message = "An error occurred while updating status" });
            }
        }

        #endregion

        #region Proposal Risk Management

        [HttpGet]
        public async Task<IActionResult> GetProposalRisks(Guid proposalId)
        {
            try
            {
                var risks = await _proposalRiskService.GetRisksByProposalIdAsync(proposalId);
                return Json(risks);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting proposal risks: {ProposalId}", proposalId);
                return Json(new System.Collections.Generic.List<object>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveProposalRisks([FromBody] Application.DTOs.ProposalModule.ProposalRisk.ProposalRiskDto[] risks)
        {
            try
            {
                foreach (var risk in risks)
                {
                    if (risk.Id.HasValue && risk.Id.Value != Guid.Empty)
                    {
                        await _proposalRiskService.UpdateRiskAsync(risk);
                    }
                    else
                    {
                        await _proposalRiskService.CreateRiskAsync(risk);
                    }
                }
                return Json(new { success = true, message = "Risks saved successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving proposal risks");
                return Json(new { success = false, message = "An error occurred while saving risks" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> InitializeProposalRisks(Guid proposalId)
        {
            try
            {
                await _proposalRiskService.InitializeDefaultRisksAsync(proposalId);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initializing proposal risks: {ProposalId}", proposalId);
                return Json(new { success = false, message = ex.Message });
            }
        }

        #endregion

        [HttpGet]
        [RequirePermission(Permission.Proposals_Create)]
        public async Task<IActionResult> StartCorporate()
        {
            try
            {
                var (currentUserId, canViewAll, currentUser) = await GetCurrentUserInfoAsync();
                var accounts = await GetAccountListAsync(currentUserId, canViewAll);
                var firstAccountId = accounts?.FirstOrDefault()?.Value;
                if (string.IsNullOrEmpty(firstAccountId))
                {
                    TempData["ErrorMessage"] = "Kurumsal teklif başlatmak için önce bir müşteri oluşturmalısınız.";
                    return RedirectToAction(nameof(Index));
                }

                var createRequest = new CreateProposalCommandRequest
                {
                    AccountId = firstAccountId,
                    ProposalName = $"Kurumsal Teklif {DateTime.Now:yyyyMMdd_HHmm}",
                    PreparedBy = currentUser?.UserName ?? "",
                    IsCorporate = true
                };

                await _mediator.Send(createRequest);

                var newProposalId = await GetNewProposalIdAsync();

                return RedirectToAction(nameof(CorporateSummary), new { id = newProposalId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting corporate proposal");
                return RedirectToAction(nameof(Index));
            }
        }

        #region Commercial Proposal Actions

        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> CommercialGeneral(string id) => await LoadCommercialStep(id, 1);
        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> CommercialTrade(string id) => await LoadCommercialStep(id, 2);
        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> CommercialRisks(string id) => await LoadCommercialStep(id, 3);

        private async Task<IActionResult> LoadCommercialStep(string id, int step)
        {
            try
            {
                if (string.IsNullOrEmpty(id)) return BadRequest("Proposal ID is required");

                var proposalResponse = await _mediator.Send(new GetByIdProposalQueryRequest { Id = id });
                if (proposalResponse.Result == null) return NotFound("Proposal not found");

                var proposal = proposalResponse.Result as SO.Application.DTOs.ProposalModule.Proposal.SingleProposal;
                if (proposal == null) return NotFound("Proposal not found");

                if (IsCorporateProposal(proposal.ProposalName))
                    return RedirectToAction(nameof(CorporateSummary), new { id = id });

                ViewBag.ProposalId = id;
                ViewBag.CurrentStep = step;

                return View(proposalResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading commercial step {step} for proposal {id}");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> UpdateRisks([FromBody] UpdateRisksRequest request)
        {
            try
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    // Parse the risks JSON
                    var risksData = JsonSerializer.Deserialize<List<dynamic>>(request.Risks);
                    
                    // Convert to ProposalRiskDto array
                    var risks = new List<Application.DTOs.ProposalModule.ProposalRisk.ProposalRiskDto>();
                    
                    // Get all existing risks for this proposal first
                    var allExistingRisks = await _proposalRiskService.GetRisksByProposalIdAsync(Guid.Parse(request.ProposalId));
                    
                    foreach (var riskData in risksData)
                    {
                        var riskJson = JsonSerializer.Serialize(riskData);
                        var riskObj = JsonSerializer.Deserialize<JsonElement>(riskJson);
                        
                        // Get existing risk by title to update it
                        var existingRisk = allExistingRisks.FirstOrDefault(r => r.Title == riskObj.GetProperty("RiskFactor").GetString());
                        
                        var riskDto = new Application.DTOs.ProposalModule.ProposalRisk.ProposalRiskDto
                        {
                            Id = existingRisk?.Id,
                            ProposalId = Guid.Parse(request.ProposalId),
                            Title = riskObj.GetProperty("RiskFactor").GetString(),
                            Description = riskObj.GetProperty("Description").GetString(),
                            IsApplicable = !string.IsNullOrEmpty(riskObj.GetProperty("Description").GetString())
                        };
                        
                        risks.Add(riskDto);
                    }
                    
                    // Get the titles of risks being sent from frontend
                    var sentRiskTitles = risks.Select(r => r.Title).ToList();
                    
                    // Delete risks that are not in the sent list (user deleted them)
                    var risksToDelete = allExistingRisks.Where(r => !sentRiskTitles.Contains(r.Title)).ToList();
                    foreach (var riskToDelete in risksToDelete)
                    {
                        if (riskToDelete.Id.HasValue)
                        {
                            await _proposalRiskService.DeleteRiskAsync(riskToDelete.Id.Value);
                        }
                    }
                    
                    // Save or update risks using existing service
                    foreach (var risk in risks)
                    {
                        if (risk.Id.HasValue && risk.Id.Value != Guid.Empty)
                        {
                            await _proposalRiskService.UpdateRiskAsync(risk);
                        }
                        else
                        {
                            await _proposalRiskService.CreateRiskAsync(risk);
                        }
                    }
                    
                    return Json(new { success = true, message = "Riskler başarıyla kaydedildi!" });
                }

                return BadRequest("Invalid request");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating risks: {ProposalId}", request.ProposalId);
                return Json(new { success = false, message = "Riskler kaydedilirken bir hata oluştu" });
            }
        }

        #endregion

        #region Commercial Expenses Actions

        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> CommercialExpenses(string id) => await LoadCommercialStep(id, 4);

        [HttpGet]
        public async Task<IActionResult> GetExpenses(Guid proposalId) =>
            await HandleQueryAsync(() => _expenseService.GetExpensesByProposalIdAsync(proposalId), "expenses", new List<ExpenseDto>());

        [HttpPost]
        public async Task<IActionResult> CreateExpense([FromBody] ExpenseDto request) =>
            await HandleAsync(async () => {
                var result = await _expenseService.CreateExpenseAsync(request);
                return Json(new { success = true, id = result.Id, message = "Gider başarıyla eklendi" });
            }, "Error creating expense");

        [HttpPost]
        public async Task<IActionResult> UpdateExpense([FromBody] ExpenseDto request) =>
            await HandleAsync(async () => {
                await _expenseService.UpdateExpenseAsync(request);
                return Json(new { success = true, message = "Gider başarıyla güncellendi" });
            }, "Error updating expense");

        [HttpPost]
        public async Task<IActionResult> DeleteExpense(Guid id) =>
            await HandleAsync(async () => {
                await _expenseService.DeleteExpenseAsync(id);
                return Json(new { success = true, message = "Gider başarıyla silindi" });
            }, $"Error deleting expense: {id}");

        [HttpGet]
        public async Task<IActionResult> GetExpenseSummary(Guid proposalId)
        {
            try
            {
                var summary = await _expenseService.GetExpenseSummaryAsync(proposalId);
                return Json(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting expense summary: {ProposalId}", proposalId);
                return Json(new { success = false, message = "Gider özeti alınırken bir hata oluştu. Lütfen sayfayı yenileyin." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCurrentExchangeRates()
        {
            try
            {
                var rates = await _currencyExchangeService.GetCurrentRatesAsync();
                return Json(new 
                { 
                    usdRate = rates.UsdToTry,
                    eurRate = rates.EurToTry,
                    updatedAt = rates.UpdatedAt.ToString("yyyy-MM-dd HH:mm:ss")
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting exchange rates");
                return Json(new { success = false, message = "Döviz kurları alınamadı. Lütfen sayfayı yenileyin." });
            }
        }

        #endregion

        #region Subcontractor Expenses

        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> CommercialSubcontractors(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest("Proposal ID is required");
            
            var proposalResponse = await _mediator.Send(new GetByIdProposalQueryRequest { Id = id });
            if (proposalResponse.Result == null) return NotFound();

            ViewBag.ProposalId = id;
            return View(proposalResponse);
        }

        [HttpGet]
        public async Task<IActionResult> GetSubcontractorExpenses(Guid proposalId) =>
            await HandleQueryAsync<IEnumerable<object>>(async () => await _subcontractorExpenseService.GetSubcontractorExpensesByProposalIdAsync(proposalId), "subcontractor expenses", new List<object>());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSubcontractorExpense([FromBody] SO.Application.DTOs.ProposalModule.SubcontractorExpense.SubcontractorExpenseDto request) =>
            await HandleAsync(async () => {
                var result = await _subcontractorExpenseService.CreateSubcontractorExpenseAsync(request);
                return Json(new { success = true, data = result });
            }, "Error creating subcontractor expense");

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSubcontractorExpense([FromBody] SO.Application.DTOs.ProposalModule.SubcontractorExpense.SubcontractorExpenseDto request) =>
            await HandleAsync(async () => {
                var result = await _subcontractorExpenseService.UpdateSubcontractorExpenseAsync(request);
                return Json(new { success = true, data = result });
            }, "Error updating subcontractor expense");

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSubcontractorExpense(Guid id) =>
            await HandleAsync(async () => {
                var result = await _subcontractorExpenseService.DeleteSubcontractorExpenseAsync(id);
                return Json(new { success = result });
            }, $"Error deleting subcontractor expense: {id}");

        [HttpGet]
        public async Task<IActionResult> GetSubcontractorExpensesTotal(Guid proposalId)
        {
            try
            {
                var total = await _subcontractorExpenseService.GetSubcontractorExpensesTotalAsync(proposalId);
                return Json(new { total });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting subcontractor expenses total: {ProposalId}", proposalId);
                return Json(new { total = 0 });
            }
        }

        #endregion

        #region Unplanned Expenses Actions

        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> CommercialUnplannedExpenses(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest("Proposal ID is required");
            
            var proposalResponse = await _mediator.Send(new GetByIdProposalQueryRequest { Id = id });
            if (proposalResponse.Result == null) return NotFound();

            ViewBag.ProposalId = id;
            return View(proposalResponse);
        }

        [HttpGet]
        public async Task<IActionResult> GetUnplannedExpenses(Guid proposalId) =>
            await HandleQueryAsync<IEnumerable<object>>(async () => await _unplannedExpenseService.GetUnplannedExpensesByProposalIdAsync(proposalId), "unplanned expenses", new List<object>());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUnplannedExpense([FromBody] SO.Application.DTOs.ProposalModule.UnplannedExpense.UnplannedExpenseDto request) =>
            await HandleAsync(async () => {
                var result = await _unplannedExpenseService.CreateUnplannedExpenseAsync(request);
                return Json(new { success = true, data = result });
            }, "Error creating unplanned expense");

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUnplannedExpense([FromBody] SO.Application.DTOs.ProposalModule.UnplannedExpense.UnplannedExpenseDto request) =>
            await HandleAsync(async () => {
                var result = await _unplannedExpenseService.UpdateUnplannedExpenseAsync(request);
                return Json(new { success = true, data = result });
            }, "Error updating unplanned expense");

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUnplannedExpense(Guid id) =>
            await HandleAsync(async () => {
                var result = await _unplannedExpenseService.DeleteUnplannedExpenseAsync(id);
                return Json(new { success = result });
            }, $"Error deleting unplanned expense: {id}");

        [HttpGet]
        public async Task<IActionResult> GetUnplannedExpensesTotal(Guid proposalId)
        {
            try
            {
                var total = await _unplannedExpenseService.GetUnplannedExpensesTotalAsync(proposalId);
                return Json(new { total });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unplanned expenses total: {ProposalId}", proposalId);
                return Json(new { total = 0 });
            }
        }

        #endregion

        #region Work Plan Actions

        [HttpGet]
        public async Task<IActionResult> GetWorkPlans(Guid proposalId) =>
            await HandleQueryAsync<IEnumerable<SO.Application.DTOs.ProposalModule.WorkPlan.WorkPlanNodeDto>>(
                async () => await _workPlanService.GetWorkPlanTreeAsync(proposalId),
                "work plans",
                new List<SO.Application.DTOs.ProposalModule.WorkPlan.WorkPlanNodeDto>());

        [HttpPost]
        public async Task<IActionResult> SaveWorkPlans([FromBody] SaveWorkPlansRequest request)
        {
            try
            {
                if (request?.Items == null)
                {
                    return Json(new { success = false, message = "İş planı verisi bulunamadı." });
                }

                await _workPlanService.SaveWorkPlanTreeAsync(request.ProposalId, request.Items);

                return Json(new { success = true, message = "İş kırılım yapısı başarıyla kaydedildi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving work plan tree");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> CommercialWorkPlanDetail(Guid id)
        {
            try
            {
                var proposal = await _mediator.Send(new GetByIdProposalQueryRequest { Id = id.ToString() });
                if (proposal.Result == null)
                {
                    return NotFound();
                }

                var exchangeRates = await _currencyExchangeService.GetCurrentRatesAsync();

                ViewBag.ProposalId = id;
                ViewBag.CurrentStep = 5;
                ViewBag.WorkPlanPersonnel = WorkPlanDefaults.RoleDefinitions;
                ViewBag.WorkPlanRoots = WorkPlanDefaults.RootDefinitions;
                ViewBag.ExchangeRates = exchangeRates;
                return View(proposal);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading work plan detail for proposal {ProposalId}", id);
                return View("Error");
            }
        }

        #endregion

        #region Teknik Bölüm

        [HttpGet]
        public async Task<IActionResult> GetTechnicalSections(Guid proposalId)
        {
            try
            {
                var query = new SO.Application.Features.Queries.ProposalModule.TechnicalSection.GetTechnicalSectionsByProposalId.GetTechnicalSectionsByProposalIdQueryRequest
                {
                    ProposalId = proposalId
                };

                var result = await _mediator.Send(query);
                return Json(new { success = true, data = result.Result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Teknik bölüm verileri yüklenirken hata oluştu. ProposalId: {ProposalId}", proposalId);
                return Json(new { success = false, message = "Teknik bölüm verileri yüklenirken hata oluştu." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveTechnicalSection([FromBody] SaveTechnicalSectionRequest request)
        {
            try
            {
                if (request == null || request.TechnicalData == null || !request.TechnicalData.Any())
                    return Json(new { success = false, message = "Geçersiz veri formatı" });

                var successCount = 0;
                var errorCount = 0;

                foreach (var data in request.TechnicalData)
                {
                    try
                    {
                        // Parse "MainTitle_SubTitle" key format
                        var keyParts = data.Key?.Split('_', 2);
                        if (keyParts == null || keyParts.Length != 2)
                        {
                            _logger.LogWarning("Invalid key format: {Key}", data.Key);
                            errorCount++;
                            continue;
                        }

                        var command = new CreateTechnicalSectionCommandRequest
                        {
                            ProposalId = request.ProposalId,
                            MainTitle = keyParts[0],
                            SubTitle = keyParts[1],
                            Description = data.Value
                        };

                        var result = await _mediator.Send(command);
                        if (result.IsSuccess) successCount++;
                        else errorCount++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error saving technical section: {Key}", data.Key);
                        errorCount++;
                    }
                }

                return successCount > 0
                    ? Json(new { success = true, message = $"Başarılı: {successCount}, Hatalı: {errorCount}" })
                    : Json(new { success = false, message = "Kayıt başarısız" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SaveTechnicalSection");
                return Json(new { success = false, message = "Hata oluştu" });
            }
        }

        #endregion

        #region Teknik Bölüm Detay

        [HttpGet]
        public async Task<IActionResult> CommercialTechnicalSectionDetail(Guid id, string sectionType)
        {
            try
            {
                var query = new GetByIdProposalQueryRequest { Id = id.ToString() };
                var result = await _mediator.Send(query);

                if (result.Result == null)
                {
                    TempData["ErrorMessage"] = "Teklif bulunamadı.";
                    return RedirectToAction("Index");
                }

                ViewBag.SectionType = sectionType;
                return View(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Teknik Bölüm Detay sayfası yüklenirken hata oluştu. ProposalId: {ProposalId}, SectionType: {SectionType}", id, sectionType);
                TempData["ErrorMessage"] = "Teknik Bölüm Detay sayfası yüklenirken hata oluştu.";
                return RedirectToAction("Index");
            }
        }

        #endregion

        #region Proposal Attachments

        [HttpPost]
        [RequirePermission(Permission.Proposals_Edit)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadAttachment(Guid proposalId, IFormFileCollection files)
        {
            try
            {
                if (files == null || files.Count == 0)
                {
                    return Json(new { success = false, message = "Dosya seçilmedi!" });
                }

                var proposal = await _proposalReadRepository.GetByIdAsync(proposalId.ToString());
                if (proposal == null)
                {
                    return Json(new { success = false, message = "Teklif bulunamadı!" });
                }

                var uploadedFiles = new List<ProposalAttachmentItem>();
                var uploadPath = $"proposals/{proposalId}/attachments";

                foreach (var file in files)
                {
                    if (file.Length > 0)
                    {
                        // Dosyayı yükle
                        var uploadResult = await _storageService.UploadAsync(uploadPath, new FormFileCollection { file });
                        
                        if (uploadResult != null && uploadResult.Any())
                        {
                            var uploadedFile = uploadResult.First();
                            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                            var fileType = fileExtension.TrimStart('.').ToUpperInvariant();

                            // LocalStorage tam path döndürüyor (pathOrContainerName), relative path'e çevir
                            // pathOrContainerName formatı: C:\...\wwwroot\proposals\{proposalId}\attachments\filename
                            // Biz sadece relative path'i saklamalıyız: proposals/{proposalId}/attachments
                            var relativePath = uploadPath; // Zaten relative path olarak tanımladık

                            // Veritabanına kaydet
                            var attachment = new ProposalAttachment
                            {
                                Id = Guid.NewGuid(),
                                ProposalId = proposalId,
                                FileName = uploadedFile.fileName,
                                OriginalFileName = file.FileName,
                                FilePath = relativePath, // Relative path sakla
                                FileType = fileType,
                                FileSizeInBytes = file.Length,
                                Description = null
                            };

                            await _attachmentWriteRepository.AddAsync(attachment);
                            await _attachmentWriteRepository.SaveAsync();

                            var currentUser = await _userManager.GetUserAsync(User);
                            uploadedFiles.Add(new ProposalAttachmentItem
                            {
                                FileName = attachment.FileName,
                                OriginalFileName = attachment.OriginalFileName,
                                FileType = attachment.FileType,
                                FileSizeInKb = (long)(attachment.FileSizeInBytes / 1024.0),
                                UploadedAt = attachment.CreatedDate,
                                UploadedBy = currentUser?.FullName ?? currentUser?.UserName ?? "Bilinmeyen"
                            });
                        }
                    }
                }

                return Json(new { 
                    success = true, 
                    message = $"{uploadedFiles.Count} dosya başarıyla yüklendi!",
                    files = uploadedFiles
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Dosya yükleme hatası: {ProposalId}", proposalId);
                return Json(new { success = false, message = "Dosya yükleme hatası: " + ex.Message });
            }
        }

        [HttpPost]
        [RequirePermission(Permission.Proposals_Edit)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAttachment([FromBody] DeleteAttachmentRequest request)
        {
            try
            {
                if (request == null || request.AttachmentId == Guid.Empty)
                {
                    return Json(new { success = false, message = "Geçersiz istek!" });
                }

                var attachment = await _attachmentReadRepository.GetByIdAsync(request.AttachmentId.ToString());
                if (attachment == null || attachment.IsDeleted)
                {
                    return Json(new { success = false, message = "Dosya bulunamadı!" });
                }

                // Dosyayı fiziksel olarak sil
                try
                {
                    // LocalStorage.DeleteAsync tam path bekliyor
                    var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, attachment.FilePath.Replace('/', Path.DirectorySeparatorChar));
                    await _storageService.DeleteAsync(fullPath, attachment.FileName);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Fiziksel dosya silinemedi: {FilePath}/{FileName}", attachment.FilePath, attachment.FileName);
                }

                // Veritabanından soft delete
                attachment.IsDeleted = true;
                _attachmentWriteRepository.Update(attachment);
                await _attachmentWriteRepository.SaveAsync();

                return Json(new { success = true, message = "Dosya başarıyla silindi!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Dosya silme hatası: {AttachmentId}", request?.AttachmentId);
                return Json(new { success = false, message = "Dosya silme hatası: " + ex.Message });
            }
        }

        [HttpGet]
        [RequirePermission(Permission.Proposals_ReadOwn)]
        public async Task<IActionResult> DownloadAttachment(Guid attachmentId)
        {
            try
            {
                var attachment = await _attachmentReadRepository.GetByIdAsync(attachmentId.ToString());
                if (attachment == null || attachment.IsDeleted)
                {
                    return NotFound("Dosya bulunamadı!");
                }

                // FilePath relative path olarak saklanıyor: proposals/{proposalId}/attachments
                // Eğer tam path kaydedilmişse (eski kayıtlar), onu da handle et
                string filePath;
                
                if (attachment.FilePath.Contains(_webHostEnvironment.WebRootPath))
                {
                    // Eski kayıt: Tam path kaydedilmiş
                    filePath = Path.Combine(attachment.FilePath, attachment.FileName);
                }
                else
                {
                    // Yeni kayıt: Relative path kaydedilmiş
                    var relativePath = attachment.FilePath.Replace('/', Path.DirectorySeparatorChar);
                    filePath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath, attachment.FileName);
                }
                
                _logger.LogInformation("Dosya indirme - FilePath: {FilePath}, FileName: {FileName}, FullPath: {FullPath}, Exists: {Exists}", 
                    attachment.FilePath, attachment.FileName, filePath, System.IO.File.Exists(filePath));
                
                if (!System.IO.File.Exists(filePath))
                {
                    // Alternatif path'leri dene
                    var altPaths = new List<string>
                    {
                        filePath,
                        Path.Combine(_webHostEnvironment.WebRootPath, attachment.FilePath, attachment.FileName),
                        Path.Combine(_webHostEnvironment.WebRootPath, attachment.FilePath.Replace('\\', Path.DirectorySeparatorChar), attachment.FileName)
                    };
                    
                    // Eğer relative path ise, tam path olarak da dene
                    if (!attachment.FilePath.Contains(_webHostEnvironment.WebRootPath))
                    {
                        altPaths.Add(Path.Combine(attachment.FilePath, attachment.FileName));
                    }
                    
                    filePath = altPaths.FirstOrDefault(p => System.IO.File.Exists(p));
                    
                    if (filePath == null)
                    {
                        _logger.LogWarning("Dosya bulunamadı - Denenen path'ler: {Paths}", string.Join(", ", altPaths));
                        return NotFound($"Dosya fiziksel olarak bulunamadı! Path: {attachment.FilePath}/{attachment.FileName}");
                    }
                }

                var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                var contentType = "application/octet-stream";
                
                // Dosya tipine göre content type belirle
                var extension = Path.GetExtension(attachment.OriginalFileName).ToLowerInvariant();
                switch (extension)
                {
                    case ".pdf":
                        contentType = "application/pdf";
                        break;
                    case ".doc":
                        contentType = "application/msword";
                        break;
                    case ".docx":
                        contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                        break;
                    case ".xls":
                        contentType = "application/vnd.ms-excel";
                        break;
                    case ".xlsx":
                        contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        break;
                    case ".jpg":
                    case ".jpeg":
                        contentType = "image/jpeg";
                        break;
                    case ".png":
                        contentType = "image/png";
                        break;
                    case ".gif":
                        contentType = "image/gif";
                        break;
                    case ".txt":
                        contentType = "text/plain";
                        break;
                    default:
                        contentType = "application/octet-stream";
                        break;
                }

                return File(fileBytes, contentType, attachment.OriginalFileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Dosya indirme hatası: {AttachmentId}", attachmentId);
                return StatusCode(500, "Dosya indirme hatası: " + ex.Message);
            }
        }

        #endregion

    }

    public class SaveWorkPlansRequest
    {
        public Guid ProposalId { get; set; }
        public List<WorkPlanNodeDto> Items { get; set; } = new List<WorkPlanNodeDto>();
    }

    public class SaveTechnicalSectionRequest
    {
        public Guid ProposalId { get; set; }
        public Dictionary<string, string> TechnicalData { get; set; } = new Dictionary<string, string>();
    }

    public class UpsertInitiatorSponsorRequest
    {
        [System.Text.Json.Serialization.JsonPropertyName("proposalId")]
        public string ProposalId { get; set; } = string.Empty;
        [System.Text.Json.Serialization.JsonPropertyName("initiator")]
        public InitiatorSponsorItem? Initiator { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("sponsor")]
        public InitiatorSponsorItem? Sponsor { get; set; }
    }

    public class InitiatorSponsorItem
    {
        [System.Text.Json.Serialization.JsonPropertyName("role")]
        public string Role { get; set; } = string.Empty;
        [System.Text.Json.Serialization.JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [System.Text.Json.Serialization.JsonPropertyName("responsibilities")]
        public string? Responsibilities { get; set; }
    }

    public class AddProposalNoteRequest
    {
        public Guid ProposalId { get; set; }
        public string NoteContent { get; set; } = string.Empty;
    }

    public class NoteActionRequest
    {
        public Guid NoteId { get; set; }
    }

    public class UpdateNoteRequest : NoteActionRequest
    {
        public string Content { get; set; } = string.Empty;
    }

    public class DeleteAttachmentRequest
    {
        public Guid AttachmentId { get; set; }
    }
}