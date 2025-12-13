using SO.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SO.Domain.Entities.ProposalModule
{
    public class WorkPlanItem : BaseEntity
    {
        public Guid ProposalId { get; set; }

        public Guid? ParentId { get; set; }

        [Required]
        [StringLength(32)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Resources { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? WorkingHours { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? OvertimeHours { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? WeekendHours { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? PerDiem { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? UnitRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalAmount { get; set; }

        [StringLength(64)]
        public string? ResponsibleKey { get; set; }

        [StringLength(150)]
        public string? ResponsibleName { get; set; }

        [StringLength(64)]
        public string? SystemKey { get; set; }

        public bool IsSystemRoot { get; set; }

        public int? StartMonth { get; set; }

        public int? DurationMonths { get; set; }

        public int DisplayOrder { get; set; }

        [ForeignKey(nameof(ParentId))]
        public virtual WorkPlanItem? Parent { get; set; }

        public virtual ICollection<WorkPlanItem> Children { get; set; } = new List<WorkPlanItem>();

        public virtual Proposal Proposal { get; set; } = null!;
    }
}

