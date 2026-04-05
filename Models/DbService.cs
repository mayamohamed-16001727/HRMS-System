using System.Data;
using Microsoft.Data.SqlClient;


namespace HRMS.API.Services
{
    public class DbService
    {
        private readonly IConfiguration _config;

        public DbService(IConfiguration config)
        {
            _config = config;
        }

        public IDbConnection CreateConnection()
            => new SqlConnection(_config.GetConnectionString("DefaultConnection"));
    



/*public Employees ViewEmployee(int employeeId)
        {
            using SqlConnection con = new(_connection);
            using SqlCommand cmd = new("ViewEmployeeInfo", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

            con.Open();
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new Employee
            {
                EmployeeId = employeeId,
                FullName = r["FullName"].ToString(),
                Email = r["email"].ToString(),
                Phone = r["phone"].ToString(),
                Department = r["department_name"].ToString(),
                Position = r["position_title"].ToString(),
                EmploymentStatus = r["employment_status"].ToString()
            };
        }

        public string UpdateEmployeeContact(int id, string email, string phone, string address)
        {
            using SqlConnection con = new(_connection);
            using SqlCommand cmd = new("UpdateEmployeeInfo", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeID", id);
            cmd.Parameters.AddWithValue("@Email", (object?)email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Phone", (object?)phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", (object?)address ?? DBNull.Value);

            con.Open();
            return cmd.ExecuteScalar()?.ToString();
        }

        public string CreateContract(int employeeId, string type, DateTime start, DateTime end)
        {
            using SqlConnection con = new(_connection);
            using SqlCommand cmd = new("CreateContract", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
            cmd.Parameters.AddWithValue("@Type", type);
            cmd.Parameters.AddWithValue("@StartDate", start);
            cmd.Parameters.AddWithValue("@EndDate", end);

            con.Open();
            return cmd.ExecuteScalar()?.ToString();
        }

        public List<ShiftSchedule> GetAllShifts()
        {
            List<ShiftSchedule> shifts = new();

            using SqlConnection con = new(_conn);
            using SqlCommand cmd = new("GetAllShifts", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            using var r = cmd.ExecuteReader();

            while (r.Read())
            {
                shifts.Add(new ShiftSchedule
                {
                    ShiftId = (int)r["shift_id"],
                    Name = r["shift_name"].ToString(),
                    StartTime = (TimeSpan)r["start_time"],
                    EndTime = (TimeSpan)r["end_time"],
                    IsRotational = (bool)r["is_rotational"]
                });
            }

            return shifts;
        }
        public List<Attendance> ViewEmployeeAttendance(int employeeId)
        {
            List<Attendance> list = new();

            using SqlConnection con = new(_conn);
            using SqlCommand cmd = new("ViewEmployeeAttendance", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

            con.Open();
            using var r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new Attendance
                {
                    AttendanceDate = (DateTime)r["attendance_date"],
                    CheckIn = (TimeSpan)r["check_in"],
                    CheckOut = (TimeSpan)r["check_out"],
                    Status = r["status"].ToString()
                });
            }

            return list;
        }

        public string SubmitLeaveRequest(
        int employeeId,
        int leaveTypeId,
        DateTime startDate,
        DateTime endDate,
        string reason)
        {
            using SqlConnection con = new(_conn);
            using SqlCommand cmd = new("SubmitLeaveRequest", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
            cmd.Parameters.AddWithValue("@LeaveTypeID", leaveTypeId);
            cmd.Parameters.AddWithValue("@StartDate", startDate);
            cmd.Parameters.AddWithValue("@EndDate", endDate);
            cmd.Parameters.AddWithValue("@Reason", reason);

            con.Open();
            return cmd.ExecuteScalar()?.ToString();
        }
        public List<LeaveRequest> ViewEmployeeLeaves(int employeeId)
        {
            List<LeaveRequest> list = new();

            using SqlConnection con = new(_conn);
            using SqlCommand cmd = new("ViewEmployeeLeaves", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

            con.Open();
            using var r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new LeaveRequest
                {
                    LeaveId = (int)r["leave_id"],
                    LeaveType = r["leave_type"].ToString(),
                    StartDate = (DateTime)r["start_date"],
                    EndDate = (DateTime)r["end_date"],
                    Status = r["status"].ToString(),
                    Reason = r["reason"].ToString()
                });
            }

            return list;
        }
        public List<LeaveRequest> ViewTeamLeaveRequests(int managerId)
        {
            List<LeaveRequest> list = new();

            using SqlConnection con = new(_conn);
            using SqlCommand cmd = new("ViewTeamLeaveRequests", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ManagerID", managerId);

            con.Open();
            using var r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new LeaveRequest
                {
                    LeaveId = (int)r["leave_id"],
                    LeaveType = r["leave_type"].ToString(),
                    StartDate = (DateTime)r["start_date"],
                    EndDate = (DateTime)r["end_date"],
                    Status = r["status"].ToString()
                });
            }

            return list;
        }
        public string ApproveRejectLeave(int leaveId, bool approve)
        {
            using SqlConnection con = new(_conn);
            using SqlCommand cmd = new("ApproveRejectLeave", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@LeaveID", leaveId);
            cmd.Parameters.AddWithValue("@Decision", approve ? "Approved" : "Rejected");

            con.Open();
            return cmd.ExecuteScalar()?.ToString();
        }*/

    } }