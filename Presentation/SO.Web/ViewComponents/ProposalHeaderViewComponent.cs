using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SO.Application.DTOs.ProposalModule;
using SO.Application.Repositories;
using SO.Domain.Entities.ProposalModule;
using SO.Domain.Entities.Identity;

namespace SO.Web.ViewComponents
{
    public class ProposalHeaderViewComponent : ViewComponent
    {
        private readonly IReadRepository<Proposal> _proposalReadRepository;
        private readonly UserManager<AppUser> _userManager;

        public ProposalHeaderViewComponent(
            IReadRepository<Proposal> proposalReadRepository,
            UserManager<AppUser> userManager)
        {
            _proposalReadRepository = proposalReadRepository;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync(Guid proposalId)
        {
            if (proposalId == Guid.Empty)
            {
                return View(new ProposalHeaderViewModel());
            }

            var proposal = await _proposalReadRepository
                .GetWhere(p => p.Id == proposalId, tracking: false)
                .Include(p => p.Account)
                .FirstOrDefaultAsync();

            if (proposal == null)
            {
                return View(new ProposalHeaderViewModel());
            }

            // Kullanıcı adını çek (CreatedById varsa)
            string? createdByUserName = null;
            if (!string.IsNullOrEmpty(proposal.CreatedById))
            {
                var user = await _userManager.FindByIdAsync(proposal.CreatedById);
                createdByUserName = user?.FullName ?? user?.UserName ?? proposal.CreatedById;
            }

            var viewModel = new ProposalHeaderViewModel
            {
                Id = proposal.Id,
                ProposalCode = proposal.ProposalCode,
                ProposalName = proposal.ProposalName,
                CompanyName = proposal.Account?.CompanyName ?? string.Empty,
                PreparedBy = proposal.PreparedBy,
                CreatedByUserName = createdByUserName
            };

            return View(viewModel);
        }
    }
}

