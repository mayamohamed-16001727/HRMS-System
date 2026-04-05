using System;
using System.Collections.Generic;

namespace WebApplication_4.Models;

public partial class DeductionPolicy
{
    public int PolicyId { get; set; }

    public string? DeductionReason { get; set; }

    public string? CalculationMode { get; set; }

    public virtual PayrollPolicy Policy { get; set; } = null!;
}
