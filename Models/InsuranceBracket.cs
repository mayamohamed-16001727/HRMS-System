using System;
using System.Collections.Generic;

namespace WebApplication_4.Models;

public partial class InsuranceBracket
{
    public int BracketId { get; set; }

    public decimal MinSalary { get; set; }

    public decimal MaxSalary { get; set; }

    public decimal EmployeeContributionPct { get; set; }

    public decimal EmployerContributionPct { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }
}
