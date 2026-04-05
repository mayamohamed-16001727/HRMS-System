using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebApplication_4.Models;


public class AdminController : Controller
{
    private readonly HRMSContext _context;

    public AdminController(HRMSContext context)
    {
        _context = context;
    }

    // GET: Admin/AdminDashboard
    [Authorize(Roles = "SystemAdmin")]
    public async Task<IActionResult> AdminDashboard()
    {
        // Fetch basic stats
        var totalEmployees = await _context.Employees.CountAsync();
        var totalManagers = await _context.EmployeeRoles
            .CountAsync(er => er.Role.RoleName == "Manager");
        var totalHRAdmins = await _context.EmployeeRoles
            .CountAsync(er => er.Role.RoleName == "HRAdmin");

        ViewData["TotalEmployees"] = totalEmployees;
        ViewData["TotalManagers"] = totalManagers;
        ViewData["TotalHRAdmins"] = totalHRAdmins;

        // Optionally, fetch recent employees
        var recentEmployees = await _context.Employees
     .Include(e => e.Department)
     .Include(e => e.EmployeeRoles)
         .ThenInclude(er => er.Role)
     .OrderByDescending(e => e.HireDate)
     .Take(5)
     .ToListAsync();
        return View(recentEmployees);
    }
    // GET: Admin/CreatePersonalAccount
   /* [AllowAnonymous] // So a new admin can register themselves
    public async Task<IActionResult> CreatePersonalAccount()
    {
        // Populate Roles dropdown
        ViewData["Roles"] = new SelectList(await _context.Roles.ToListAsync(), "RoleId", "RoleName");

        // Optional: populate Departments dropdown if needed
        ViewData["Departments"] = new SelectList(await _context.Departments.ToListAsync(), "DepartmentId", "DepartmentName");

        return View(new AdminCreateEmployeeDto());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePersonalAccount(AdminCreateEmployeeDto model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Roles"] = new SelectList(await _context.Roles.ToListAsync(), "RoleId", "RoleName", model.RoleId);
            ViewData["Departments"] = new SelectList(await _context.Departments.ToListAsync(), "DepartmentId", "DepartmentName", model.DepartmentId);
            return View(model);
        }

        try
        {
            // Use selected role (Manager, HRAdmin, etc.)
            var roleId = model.RoleId ?? throw new System.Exception("Please select a role.");

            // Open connection for stored procedure
            await using var connection = _context.Database.GetDbConnection();
            await connection.OpenAsync();
            await using var cmd = connection.CreateCommand();
            cmd.CommandText = "CreateEmployeeProfile";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@FirstName", model.FirstName ?? ""));
            cmd.Parameters.Add(new SqlParameter("@LastName", model.LastName ?? ""));
            cmd.Parameters.Add(new SqlParameter("@DepartmentID", model.DepartmentId.HasValue ? model.DepartmentId : DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@RoleID", roleId));
            cmd.Parameters.Add(new SqlParameter("@HireDate", model.HireDate));
            cmd.Parameters.Add(new SqlParameter("@Email", string.IsNullOrEmpty(model.Email) ? DBNull.Value : model.Email));
            cmd.Parameters.Add(new SqlParameter("@Phone", string.IsNullOrEmpty(model.Phone) ? DBNull.Value : model.Phone));
            cmd.Parameters.Add(new SqlParameter("@NationalID", DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@DateOfBirth", DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@CountryOfBirth", DBNull.Value));

            var result = await cmd.ExecuteScalarAsync();
            TempData["Success"] = result?.ToString() ?? "Employee account created successfully!";

            return RedirectToAction("Login", "Account");
        }
        catch (System.Exception ex)
        {
            ModelState.AddModelError("", "Error: " + ex.Message);


            return View(model);
        }
    }*/







    /* private void LoadDropdowns()
     {
         ViewData["Departments"] = new SelectList(
             _context.Departments.ToList(),
             "DepartmentId",
             "DepartmentName"
         );

         ViewData["Positions"] = new SelectList(
             _context.Positions.ToList(),
             "PositionId",
             "PositionTitle"
         );

         ViewData["Managers"] = new SelectList(
             _context.Employees
                 .Where(e => _context.EmployeeRoles
                     .Any(er => er.EmployeeId == e.EmployeeId &&
                               er.Role.RoleName == "Manager"))
                 .ToList(),
             "EmployeeId",
             "FirstName"
         );

         ViewData["Roles"] = new SelectList(
             _context.Roles.ToList(),
             "RoleId",
             "RoleName"
         );
     }*/
    private async Task AssignRole(int employeeId, int roleId)
    {
        await using var connection = _context.Database.GetDbConnection();
        await connection.OpenAsync();

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "AssignRole";
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.Add(new SqlParameter("@EmployeeID", employeeId));
        cmd.Parameters.Add(new SqlParameter("@RoleID", roleId));

        await cmd.ExecuteNonQueryAsync();
    }


    // GET: Admin/CreateEmployee



    // POST: Admin/CreateEmployee

    [HttpGet]
    [Authorize]
    public IActionResult CreateEmployee()
    {
        // No need for dropdowns here if SP handles default Role/Department
        return View(new AdminCreateEmployeeDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateEmployee(AdminCreateEmployeeDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        int newEmployeeId = 0;
        string fullName = $"{model.FirstName} {model.LastName}".Trim();

        try
        {
            await using var connection = _context.Database.GetDbConnection();
            await connection.OpenAsync();

            // -----------------------------------------------------------
            // 1. CALL: AddEmployee (User Story 1.2)
            // -----------------------------------------------------------
            await using (var command = connection.CreateCommand())
            {
                command.CommandText = "AddEmployee";
                command.CommandType = CommandType.StoredProcedure;

                // --- Define @EmployeeID as the OUTPUT Parameter ---
                var employeeIdParam = new SqlParameter("@EmployeeID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output // CRITICAL FIX: To capture the new ID
                };
                command.Parameters.Add(employeeIdParam);


                // --- Input Parameter Mapping (24 Parameters) ---
                command.Parameters.Add(new SqlParameter("@FullName", fullName));
                command.Parameters.Add(new SqlParameter("@NationalID", model.NationalID ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@DateOfBirth", model.DateOfBirth == default ? (object)DBNull.Value : model.DateOfBirth));
                command.Parameters.Add(new SqlParameter("@CountryOfBirth", model.CountryOfBirth ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@Phone", model.Phone ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@Email", model.Email ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@Address", model.Address ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@EmergencyContactName", model.EmergencyContactName ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@EmergencyContactPhone", model.EmergencyContactPhone ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@Relationship", model.Relationship ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@Biography", model.Biography ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@EmploymentProgress", model.EmploymentProgress ?? "Hired"));
                command.Parameters.Add(new SqlParameter("@AccountStatus", model.AccountStatus ?? "Pending"));
                command.Parameters.Add(new SqlParameter("@EmploymentStatus", model.EmploymentStatus ?? "Full-Time"));
                command.Parameters.Add(new SqlParameter("@HireDate", model.HireDate == default ? (object)DBNull.Value : model.HireDate));
                command.Parameters.Add(new SqlParameter("@IsActive", model.IsActive));
                command.Parameters.Add(new SqlParameter("@ProfileCompletion", model.ProfileCompletion));
                command.Parameters.Add(new SqlParameter("@DepartmentID", model.DepartmentId ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@PositionID", model.PositionId ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@ManagerID", model.ManagerId ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@ContractID", model.ContractId == 0 ? (object)DBNull.Value : model.ContractId));
                command.Parameters.Add(new SqlParameter("@TaxFormID", model.TaxFormId == 0 ? (object)DBNull.Value : model.TaxFormId));
                command.Parameters.Add(new SqlParameter("@SalaryTypeID", model.SalaryTypeId == 0 ? (object)DBNull.Value : model.SalaryTypeId));
                command.Parameters.Add(new SqlParameter("@PayGradeID", model.PayGradeId == 0 ? (object)DBNull.Value : model.PayGradeId));

                // Execute the stored procedure (ExecuteNonQuery as we are using OUTPUT)
                await command.ExecuteNonQueryAsync();

                // Read the OUTPUT Parameter value after execution
                if (employeeIdParam.Value != DBNull.Value)
                {
                    newEmployeeId = (int)employeeIdParam.Value;
                }
                else
                {
                    // Throw an exception if the ID wasn't returned
                    throw new InvalidOperationException("AddEmployee stored procedure did not return a valid Employee ID.");
                }
            }

            // -----------------------------------------------------------
            // 2. CALL: AssignRole (User Story 1.4) - CORRECTED
            // -----------------------------------------------------------
            if (newEmployeeId > 0 && model.RoleId.HasValue && model.RoleId.Value > 0)
            {
                await using (var command = connection.CreateCommand())
                {
                    command.CommandText = "AssignRole";
                    command.CommandType = CommandType.StoredProcedure;

                    // CRITICAL FIX: Changed parameter name from @EmployeeIDint to @EmployeeID
                    command.Parameters.Add(new SqlParameter("@EmployeeID", newEmployeeId));
                    command.Parameters.Add(new SqlParameter("@RoleID", model.RoleId.Value));

                    await command.ExecuteNonQueryAsync();

                    TempData["SuccessMessage"] = $"Employee {fullName} created (ID: {newEmployeeId}) and role assigned successfully!";
                }
            }
            else if (newEmployeeId > 0)
            {
                TempData["SuccessMessage"] = $"Employee {fullName} created (ID: {newEmployeeId}). Role assignment skipped (no RoleID provided).";
            }

            return RedirectToAction("AdminDashboard");
        }
        catch (SqlException ex)
        {
            ModelState.AddModelError("", "Database Error during employee creation/role assignment: " + ex.Message);
            return View(model);
        }
        catch (System.Exception ex)
        {
            ModelState.AddModelError("", "An unexpected error occurred: " + ex.Message);
            return View(model);
        }
    }


    [Authorize]
    public async Task<IActionResult> EditEmployee(int id)
    {
        var employee = await _context.Employees
            .Include(e => e.EmployeeRoles)
            .FirstOrDefaultAsync(e => e.EmployeeId == id);

        if (employee == null)
            return NotFound();

        var model = new EditEmployeeDto
        {
            EmployeeId = employee.EmployeeId,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Phone = employee.Phone,
            DepartmentId = employee.DepartmentId,
            PositionId = employee.PositionId,
            ManagerId = employee.ManagerId,
            RoleId = employee.EmployeeRoles.FirstOrDefault()?.RoleId
        };

        ViewData["Departments"] = new SelectList(
            await _context.Departments.ToListAsync(), "DepartmentId", "DepartmentName", model.DepartmentId);

        ViewData["Positions"] = new SelectList(
            await _context.Positions.ToListAsync(), "PositionId", "PositionTitle", model.PositionId);

        ViewData["Managers"] = new SelectList(
            await _context.Employees.ToListAsync(), "EmployeeId", "FullName", model.ManagerId);

        ViewData["Roles"] = new SelectList(
            await _context.Roles.ToListAsync(), "RoleId", "RoleName", model.RoleId);

        return View(model);
    }
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditEmployee(EditEmployeeDto model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Departments"] = new SelectList(await _context.Departments.ToListAsync(), "DepartmentId", "DepartmentName", model.DepartmentId);
            ViewData["Positions"] = new SelectList(await _context.Positions.ToListAsync(), "PositionId", "PositionTitle", model.PositionId);
            ViewData["Managers"] = new SelectList(await _context.Employees.ToListAsync(), "EmployeeId", "FullName", model.ManagerId);
            ViewData["Roles"] = new SelectList(await _context.Roles.ToListAsync(), "RoleId", "RoleName", model.RoleId);
            return View(model);
        }

        // Fields MUST match the AllowedFields list in the stored procedure
        var fieldsToUpdate = new Dictionary<string, object?>
    {
        { "first_name", model.FirstName },
        { "last_name", model.LastName },
        { "email", model.Email },
        { "phone", model.Phone },
        { "department_id", model.DepartmentId },
        { "position_id", model.PositionId },
        { "manager_id", model.ManagerId }
    };

        await using var connection = _context.Database.GetDbConnection();
        await connection.OpenAsync();

        foreach (var field in fieldsToUpdate)
        {
            await using var cmd = connection.CreateCommand();
            cmd.CommandText = "UpdateEmployeeProfile";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@EmployeeID", model.EmployeeId));
            cmd.Parameters.Add(new SqlParameter("@FieldName", field.Key));
            cmd.Parameters.Add(new SqlParameter("@NewValue",
                field.Value?.ToString() ?? (object)DBNull.Value));

            await cmd.ExecuteScalarAsync();
        }

   
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SetProfileCompleteness";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@EmployeeID", model.EmployeeId));
            cmd.Parameters.Add(new SqlParameter("@CompletenessPercentage", 80));
            await cmd.ExecuteNonQueryAsync();
        }

       
        if (model.RoleId.HasValue)
        {
            var existingRole = await _context.EmployeeRoles
                .FirstOrDefaultAsync(er => er.EmployeeId == model.EmployeeId);

            if (existingRole != null)
                existingRole.RoleId = model.RoleId.Value;
            else
                _context.EmployeeRoles.Add(new EmployeeRole
                {
                    EmployeeId = model.EmployeeId,
                    RoleId = model.RoleId.Value,
                    AssignedDate = DateOnly.FromDateTime(DateTime.Today)
                });

            await _context.SaveChangesAsync();
        }

        TempData["Success"] = $"Employee ID {model.EmployeeId} updated successfully.";
        return RedirectToAction("HRDashboard", "HR");
    }

}