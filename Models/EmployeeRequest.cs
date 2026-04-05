using System;
using System.Collections.Generic;

namespace WebApplication_4.Models;

public partial class EmployeeRequest
{
    public int RequestId { get; set; }

    public int? EmployeeId { get; set; }

    public string? RequestType { get; set; }

    public DateTime? RequestDate { get; set; }

    public string? Status { get; set; }
}
