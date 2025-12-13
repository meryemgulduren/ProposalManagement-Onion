using SO.Application.DTOs.ProposalModule.WorkPlan;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SO.Application.Abstractions.Services.ProposalModule
{
    public interface IWorkPlanService
    {
        Task<List<WorkPlanNodeDto>> GetWorkPlanTreeAsync(Guid proposalId);
        Task SaveWorkPlanTreeAsync(Guid proposalId, IEnumerable<WorkPlanNodeDto> nodes);
    }
}
