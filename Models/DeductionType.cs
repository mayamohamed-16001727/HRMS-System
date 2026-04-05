using System;
using System.Collections.Generic;

namespace WebApplication_4.Models;

public partial class DeductionType
{
    public int DeductionId { get; set; }

    public string? DeductionType1 { get; set; }

    public decimal? Percentage { get; set; }
}
