using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using WebApplication_4.Models;

namespace WebApplication_4.Controllers
{
    public class AccountController : Controller
    {
        private readonly HRMSContext _context;

        public AccountController(HRMSContext context)
        {
            _context = context;
        }

       
        [HttpGet]
        public IActionResult Register()
        {
            ViewData["Roles"] = new SelectList(_context.Roles, "RoleId", "RoleName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(EmployeeRegisterDto model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await using var connection = _context.Database.GetDbConnection();
                await connection.OpenAsync();

               
                await using var command = connection.CreateCommand();
                command.CommandText = "CreateEmployeeProfile";
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@FirstName", model.FirstName));
                command.Parameters.Add(new SqlParameter("@LastName", model.LastName));
                command.Parameters.Add(new SqlParameter("@DepartmentID", model.DepartmentId));
                command.Parameters.Add(new SqlParameter("@RoleID", model.RoleId));
                command.Parameters.Add(new SqlParameter("@HireDate", model.HireDate));
                command.Parameters.Add(new SqlParameter("@Email", model.Email ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@Phone", model.Phone ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@NationalID", model.NationalID ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@DateOfBirth", model.DateOfBirth ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@CountryOfBirth", model.CountryOfBirth ?? (object)DBNull.Value));

                await using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    TempData["SuccessMessage"] = reader.GetString(0);
                }
               await using var updateCmd = connection.CreateCommand();
                updateCmd.CommandText = "UPDATE Employee SET Password = '1234' WHERE EmployeeId = SCOPE_IDENTITY()";
                updateCmd.CommandType = CommandType.Text;
        await updateCmd.ExecuteNonQueryAsync();
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Login");
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
           
            if (!ModelState.IsValid) return View(loginDto);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == loginDto.Email);

            if (employee == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(loginDto);
            }

          
            if (loginDto.Password != "1234")
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(loginDto);
            }

            var role = await _context.EmployeeRoles
                .Include(er => er.Role)
                .Where(er => er.EmployeeId == employee.EmployeeId)
                .Select(er => er.Role.RoleName)
                .FirstOrDefaultAsync();

            if (role == null)
            {
                ModelState.AddModelError(string.Empty, "No Role Assigned. Please contact an administrator.");
                return View(loginDto);
            }

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, employee.EmployeeId.ToString()),
            new Claim(ClaimTypes.Name, $"{employee.FirstName} {employee.LastName}"),
            new Claim(ClaimTypes.Role, role)
        };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(principal);

            return role switch
            {
                "SystemAdmin" => RedirectToAction("AdminDashboard", "Admin"),
                "HRAdmin" => RedirectToAction("HRDashboard", "HR"),
                "Manager" => RedirectToAction("ManagerDashboard", "Manager"),
                _ => RedirectToAction("Dashboard", "Employee") 
            };
        }

        

        [HttpGet]
        [AllowAnonymous]
        public  IActionResult CreatePersonalAccount()
        {
         

            return View(new AdminCreateEmployeeDto());
        }

        
        [HttpPost]
       [Authorize(Roles = "HRAdmin,Manager,SystemAdmin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePersonalAccount(AdminCreateEmployeeDto model)
        {
            if (!ModelState.IsValid)
            {
                
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine(error.ErrorMessage);
                }
                return View(model);
            }
           

            int newEmployeeId = 0;
            string fullName = $"{model.FirstName} {model.LastName}".Trim();

            try
            {
                await using var connection = _context.Database.GetDbConnection();
                await connection.OpenAsync();

                await using (var command = connection.CreateCommand())
                {
                    command.CommandText = "AddEmployee";
                    command.CommandType = CommandType.StoredProcedure;

                    
                    var employeeIdParam = new SqlParameter("@EmployeeID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(employeeIdParam);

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

                  
                    await command.ExecuteNonQueryAsync();

                   
                    if (employeeIdParam.Value != DBNull.Value)
                    {
                        newEmployeeId = (int)employeeIdParam.Value;
                    }
                    else
                    {
                        throw new InvalidOperationException("AddEmployee stored procedure did not return a valid Employee ID.");
                    }
                }

                if (newEmployeeId > 0 && model.RoleId.HasValue && model.RoleId.Value > 0)
                {
                    await using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "AssignRole";
                        command.CommandType = CommandType.StoredProcedure;

                       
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

                return RedirectToAction("Login");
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
    }
}