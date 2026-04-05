using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
 


namespace WebApplication_4.Models;

public partial class HRMSContext : DbContext
{
    public HRMSContext()
    {
    }

    public HRMSContext(DbContextOptions<HRMSContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AllowanceDeduction> AllowanceDeductions { get; set; }

    public virtual DbSet<AllowanceType> AllowanceTypes { get; set; }

    public virtual DbSet<ApprovalWorkflow> ApprovalWorkflows { get; set; }

    public virtual DbSet<ApprovalWorkflowStep> ApprovalWorkflowSteps { get; set; }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<AttendanceCorrectionRequest> AttendanceCorrectionRequests { get; set; }
    public virtual DbSet<MissionResponseDto> MissionResponseDtos { get; set; }

    public virtual DbSet<AttendanceLog> AttendanceLogs { get; set; }

    public virtual DbSet<AttendanceSource> AttendanceSources { get; set; }

    public virtual DbSet<BonusPolicy> BonusPolicies { get; set; }

    public virtual DbSet<ConsultantContract> ConsultantContracts { get; set; }

    public virtual DbSet<Contract> Contracts { get; set; }

    public virtual DbSet<Currency> Currencies { get; set; }

    public virtual DbSet<DeductionPolicy> DeductionPolicies { get; set; }

    public virtual DbSet<DeductionType> DeductionTypes { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Device> Devices { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeHierarchy> EmployeeHierarchies { get; set; }

    public virtual DbSet<EmployeeNotification> EmployeeNotifications { get; set; }

    public virtual DbSet<EmployeeRequest> EmployeeRequests { get; set; }

    public virtual DbSet<EmployeeRole> EmployeeRoles { get; set; }

    public virtual DbSet<EmployeeSkill> EmployeeSkills { get; set; }

    public virtual DbSet<Exception> Exceptions { get; set; }

    public virtual DbSet<FullTimeContract> FullTimeContracts { get; set; }

    public virtual DbSet<HolidayLeave> HolidayLeaves { get; set; }

    public virtual DbSet<Hradministrator> Hradministrators { get; set; }

    public virtual DbSet<Insurance> Insurances { get; set; }

    public virtual DbSet<InsuranceBracket> InsuranceBrackets { get; set; }

    public virtual DbSet<InternshipContract> InternshipContracts { get; set; }

    public virtual DbSet<LatenessPolicy> LatenessPolicies { get; set; }

    public virtual DbSet<Leave> Leaves { get; set; }

    public virtual DbSet<LeaveDocument> LeaveDocuments { get; set; }

    public virtual DbSet<LeaveEntitlement> LeaveEntitlements { get; set; }

    public virtual DbSet<LeavePolicy> LeavePolicies { get; set; }

    public virtual DbSet<LeaveRequest> LeaveRequests { get; set; }

    public virtual DbSet<LineManager> LineManagers { get; set; }

    public virtual DbSet<ManagerNote> ManagerNotes { get; set; }

    public virtual DbSet<Mission> Missions { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<OvertimePolicy> OvertimePolicies { get; set; }

    public virtual DbSet<PartTimeContract> PartTimeContracts { get; set; }
    public DbSet<MissionViewModel> MissionViewModel { get; set; }

    public virtual DbSet<PayGrade> PayGrades { get; set; }

    public virtual DbSet<Payroll> Payrolls { get; set; }

    public virtual DbSet<PayrollLog> PayrollLogs { get; set; }

    public virtual DbSet<PayrollPeriod> PayrollPeriods { get; set; }

    public virtual DbSet<PayrollPolicy> PayrollPolicies { get; set; }

    public virtual DbSet<PayrollSpecialist> PayrollSpecialists { get; set; }

    public virtual DbSet<Position> Positions { get; set; }

    public virtual DbSet<ProbationLeave> ProbationLeaves { get; set; }

    public virtual DbSet<Reimbursement> Reimbursements { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<SalaryType> SalaryTypes { get; set; }

    public virtual DbSet<ShiftAssignment> ShiftAssignments { get; set; }

    public virtual DbSet<ShiftCycle> ShiftCycles { get; set; }

    public virtual DbSet<ShiftCycleAssignment> ShiftCycleAssignments { get; set; }

    public virtual DbSet<ShiftSchedule> ShiftSchedules { get; set; }

    public virtual DbSet<SickLeave> SickLeaves { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<SystemAdministrator> SystemAdministrators { get; set; }

    public virtual DbSet<SystemConfiguration> SystemConfigurations { get; set; }

    public virtual DbSet<SystemSetting> SystemSettings { get; set; }

    public virtual DbSet<TaxForm> TaxForms { get; set; }

    public virtual DbSet<Termination> Terminations { get; set; }

    public virtual DbSet<VacationLeave> VacationLeaves { get; set; }


    public virtual DbSet<LoginDto> LoginDto { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=HRMS;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MissionViewModel>().HasNoKey();
        modelBuilder.Entity<LoginDto>().HasNoKey();
        modelBuilder.Entity<AllowanceDeduction>(entity =>
        {
            entity.HasKey(e => e.AdId).HasName("PK__Allowanc__CAA4A627C35D3192");

            entity.ToTable("AllowanceDeduction");

            entity.Property(e => e.AdId).HasColumnName("ad_id");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("amount");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasColumnName("currency");
            entity.Property(e => e.Duration).HasColumnName("duration");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.PayrollId).HasColumnName("payroll_id");
            entity.Property(e => e.Timezone)
                .HasMaxLength(50)
                .HasColumnName("timezone");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");

            entity.HasOne(d => d.CurrencyNavigation).WithMany(p => p.AllowanceDeductions)
                .HasForeignKey(d => d.Currency)
                .HasConstraintName("FK_AllowanceDeduction_Currency");

            entity.HasOne(d => d.Employee).WithMany(p => p.AllowanceDeductions)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_AllowanceDeduction_Employee");

            entity.HasOne(d => d.Payroll).WithMany(p => p.AllowanceDeductions)
                .HasForeignKey(d => d.PayrollId)
                .HasConstraintName("FK_AllowanceDeduction_Payroll");
        });


        modelBuilder.Entity<AllowanceType>(entity =>
        {
            entity.HasKey(e => e.AllowanceId).HasName("PK__Allowanc__83B187CF03261223");

            entity.ToTable("AllowanceType");

            entity.Property(e => e.AllowanceId).HasColumnName("allowance_id");
            entity.Property(e => e.AllowanceType1)
                .HasMaxLength(100)
                .HasColumnName("allowance_type");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("amount");
        });

        modelBuilder.Entity<ApprovalWorkflow>(entity =>
        {
            entity.HasKey(e => e.WorkflowId).HasName("PK__Approval__64A76B70F4992B56");

            entity.ToTable("ApprovalWorkflow");

            entity.Property(e => e.WorkflowId).HasColumnName("workflow_id");
            entity.Property(e => e.ApproverRole).HasColumnName("approver_role");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");
            entity.Property(e => e.ThresholdAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("threshold_amount");
            entity.Property(e => e.WorkflowType)
                .HasMaxLength(50)
                .HasColumnName("workflow_type");

            entity.HasOne(d => d.ApproverRoleNavigation).WithMany(p => p.ApprovalWorkflows)
                .HasForeignKey(d => d.ApproverRole)
                .HasConstraintName("FK_ApprovalWorkflow_ApproverRole");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ApprovalWorkflows)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_ApprovalWorkflow_CreatedBy");
        });

        modelBuilder.Entity<ApprovalWorkflowStep>(entity =>
        {
            entity.HasKey(e => new { e.WorkflowId, e.StepNumber }).HasName("PK__Approval__D7E8C765A4F4B0BA");

            entity.ToTable("ApprovalWorkflowStep");

            entity.Property(e => e.WorkflowId).HasColumnName("workflow_id");
            entity.Property(e => e.StepNumber).HasColumnName("step_number");
            entity.Property(e => e.ActionRequired)
                .HasMaxLength(50)
                .HasColumnName("action_required");
            entity.Property(e => e.RoleId).HasColumnName("role_id");

            entity.HasOne(d => d.Role).WithMany(p => p.ApprovalWorkflowSteps)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK_ApprovalWorkflowStep_Role");

            entity.HasOne(d => d.Workflow).WithMany(p => p.ApprovalWorkflowSteps)
                .HasForeignKey(d => d.WorkflowId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApprovalWorkflowStep_Workflow");
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.AttendanceId).HasName("PK__Attendan__20D6A96866293B28");

            entity.ToTable("Attendance");

            entity.Property(e => e.AttendanceId).HasColumnName("attendance_id");
            entity.Property(e => e.Duration).HasColumnName("duration");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.EntryTime)
                .HasColumnType("datetime")
                .HasColumnName("entry_time");
            entity.Property(e => e.ExceptionId).HasColumnName("exception_id");
            entity.Property(e => e.ExitTime)
                .HasColumnType("datetime")
                .HasColumnName("exit_time");
            entity.Property(e => e.LoginMethod)
                .HasMaxLength(50)
                .HasColumnName("login_method");
            entity.Property(e => e.LogoutMethod)
                .HasMaxLength(50)
                .HasColumnName("logout_method");
            entity.Property(e => e.ShiftId).HasColumnName("shift_id");

            entity.HasOne(d => d.Employee).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_Attendance_Employee");

            entity.HasOne(d => d.Exception).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.ExceptionId)
                .HasConstraintName("FK_Attendance_Exception");

            entity.HasOne(d => d.Shift).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.ShiftId)
                .HasConstraintName("FK_Attendance_Shift");
        });

        modelBuilder.Entity<AttendanceCorrectionRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__Attendan__18D3B90FB6CFFE46");

            entity.ToTable("AttendanceCorrectionRequest");

            entity.Property(e => e.RequestId).HasColumnName("request_id");
            entity.Property(e => e.CorrectionType)
                .HasMaxLength(50)
                .HasColumnName("correction_type");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.Reason).HasColumnName("reason");
            entity.Property(e => e.RecordedBy).HasColumnName("recorded_by");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");

            entity.HasOne(d => d.Employee).WithMany(p => p.AttendanceCorrectionRequestEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_AttCorrReq_Employee");

            entity.HasOne(d => d.RecordedByNavigation).WithMany(p => p.AttendanceCorrectionRequestRecordedByNavigations)
                .HasForeignKey(d => d.RecordedBy)
                .HasConstraintName("FK_AttCorrReq_RecordedBy");
        });

        modelBuilder.Entity<AttendanceLog>(entity =>
        {
            entity.HasKey(e => e.AttendanceLogId).HasName("PK__Attendan__DB38FB09F6995BE9");

            entity.ToTable("AttendanceLog");

            entity.Property(e => e.AttendanceLogId).HasColumnName("attendance_log_id");
            entity.Property(e => e.Actor).HasColumnName("actor");
            entity.Property(e => e.AttendanceId).HasColumnName("attendance_id");
            entity.Property(e => e.Reason).HasColumnName("reason");
            entity.Property(e => e.Timestamp)
                .HasColumnType("datetime")
                .HasColumnName("timestamp");

            entity.HasOne(d => d.Attendance).WithMany(p => p.AttendanceLogs)
                .HasForeignKey(d => d.AttendanceId)
                .HasConstraintName("FK_AttendanceLog_Attendance");
        });

        modelBuilder.Entity<AttendanceSource>(entity =>
        {
            entity.HasKey(e => new { e.AttendanceId, e.DeviceId }).HasName("PK__Attendan__83662CB07D192EA2");

            entity.ToTable("AttendanceSource");

            entity.Property(e => e.AttendanceId).HasColumnName("attendance_id");
            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.Latitude)
                .HasColumnType("decimal(10, 6)")
                .HasColumnName("latitude");
            entity.Property(e => e.Longitude)
                .HasColumnType("decimal(10, 6)")
                .HasColumnName("longitude");
            entity.Property(e => e.RecordedAt)
                .HasColumnType("datetime")
                .HasColumnName("recorded_at");
            entity.Property(e => e.SourceType)
                .HasMaxLength(50)
                .HasColumnName("source_type");

            entity.HasOne(d => d.Attendance).WithMany(p => p.AttendanceSources)
                .HasForeignKey(d => d.AttendanceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AttendanceSource_Attendance");

            entity.HasOne(d => d.Device).WithMany(p => p.AttendanceSources)
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AttendanceSource_Device");
        });

        modelBuilder.Entity<BonusPolicy>(entity =>
        {
            entity.HasKey(e => e.PolicyId).HasName("PK__BonusPol__47DA3F03F0EF6ADE");

            entity.ToTable("BonusPolicy");

            entity.Property(e => e.PolicyId)
                .ValueGeneratedNever()
                .HasColumnName("policy_id");
            entity.Property(e => e.BonusType)
                .HasMaxLength(50)
                .HasColumnName("bonus_type");
            entity.Property(e => e.EligibilityCriteria).HasColumnName("eligibility_criteria");

            entity.HasOne(d => d.Policy).WithOne(p => p.BonusPolicy)
                .HasForeignKey<BonusPolicy>(d => d.PolicyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BonusPolicy_PayrollPolicy");
        });

        modelBuilder.Entity<ConsultantContract>(entity =>
        {
            entity.HasKey(e => e.ContractId).HasName("PK__Consulta__F8D66423305DF363");

            entity.ToTable("ConsultantContract");

            entity.Property(e => e.ContractId)
                .ValueGeneratedNever()
                .HasColumnName("contract_id");
            entity.Property(e => e.Fees)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fees");
            entity.Property(e => e.PaymentSchedule)
                .HasMaxLength(100)
                .HasColumnName("payment_schedule");
            entity.Property(e => e.ProjectScope).HasColumnName("project_scope");

            entity.HasOne(d => d.Contract).WithOne(p => p.ConsultantContract)
                .HasForeignKey<ConsultantContract>(d => d.ContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ConsultantContract_Contract");
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.HasKey(e => e.ContractId).HasName("PK__Contract__F8D664233E3E05A8");

            entity.ToTable("Contract");

            entity.Property(e => e.ContractId).HasColumnName("contract_id");
            entity.Property(e => e.CurrentState)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("current_state");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("type");
        });

        modelBuilder.Entity<Currency>(entity =>
        {
            entity.HasKey(e => e.CurrencyCode).HasName("PK__Currency__408426BE9F29796D");

            entity.ToTable("Currency");

            entity.Property(e => e.CurrencyCode).HasMaxLength(10);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CurrencyName).HasMaxLength(50);
            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.LastUpdated).HasColumnType("datetime");
        });

        modelBuilder.Entity<DeductionPolicy>(entity =>
        {
            entity.HasKey(e => e.PolicyId).HasName("PK__Deductio__47DA3F039D6065A5");

            entity.ToTable("DeductionPolicy");

            entity.Property(e => e.PolicyId)
                .ValueGeneratedNever()
                .HasColumnName("policy_id");
            entity.Property(e => e.CalculationMode)
                .HasMaxLength(50)
                .HasColumnName("calculation_mode");
            entity.Property(e => e.DeductionReason)
                .HasMaxLength(100)
                .HasColumnName("deduction_reason");

            entity.HasOne(d => d.Policy).WithOne(p => p.DeductionPolicy)
                .HasForeignKey<DeductionPolicy>(d => d.PolicyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeductionPolicy_PayrollPolicy");
        });

        modelBuilder.Entity<DeductionType>(entity =>
        {
            entity.HasKey(e => e.DeductionId).HasName("PK__Deductio__91FA543139BB324B");

            entity.ToTable("DeductionType");

            entity.Property(e => e.DeductionId).HasColumnName("deduction_id");
            entity.Property(e => e.DeductionType1)
                .HasMaxLength(100)
                .HasColumnName("deduction_type");
            entity.Property(e => e.Percentage)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("percentage");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__Departme__C22324222731F8D9");

            entity.ToTable("Department");

            entity.HasIndex(e => e.DepartmentName, "UQ__Departme__226ED157FD36E794").IsUnique();

            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.DepartmentHeadId).HasColumnName("department_head_id");
            entity.Property(e => e.DepartmentName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("department_name");
            entity.Property(e => e.Purpose)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("purpose");
        });

        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(e => e.DeviceId).HasName("PK__Device__3B085D8B161380F1");

            entity.ToTable("Device");

            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.DeviceType)
                .HasMaxLength(50)
                .HasColumnName("device_type");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.Latitude)
                .HasColumnType("decimal(10, 6)")
                .HasColumnName("latitude");
            entity.Property(e => e.Longitude)
                .HasColumnType("decimal(10, 6)")
                .HasColumnName("longitude");
            entity.Property(e => e.TerminalId)
                .HasMaxLength(50)
                .HasColumnName("terminal_id");

            entity.HasOne(d => d.Employee).WithMany(p => p.Devices)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_Device_Employee");
        });
        modelBuilder.Entity<Employee>()
                .ToTable("Employee");
        modelBuilder.Entity<Mission>()
             .ToTable("Mission");

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__C52E0BA8425B62E9");

            entity.ToTable("Employee");

            entity.HasIndex(e => e.NationalId, "UQ__Employee__9560E95DAECFF511").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Employee__AB6E61644EDBFF94").IsUnique();

            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.AccountStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Active")
                .HasColumnName("account_status");
            entity.Property(e => e.Address)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("address");
            entity.Property(e => e.Biography).HasColumnName("biography");
            entity.Property(e => e.ContractId).HasColumnName("contract_id");
            entity.Property(e => e.CountryOfBirth)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("country_of_birth");
            entity.Property(e => e.DateOfBirth).HasColumnName("date_of_birth");
            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.EmergencyContactName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("emergency_contact_name");
            entity.Property(e => e.EmergencyContactPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("emergency_contact_phone");
            entity.Property(e => e.EmploymentProgress)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("employment_progress");
            entity.Property(e => e.EmploymentStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Employed")
                .HasColumnName("employment_status");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("first_name");
            entity.Property(e => e.FullName)
                .HasMaxLength(101)
                .IsUnicode(false)
                .HasComputedColumnSql("(([first_name]+' ')+[last_name])", true)
                .HasColumnName("full_name");
            entity.Property(e => e.HireDate).HasColumnName("hire_date");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("last_name");
            entity.Property(e => e.ManagerId).HasColumnName("manager_id");
            entity.Property(e => e.NationalId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("national_id");
            entity.Property(e => e.PayGradeId).HasColumnName("pay_grade_id");
            entity.Property(e => e.Phone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("phone");
            entity.Property(e => e.PositionId).HasColumnName("position_id");
            entity.Property(e => e.ProfileCompletion)
                .HasDefaultValue(0)
                .HasColumnName("profile_completion");
            entity.Property(e => e.ProfileImage)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("profile_image");
            entity.Property(e => e.Relationship)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("relationship");
            entity.Property(e => e.SalaryTypeId).HasColumnName("salary_type_id");
            entity.Property(e => e.TaxFormId).HasColumnName("tax_form_id");

            entity.HasOne(d => d.Contract).WithMany(p => p.Employees)
                .HasForeignKey(d => d.ContractId)
                .HasConstraintName("FK_Employee_Contract");

            entity.HasOne(d => d.Department).WithMany(p => p.Employees)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK_Employee_Department");

            entity.HasOne(d => d.Manager).WithMany(p => p.InverseManager)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK_Employee_Manager");

            entity.HasOne(d => d.PayGrade).WithMany(p => p.Employees)
                .HasForeignKey(d => d.PayGradeId)
                .HasConstraintName("FK_Employee_PayGrade");

            entity.HasOne(d => d.Position).WithMany(p => p.Employees)
                .HasForeignKey(d => d.PositionId)
                .HasConstraintName("FK_Employee_Position");

            entity.HasOne(d => d.SalaryType).WithMany(p => p.Employees)
                .HasForeignKey(d => d.SalaryTypeId)
                .HasConstraintName("FK_Employee_SalaryType");

            entity.HasOne(d => d.TaxForm).WithMany(p => p.Employees)
                .HasForeignKey(d => d.TaxFormId)
                .HasConstraintName("FK_Employee_TaxForm");

            entity.HasMany(d => d.Exceptions).WithMany(p => p.Employees)
                .UsingEntity<Dictionary<string, object>>(
                    "EmployeeException",
                    r => r.HasOne<Exception>().WithMany()
                        .HasForeignKey("ExceptionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_EmployeeException_Exception"),
                    l => l.HasOne<Employee>().WithMany()
                        .HasForeignKey("EmployeeId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_EmployeeException_Employee"),
                    j =>
                    {
                        j.HasKey("EmployeeId", "ExceptionId").HasName("PK__Employee__F96CD5640893671C");
                        j.ToTable("Employee_Exception");
                        j.IndexerProperty<int>("EmployeeId").HasColumnName("employee_id");
                        j.IndexerProperty<int>("ExceptionId").HasColumnName("exception_id");
                    });

            entity.HasMany(d => d.Verifications).WithMany(p => p.Employees)
                .UsingEntity<Dictionary<string, object>>(
                    "EmployeeVerification",
                    r => r.HasOne<Verification>().WithMany()
                        .HasForeignKey("VerificationId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_EmployeeVerification_Verification"),
                    l => l.HasOne<Employee>().WithMany()
                        .HasForeignKey("EmployeeId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_EmployeeVerification_Employee"),
                    j =>
                    {
                        j.HasKey("EmployeeId", "VerificationId").HasName("PK__Employee__47611C3EFA1851A8");
                        j.ToTable("Employee_Verification");
                        j.IndexerProperty<int>("EmployeeId").HasColumnName("employee_id");
                        j.IndexerProperty<int>("VerificationId").HasColumnName("verification_id");
                    });
        });

        modelBuilder.Entity<EmployeeHierarchy>(entity =>
        {
            entity.HasKey(e => new { e.EmployeeId, e.ManagerId }).HasName("PK__Employee__10880C97D06878C9");

            entity.ToTable("EmployeeHierarchy");

            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.ManagerId).HasColumnName("manager_id");
            entity.Property(e => e.HierarchyLevel).HasColumnName("hierarchy_level");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeHierarchyEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeHierarchy_Employee");

            entity.HasOne(d => d.Manager).WithMany(p => p.EmployeeHierarchyManagers)
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeHierarchy_Manager");
        });

        modelBuilder.Entity<EmployeeNotification>(entity =>
        {
            entity.HasKey(e => new { e.EmployeeId, e.NotificationId }).HasName("PK__Employee__2B2B93EA9BE890D2");

            entity.ToTable("Employee_Notification");

            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.NotificationId).HasColumnName("notification_id");
            entity.Property(e => e.DeliveredAt)
                .HasColumnType("datetime")
                .HasColumnName("delivered_at");
            entity.Property(e => e.DeliveryStatus)
                .HasMaxLength(50)
                .HasColumnName("delivery_status");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeNotifications)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeNotification_Employee");

            entity.HasOne(d => d.Notification).WithMany(p => p.EmployeeNotifications)
                .HasForeignKey(d => d.NotificationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeNotification_Notification");
        });

        modelBuilder.Entity<EmployeeRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__Employee__18D3B90F656F0875");

            entity.ToTable("Employee_Requests");

            entity.Property(e => e.RequestId).HasColumnName("request_id");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.RequestDate)
                .HasColumnType("datetime")
                .HasColumnName("request_date");
            entity.Property(e => e.RequestType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("request_type");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("status");
        });

        modelBuilder.Entity<EmployeeRole>(entity =>
        {
            entity.HasKey(e => new { e.EmployeeId, e.RoleId }).HasName("PK__Employee__124E9DF449B94A53");

            entity.ToTable("Employee_Role");

            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.AssignedDate).HasColumnName("assigned_date");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeRoles)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeRole_Employee");

            entity.HasOne(d => d.Role).WithMany(p => p.EmployeeRoles)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeRole_Role");
        });

        modelBuilder.Entity<EmployeeSkill>(entity =>
        {
            entity.HasKey(e => new { e.EmployeeId, e.SkillId }).HasName("PK__Employee__4A95A39F235E7D60");

            entity.ToTable("Employee_Skill");

            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.SkillId).HasColumnName("skill_id");
            entity.Property(e => e.ProficiencyLevel)
                .HasMaxLength(50)
                .HasColumnName("proficiency_level");

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeSkills)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeSkill_Employee");

            entity.HasOne(d => d.Skill).WithMany(p => p.EmployeeSkills)
                .HasForeignKey(d => d.SkillId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeSkill_Skill");
        });

        modelBuilder.Entity<Exception>(entity =>
        {
            entity.HasKey(e => e.ExceptionId).HasName("PK__Exceptio__C42DECC298F4E56D");

            entity.ToTable("Exception");

            entity.Property(e => e.ExceptionId).HasColumnName("exception_id");
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .HasColumnName("category");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");
        });

        modelBuilder.Entity<FullTimeContract>(entity =>
        {
            entity.HasKey(e => e.ContractId).HasName("PK__FullTime__F8D6642307F7D46A");

            entity.ToTable("FullTimeContract");

            entity.Property(e => e.ContractId)
                .ValueGeneratedNever()
                .HasColumnName("contract_id");
            entity.Property(e => e.InsuranceEligibility)
                .HasMaxLength(50)
                .HasColumnName("insurance_eligibility");
            entity.Property(e => e.LeaveEntitlement).HasColumnName("leave_entitlement");
            entity.Property(e => e.WeeklyWorkingHours).HasColumnName("weekly_working_hours");

            entity.HasOne(d => d.Contract).WithOne(p => p.FullTimeContract)
                .HasForeignKey<FullTimeContract>(d => d.ContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FullTimeContract_Contract");
        });

        modelBuilder.Entity<HolidayLeave>(entity =>
        {
            entity.HasKey(e => e.LeaveId).HasName("PK__HolidayL__743350BCB277827A");

            entity.ToTable("HolidayLeave");

            entity.Property(e => e.LeaveId)
                .ValueGeneratedNever()
                .HasColumnName("leave_id");
            entity.Property(e => e.HolidayName)
                .HasMaxLength(100)
                .HasColumnName("holiday_name");
            entity.Property(e => e.OfficialRecognition).HasColumnName("official_recognition");
            entity.Property(e => e.RegionalScope)
                .HasMaxLength(100)
                .HasColumnName("regional_scope");

            entity.HasOne(d => d.Leave).WithOne(p => p.HolidayLeave)
                .HasForeignKey<HolidayLeave>(d => d.LeaveId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HolidayLeave_Leave");
        });

        modelBuilder.Entity<Hradministrator>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__HRAdmini__C52E0BA8B46F52CD");

            entity.ToTable("HRAdministrator");

            entity.Property(e => e.EmployeeId)
                .ValueGeneratedNever()
                .HasColumnName("employee_id");
            entity.Property(e => e.ApprovalLevel).HasColumnName("approval_level");
            entity.Property(e => e.DocumentValidationRights)
                .HasMaxLength(100)
                .HasColumnName("document_validation_rights");
            entity.Property(e => e.RecordAccessScope)
                .HasMaxLength(100)
                .HasColumnName("record_access_scope");

            entity.HasOne(d => d.Employee).WithOne(p => p.Hradministrator)
                .HasForeignKey<Hradministrator>(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HRAdministrator_Employee");
        });

        modelBuilder.Entity<Insurance>(entity =>
        {
            entity.HasKey(e => e.InsuranceId).HasName("PK__Insuranc__58B60F454AC0B4B5");

            entity.ToTable("Insurance");

            entity.Property(e => e.InsuranceId).HasColumnName("insurance_id");
            entity.Property(e => e.ContributionRate)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("contribution_rate");
            entity.Property(e => e.Coverage).HasColumnName("coverage");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");
        });

        modelBuilder.Entity<InsuranceBracket>(entity =>
        {
            entity.HasKey(e => e.BracketId).HasName("PK__Insuranc__33370C1E7819BDD5");

            entity.ToTable("InsuranceBracket");

            entity.Property(e => e.BracketId).HasColumnName("bracket_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.EmployeeContributionPct)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("employee_contribution_pct");
            entity.Property(e => e.EmployerContributionPct)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("employer_contribution_pct");
            entity.Property(e => e.MaxSalary)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("max_salary");
            entity.Property(e => e.MinSalary)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("min_salary");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
        });

        modelBuilder.Entity<InternshipContract>(entity =>
        {
            entity.HasKey(e => e.ContractId).HasName("PK__Internsh__F8D66423E1BF05FA");

            entity.ToTable("InternshipContract");

            entity.Property(e => e.ContractId)
                .ValueGeneratedNever()
                .HasColumnName("contract_id");
            entity.Property(e => e.Evaluation).HasColumnName("evaluation");
            entity.Property(e => e.Mentoring)
                .HasMaxLength(100)
                .HasColumnName("mentoring");
            entity.Property(e => e.StipendRelated)
                .HasMaxLength(50)
                .HasColumnName("stipend_related");

            entity.HasOne(d => d.Contract).WithOne(p => p.InternshipContract)
                .HasForeignKey<InternshipContract>(d => d.ContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InternshipContract_Contract");
        });

        modelBuilder.Entity<LatenessPolicy>(entity =>
        {
            entity.HasKey(e => e.PolicyId).HasName("PK__Lateness__47DA3F03AF29DF05");

            entity.ToTable("LatenessPolicy");

            entity.Property(e => e.PolicyId)
                .ValueGeneratedNever()
                .HasColumnName("policy_id");
            entity.Property(e => e.DeductionRate)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("deduction_rate");
            entity.Property(e => e.GracePeriodMins).HasColumnName("grace_period_mins");

            entity.HasOne(d => d.Policy).WithOne(p => p.LatenessPolicy)
                .HasForeignKey<LatenessPolicy>(d => d.PolicyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LatenessPolicy_PayrollPolicy");
        });

        modelBuilder.Entity<Leave>(entity =>
        {
            entity.HasKey(e => e.LeaveId).HasName("PK__Leave__743350BCFAFB94F6");

            entity.ToTable("Leave");

            entity.Property(e => e.LeaveId).HasColumnName("leave_id");
            entity.Property(e => e.LeaveDescription).HasColumnName("leave_description");
            entity.Property(e => e.LeaveType)
                .HasMaxLength(50)
                .HasColumnName("leave_type");
        });

        modelBuilder.Entity<LeaveDocument>(entity =>
        {
            entity.HasKey(e => e.DocumentId).HasName("PK__LeaveDoc__9666E8ACBA106A23");

            entity.ToTable("LeaveDocument");

            entity.Property(e => e.DocumentId).HasColumnName("document_id");
            entity.Property(e => e.FilePath).HasColumnName("file_path");
            entity.Property(e => e.LeaveRequestId).HasColumnName("leave_request_id");
            entity.Property(e => e.UploadedAt)
                .HasColumnType("datetime")
                .HasColumnName("uploaded_at");

            entity.HasOne(d => d.LeaveRequest).WithMany(p => p.LeaveDocuments)
                .HasForeignKey(d => d.LeaveRequestId)
                .HasConstraintName("FK_LeaveDocument_Request");
        });

        modelBuilder.Entity<LeaveEntitlement>(entity =>
        {
            entity.HasKey(e => new { e.EmployeeId, e.LeaveTypeId }).HasName("PK__LeaveEnt__92097AE54D54E17E");

            entity.ToTable("LeaveEntitlement");

            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.LeaveTypeId).HasColumnName("leave_type_id");
            entity.Property(e => e.Entitlement).HasColumnName("entitlement");

            entity.HasOne(d => d.Employee).WithMany(p => p.LeaveEntitlements)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LeaveEntitlement_Employee");

            entity.HasOne(d => d.LeaveType).WithMany(p => p.LeaveEntitlements)
                .HasForeignKey(d => d.LeaveTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LeaveEntitlement_Leave");
        });

        modelBuilder.Entity<LeavePolicy>(entity =>
        {
            entity.HasKey(e => e.PolicyId).HasName("PK__LeavePol__47DA3F0357528725");

            entity.ToTable("LeavePolicy");

            entity.Property(e => e.PolicyId).HasColumnName("policy_id");
            entity.Property(e => e.EligibilityRules).HasColumnName("eligibility_rules");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.NoticePeriod).HasColumnName("notice_period");
            entity.Property(e => e.Purpose).HasColumnName("purpose");
            entity.Property(e => e.ResetOnNewYear).HasColumnName("reset_on_new_year");
            entity.Property(e => e.SpecialLeaveType)
                .HasMaxLength(50)
                .HasColumnName("special_leave_type");
        });

        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__LeaveReq__18D3B90F7048A12F");

            entity.ToTable("LeaveRequest");

            entity.Property(e => e.RequestId).HasColumnName("request_id");
            entity.Property(e => e.ApprovalTiming)
                .HasMaxLength(50)
                .HasColumnName("approval_timing");
            entity.Property(e => e.Duration).HasColumnName("duration");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.Justification).HasColumnName("justification");
            entity.Property(e => e.LeaveId).HasColumnName("leave_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");

            entity.HasOne(d => d.Employee).WithMany(p => p.LeaveRequests)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_LeaveRequest_Employee");

            entity.HasOne(d => d.Leave).WithMany(p => p.LeaveRequests)
                .HasForeignKey(d => d.LeaveId)
                .HasConstraintName("FK_LeaveRequest_Leave");
        });

        modelBuilder.Entity<LineManager>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__LineMana__C52E0BA85A446E82");

            entity.ToTable("LineManager");

            entity.Property(e => e.EmployeeId)
                .ValueGeneratedNever()
                .HasColumnName("employee_id");
            entity.Property(e => e.ApprovalLimit)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("approval_limit");
            entity.Property(e => e.SupervisedDepartments).HasColumnName("supervised_departments");
            entity.Property(e => e.TeamSize).HasColumnName("team_size");

            entity.HasOne(d => d.Employee).WithOne(p => p.LineManager)
                .HasForeignKey<LineManager>(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LineManager_Employee");
        });

        modelBuilder.Entity<ManagerNote>(entity =>
        {
            entity.HasKey(e => e.NoteId).HasName("PK__ManagerN__CEDD0FA4847B5DC1");

            entity.Property(e => e.NoteId).HasColumnName("note_id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.ManagerId).HasColumnName("manager_id");
            entity.Property(e => e.NoteContent).HasColumnName("note_content");

            entity.HasOne(d => d.Employee).WithMany(p => p.ManagerNoteEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_ManagerNotes_Employee");

            entity.HasOne(d => d.Manager).WithMany(p => p.ManagerNoteManagers)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK_ManagerNotes_Manager");
        });

        modelBuilder.Entity<Mission>(entity =>
        {
            entity.HasKey(e => e.MissionId).HasName("PK__Mission__B5419AB2B58A10FF");

            entity.ToTable("Mission");

            entity.Property(e => e.MissionId).HasColumnName("mission_id");
            entity.Property(e => e.Destination)
                .HasMaxLength(100)
                .HasColumnName("destination");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.ManagerId).HasColumnName("manager_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");

            entity.HasOne(d => d.Employee).WithMany(p => p.MissionEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_Mission_Employee");

            entity.HasOne(d => d.Manager).WithMany(p => p.MissionManagers)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK_Mission_Manager");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PK__Notifica__E059842F09375DB6");

            entity.ToTable("Notification");

            entity.Property(e => e.NotificationId).HasColumnName("notification_id");
            entity.Property(e => e.MessageContent).HasColumnName("message_content");
            entity.Property(e => e.NotificationType)
                .HasMaxLength(50)
                .HasColumnName("notification_type");
            entity.Property(e => e.ReadStatus).HasColumnName("read_status");
            entity.Property(e => e.Timestamp)
                .HasColumnType("datetime")
                .HasColumnName("timestamp");
            entity.Property(e => e.Urgency)
                .HasMaxLength(50)
                .HasColumnName("urgency");
        });

        modelBuilder.Entity<OvertimePolicy>(entity =>
        {
            entity.HasKey(e => e.PolicyId).HasName("PK__Overtime__47DA3F03A044C1E3");

            entity.ToTable("OvertimePolicy");

            entity.Property(e => e.PolicyId)
                .ValueGeneratedNever()
                .HasColumnName("policy_id");
            entity.Property(e => e.MaxHoursPerMonth).HasColumnName("max_hours_per_month");
            entity.Property(e => e.WeekdayRateMultiplier)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("weekday_rate_multiplier");
            entity.Property(e => e.WeekendRateMultiplier)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("weekend_rate_multiplier");

            entity.HasOne(d => d.Policy).WithOne(p => p.OvertimePolicy)
                .HasForeignKey<OvertimePolicy>(d => d.PolicyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OvertimePolicy_PayrollPolicy");
        });

        modelBuilder.Entity<PartTimeContract>(entity =>
        {
            entity.HasKey(e => e.ContractId).HasName("PK__PartTime__F8D6642343AF0717");

            entity.ToTable("PartTimeContract");

            entity.Property(e => e.ContractId)
                .ValueGeneratedNever()
                .HasColumnName("contract_id");
            entity.Property(e => e.HourlyRate)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("hourly_rate");
            entity.Property(e => e.WorkingHours).HasColumnName("working_hours");

            entity.HasOne(d => d.Contract).WithOne(p => p.PartTimeContract)
                .HasForeignKey<PartTimeContract>(d => d.ContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PartTimeContract_Contract");
        });

        modelBuilder.Entity<PayGrade>(entity =>
        {
            entity.HasKey(e => e.PayGradeId).HasName("PK__PayGrade__C8AD0DEDA3958A65");

            entity.ToTable("PayGrade");

            entity.Property(e => e.PayGradeId).HasColumnName("pay_grade_id");
            entity.Property(e => e.GradeName)
                .HasMaxLength(50)
                .HasColumnName("grade_name");
            entity.Property(e => e.MaxSalary)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("max_salary");
            entity.Property(e => e.MinSalary)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("min_salary");
        });

        modelBuilder.Entity<Payroll>(entity =>
        {
            entity.HasKey(e => e.PayrollId).HasName("PK__Payroll__D99FC944CA5065B9");

            entity.ToTable("Payroll");

            entity.Property(e => e.PayrollId).HasColumnName("payroll_id");
            entity.Property(e => e.ActualPay)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("actual_pay");
            entity.Property(e => e.Adjustments)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("adjustments");
            entity.Property(e => e.BaseAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("base_amount");
            entity.Property(e => e.Contributions)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("contributions");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.NetSalary)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("net_salary");
            entity.Property(e => e.PaymentDate).HasColumnName("payment_date");
            entity.Property(e => e.PeriodEnd).HasColumnName("period_end");
            entity.Property(e => e.PeriodStart).HasColumnName("period_start");
            entity.Property(e => e.Taxes)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("taxes");

            entity.HasOne(d => d.Employee).WithMany(p => p.Payrolls)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_Payroll_Employee");

            entity.HasMany(d => d.Policies).WithMany(p => p.Payrolls)
                .UsingEntity<Dictionary<string, object>>(
                    "PayrollPolicyId",
                    r => r.HasOne<PayrollPolicy>().WithMany()
                        .HasForeignKey("PolicyId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_PayrollPolicyID_Policy"),
                    l => l.HasOne<Payroll>().WithMany()
                        .HasForeignKey("PayrollId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_PayrollPolicyID_Payroll"),
                    j =>
                    {
                        j.HasKey("PayrollId", "PolicyId").HasName("PK__PayrollP__FDE26AB44F0BE5C9");
                        j.ToTable("PayrollPolicy_ID");
                        j.IndexerProperty<int>("PayrollId").HasColumnName("payroll_id");
                        j.IndexerProperty<int>("PolicyId").HasColumnName("policy_id");
                    });
        });

        modelBuilder.Entity<PayrollLog>(entity =>
        {
            entity.HasKey(e => e.PayrollLogId).HasName("PK__Payroll___7B69DA7A81D6C49D");

            entity.ToTable("Payroll_Log");

            entity.Property(e => e.PayrollLogId).HasColumnName("payroll_log_id");
            entity.Property(e => e.Actor).HasColumnName("actor");
            entity.Property(e => e.ChangeDate)
                .HasColumnType("datetime")
                .HasColumnName("change_date");
            entity.Property(e => e.ModificationType)
                .HasMaxLength(50)
                .HasColumnName("modification_type");
            entity.Property(e => e.PayrollId).HasColumnName("payroll_id");

            entity.HasOne(d => d.Payroll).WithMany(p => p.PayrollLogs)
                .HasForeignKey(d => d.PayrollId)
                .HasConstraintName("FK_PayrollLog_Payroll");
        });

        modelBuilder.Entity<PayrollPeriod>(entity =>
        {
            entity.HasKey(e => e.PayrollPeriodId).HasName("PK__PayrollP__CD8483A21C3D1D46");

            entity.ToTable("PayrollPeriod");

            entity.Property(e => e.PayrollPeriodId).HasColumnName("payroll_period_id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.PayrollId).HasColumnName("payroll_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");

            entity.HasOne(d => d.Payroll).WithMany(p => p.PayrollPeriods)
                .HasForeignKey(d => d.PayrollId)
                .HasConstraintName("FK_PayrollPeriod_Payroll");
        });

        modelBuilder.Entity<PayrollPolicy>(entity =>
        {
            entity.HasKey(e => e.PolicyId).HasName("PK__PayrollP__47DA3F031003483F");

            entity.ToTable("PayrollPolicy");

            entity.Property(e => e.PolicyId).HasColumnName("policy_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.EffectiveDate).HasColumnName("effective_date");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");
        });

        modelBuilder.Entity<PayrollSpecialist>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__PayrollS__C52E0BA85125C897");

            entity.ToTable("PayrollSpecialist");

            entity.Property(e => e.EmployeeId)
                .ValueGeneratedNever()
                .HasColumnName("employee_id");
            entity.Property(e => e.AssignedRegion)
                .HasMaxLength(100)
                .HasColumnName("assigned_region");
            entity.Property(e => e.LastProcessedPeriod).HasColumnName("last_processed_period");
            entity.Property(e => e.ProcessingFrequency)
                .HasMaxLength(50)
                .HasColumnName("processing_frequency");

            entity.HasOne(d => d.Employee).WithOne(p => p.PayrollSpecialist)
                .HasForeignKey<PayrollSpecialist>(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayrollSpecialist_Employee");
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasKey(e => e.PositionId).HasName("PK__Position__99A0E7A4B81FBADF");

            entity.ToTable("Position");

            entity.Property(e => e.PositionId).HasColumnName("position_id");
            entity.Property(e => e.PositionTitle)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("position_title");
            entity.Property(e => e.Responsibilities).HasColumnName("responsibilities");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Active")
                .HasColumnName("status");
        });

        modelBuilder.Entity<ProbationLeave>(entity =>
        {
            entity.HasKey(e => e.LeaveId).HasName("PK__Probatio__743350BC19F899A2");

            entity.ToTable("ProbationLeave");

            entity.Property(e => e.LeaveId)
                .ValueGeneratedNever()
                .HasColumnName("leave_id");
            entity.Property(e => e.EligibilityStartDate).HasColumnName("eligibility_start_date");
            entity.Property(e => e.ProbationPeriod).HasColumnName("probation_period");

            entity.HasOne(d => d.Leave).WithOne(p => p.ProbationLeave)
                .HasForeignKey<ProbationLeave>(d => d.LeaveId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProbationLeave_Leave");
        });

        modelBuilder.Entity<Reimbursement>(entity =>
        {
            entity.HasKey(e => e.ReimbursementId).HasName("PK__Reimburs__F6C26984E6B3CDCF");

            entity.ToTable("Reimbursement");

            entity.Property(e => e.ReimbursementId).HasColumnName("reimbursement_id");
            entity.Property(e => e.ApprovalDate).HasColumnName("approval_date");
            entity.Property(e => e.ClaimType)
                .HasMaxLength(50)
                .HasColumnName("claim_type");
            entity.Property(e => e.CurrentStatus)
                .HasMaxLength(50)
                .HasColumnName("current_status");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");

            entity.HasOne(d => d.Employee).WithMany(p => p.Reimbursements)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_Reimbursement_Employee");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Role__760965CC45E05D4B");

            entity.ToTable("Role");

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Purpose).HasColumnName("purpose");
            entity.Property(e => e.RoleName)
                .HasMaxLength(100)
                .HasColumnName("role_name");
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => new { e.RoleId, e.PermissionName }).HasName("PK__RolePerm__5E156A96A26AD76C");

            entity.ToTable("RolePermission");

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.PermissionName)
                .HasMaxLength(100)
                .HasColumnName("permission_name");
            entity.Property(e => e.AllowedAction)
                .HasMaxLength(50)
                .HasColumnName("allowed_action");

            entity.HasOne(d => d.Role).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolePermission_Role");
        });

        modelBuilder.Entity<SalaryType>(entity =>
        {
            entity.HasKey(e => e.SalaryTypeId).HasName("PK__SalaryTy__4D6470629E612C6D");

            entity.ToTable("SalaryType");

            entity.Property(e => e.SalaryTypeId).HasColumnName("salary_type_id");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasColumnName("currency");
            entity.Property(e => e.PaymentFrequency)
                .HasMaxLength(50)
                .HasColumnName("payment_frequency");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");

            entity.HasOne(d => d.CurrencyNavigation).WithMany(p => p.SalaryTypes)
                .HasForeignKey(d => d.Currency)
                .HasConstraintName("FK_SalaryType_Currency");
        });

        modelBuilder.Entity<ShiftAssignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId).HasName("PK__ShiftAss__DA891814F6BED8CE");

            entity.ToTable("ShiftAssignment");

            entity.Property(e => e.AssignmentId).HasColumnName("assignment_id");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.ShiftId).HasColumnName("shift_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");

            entity.HasOne(d => d.Employee).WithMany(p => p.ShiftAssignments)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_ShiftAssignment_Employee");

            entity.HasOne(d => d.Shift).WithMany(p => p.ShiftAssignments)
                .HasForeignKey(d => d.ShiftId)
                .HasConstraintName("FK_ShiftAssignment_Shift");
        });

        modelBuilder.Entity<ShiftCycle>(entity =>
        {
            entity.HasKey(e => e.CycleId).HasName("PK__ShiftCyc__5D9558819591C89F");

            entity.ToTable("ShiftCycle");

            entity.Property(e => e.CycleId).HasColumnName("cycle_id");
            entity.Property(e => e.CycleName)
                .HasMaxLength(100)
                .HasColumnName("cycle_name");
            entity.Property(e => e.Description).HasColumnName("description");
        });

        modelBuilder.Entity<ShiftCycleAssignment>(entity =>
        {
            entity.HasKey(e => new { e.CycleId, e.ShiftId }).HasName("PK__ShiftCyc__4A273FA34E3F4D6C");

            entity.ToTable("ShiftCycleAssignment");

            entity.Property(e => e.CycleId).HasColumnName("cycle_id");
            entity.Property(e => e.ShiftId).HasColumnName("shift_id");
            entity.Property(e => e.OrderNumber).HasColumnName("order_number");

            entity.HasOne(d => d.Cycle).WithMany(p => p.ShiftCycleAssignments)
                .HasForeignKey(d => d.CycleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ShiftCycleAssignment_Cycle");

            entity.HasOne(d => d.Shift).WithMany(p => p.ShiftCycleAssignments)
                .HasForeignKey(d => d.ShiftId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ShiftCycleAssignment_Shift");
        });

        modelBuilder.Entity<ShiftSchedule>(entity =>
        {
            entity.HasKey(e => e.ShiftId).HasName("PK__ShiftSch__7B267220AC1B40D7");

            entity.ToTable("ShiftSchedule");

            entity.Property(e => e.ShiftId).HasColumnName("shift_id");
            entity.Property(e => e.BreakDuration).HasColumnName("break_duration");
            entity.Property(e => e.EndTime).HasColumnName("end_time");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.ShiftDate).HasColumnName("shift_date");
            entity.Property(e => e.StartTime).HasColumnName("start_time");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");
        });

        modelBuilder.Entity<SickLeave>(entity =>
        {
            entity.HasKey(e => e.LeaveId).HasName("PK__SickLeav__743350BCA3570FF7");

            entity.ToTable("SickLeave");

            entity.Property(e => e.LeaveId)
                .ValueGeneratedNever()
                .HasColumnName("leave_id");
            entity.Property(e => e.MedicalCertRequired).HasColumnName("medical_cert_required");
            entity.Property(e => e.PhysicianId).HasColumnName("physician_id");

            entity.HasOne(d => d.Leave).WithOne(p => p.SickLeave)
                .HasForeignKey<SickLeave>(d => d.LeaveId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SickLeave_Leave");

            entity.HasOne(d => d.Physician).WithMany(p => p.SickLeaves)
                .HasForeignKey(d => d.PhysicianId)
                .HasConstraintName("FK_SickLeave_Physician");
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasKey(e => e.SkillId).HasName("PK__Skill__FBBA83796A18FDA2");

            entity.ToTable("Skill");

            entity.Property(e => e.SkillId).HasColumnName("skill_id");
            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.SkillName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("skill_name");
        });

        modelBuilder.Entity<SystemAdministrator>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__SystemAd__C52E0BA8124489FC");

            entity.ToTable("SystemAdministrator");

            entity.Property(e => e.EmployeeId)
                .ValueGeneratedNever()
                .HasColumnName("employee_id");
            entity.Property(e => e.AuditVisibilityScope).HasColumnName("audit_visibility_scope");
            entity.Property(e => e.ConfigurableFields).HasColumnName("configurable_fields");
            entity.Property(e => e.SystemPrivilegeLevel).HasColumnName("system_privilege_level");

            entity.HasOne(d => d.Employee).WithOne(p => p.SystemAdministrator)
                .HasForeignKey<SystemAdministrator>(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SystemAdministrator_Employee");
        });

        modelBuilder.Entity<SystemConfiguration>(entity =>
        {
            entity.HasKey(e => e.ConfigKey).HasName("PK__SystemCo__BDF6033CB4259961");

            entity.ToTable("SystemConfiguration");

            entity.Property(e => e.ConfigKey)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("config_key");
            entity.Property(e => e.ConfigValue)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("config_value");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("last_updated");
        });

        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.HasKey(e => e.SettingName).HasName("PK__SystemSe__BCA5D462CE95B110");

            entity.Property(e => e.SettingName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TaxForm>(entity =>
        {
            entity.HasKey(e => e.TaxFormId).HasName("PK__TaxForm__3184195A961CF6E7");

            entity.ToTable("TaxForm");

            entity.Property(e => e.TaxFormId).HasColumnName("tax_form_id");
            entity.Property(e => e.FormContent).HasColumnName("form_content");
            entity.Property(e => e.Jurisdiction)
                .HasMaxLength(100)
                .HasColumnName("jurisdiction");
            entity.Property(e => e.ValidityPeriod).HasColumnName("validity_period");
        });

        modelBuilder.Entity<Termination>(entity =>
        {
            entity.HasKey(e => e.TerminationId).HasName("PK__Terminat__B66BAA1170648609");

            entity.ToTable("Termination");

            entity.Property(e => e.TerminationId).HasColumnName("termination_id");
            entity.Property(e => e.ContractId).HasColumnName("contract_id");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Reason).HasColumnName("reason");

            entity.HasOne(d => d.Contract).WithMany(p => p.Terminations)
                .HasForeignKey(d => d.ContractId)
                .HasConstraintName("FK_Termination_Contract");
        });

        modelBuilder.Entity<VacationLeave>(entity =>
        {
            entity.HasKey(e => e.LeaveId).HasName("PK__Vacation__743350BC0DA0C67D");

            entity.ToTable("VacationLeave");

            entity.Property(e => e.LeaveId)
                .ValueGeneratedNever()
                .HasColumnName("leave_id");
            entity.Property(e => e.ApprovingManager).HasColumnName("approving_manager");
            entity.Property(e => e.CarryOverDays).HasColumnName("carry_over_days");

            entity.HasOne(d => d.ApprovingManagerNavigation).WithMany(p => p.VacationLeaves)
                .HasForeignKey(d => d.ApprovingManager)
                .HasConstraintName("FK_VacationLeave_Manager");

            entity.HasOne(d => d.Leave).WithOne(p => p.VacationLeave)
                .HasForeignKey<VacationLeave>(d => d.LeaveId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VacationLeave_Leave");
        });

        modelBuilder.Entity<Verification>(entity =>
        {
            entity.HasKey(e => e.VerificationId).HasName("PK__Verifica__24F1796927600F89");

            entity.ToTable("Verification");

            entity.Property(e => e.VerificationId).HasColumnName("verification_id");
            entity.Property(e => e.ExpiryPeriod).HasColumnName("expiry_period");
            entity.Property(e => e.IssueDate).HasColumnName("issue_date");
            entity.Property(e => e.Issuer)
                .HasMaxLength(100)
                .HasColumnName("issuer");
            entity.Property(e => e.VerificationType)
                .HasMaxLength(100)
                .HasColumnName("verification_type");
        });
        modelBuilder.Entity<MissionResponseDto>().HasNoKey();

        OnModelCreatingPartial(modelBuilder);
    }

    internal void UpdateEmployeeContact(int id, string email, string phone, string address)
    {
        throw new NotImplementedException();
    }

    internal string? ViewEmployee(int id)
    {
        throw new NotImplementedException();
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
