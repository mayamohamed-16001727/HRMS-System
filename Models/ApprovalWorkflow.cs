using System;
using System.Collections.Generic;

namespace WebApplication_4.Models;

public partial class ApprovalWorkflow
{
    public int WorkflowId { get; set; }

    public string? WorkflowType { get; set; }

    public decimal? ThresholdAmount { get; set; }

    public int? ApproverRole { get; set; }

    public int? CreatedBy { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<ApprovalWorkflowStep> ApprovalWorkflowSteps { get; set; } = new List<ApprovalWorkflowStep>();

    public virtual Role? ApproverRoleNavigation { get; set; }

    public virtual Employee? CreatedByNavigation { get; set; }
}
