using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hospital.DAL.Migrations;

/// <inheritdoc />
public partial class _20261202162700_Initial_NewDB : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Discriminator = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Role = table.Column<int>(type: "int", nullable: true),
                IsActive = table.Column<int>(type: "int", nullable: true),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Medications",
            columns: table => new
            {
                MedicationId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                StockQuantity = table.Column<int>(type: "int", nullable: false),
                UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                ModifirrUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeleterUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Medications", x => x.MedicationId);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Doctors",
            columns: table => new
            {
                DoctorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Specialization = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                LicenseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                UserID = table.Column<string>(type: "nvarchar(450)", nullable: true),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                ModifirrUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeleterUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Doctors", x => x.DoctorId);
                table.ForeignKey(
                    name: "FK_Doctors_AspNetUsers_UserID",
                    column: x => x.UserID,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Nurses",
            columns: table => new
            {
                NurseId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Shift = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserID = table.Column<string>(type: "nvarchar(450)", nullable: true),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                ModifirrUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeleterUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Nurses", x => x.NurseId);
                table.ForeignKey(
                    name: "FK_Nurses_AspNetUsers_UserID",
                    column: x => x.UserID,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Patients",
            columns: table => new
            {
                ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Gender = table.Column<int>(type: "int", nullable: false),
                BloodType = table.Column<int>(type: "int", nullable: false),
                BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Allergies = table.Column<string>(type: "nvarchar(max)", nullable: false),
                UserID = table.Column<string>(type: "nvarchar(450)", nullable: true),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                ModifirrUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeleterUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Patients", x => x.ID);
                table.ForeignKey(
                    name: "FK_Patients_AspNetUsers_UserID",
                    column: x => x.UserID,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "DoctorSchedule",
            columns: table => new
            {
                DoctorScheduleId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DayOfWeek = table.Column<int>(type: "int", nullable: false),
                StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                DoctorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                ModifirrUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeleterUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DoctorSchedule", x => x.DoctorScheduleId);
                table.ForeignKey(
                    name: "FK_DoctorSchedule_Doctors_DoctorId",
                    column: x => x.DoctorId,
                    principalTable: "Doctors",
                    principalColumn: "DoctorId");
            });

        migrationBuilder.CreateTable(
            name: "Appointments",
            columns: table => new
            {
                AppointmentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PatientId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                DoctorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                NurseId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                ModifirrUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeleterUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Appointments", x => x.AppointmentId);
                table.ForeignKey(
                    name: "FK_Appointments_Doctors_DoctorId",
                    column: x => x.DoctorId,
                    principalTable: "Doctors",
                    principalColumn: "DoctorId");
                table.ForeignKey(
                    name: "FK_Appointments_Nurses_NurseId",
                    column: x => x.NurseId,
                    principalTable: "Nurses",
                    principalColumn: "NurseId");
                table.ForeignKey(
                    name: "FK_Appointments_Patients_PatientId",
                    column: x => x.PatientId,
                    principalTable: "Patients",
                    principalColumn: "ID");
            });

        migrationBuilder.CreateTable(
            name: "MedicalRecords",
            columns: table => new
            {
                MedicalRecordId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                TreatmentPlan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Diagnosis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Symptoms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AppointmentId = table.Column<int>(type: "int", nullable: true),
                NurseId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                DoctorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                ModifirrUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeleterUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MedicalRecords", x => x.MedicalRecordId);
                table.ForeignKey(
                    name: "FK_MedicalRecords_Appointments_AppointmentId",
                    column: x => x.AppointmentId,
                    principalTable: "Appointments",
                    principalColumn: "AppointmentId");
                table.ForeignKey(
                    name: "FK_MedicalRecords_Doctors_DoctorId",
                    column: x => x.DoctorId,
                    principalTable: "Doctors",
                    principalColumn: "DoctorId");
                table.ForeignKey(
                    name: "FK_MedicalRecords_Nurses_NurseId",
                    column: x => x.NurseId,
                    principalTable: "Nurses",
                    principalColumn: "NurseId");
            });

        migrationBuilder.CreateTable(
            name: "Prescriptions",
            columns: table => new
            {
                PrescriptionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IssuedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Instructions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                MedicalRecordId = table.Column<int>(type: "int", nullable: true),
                PatientId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                ModifirrUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeleterUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Prescriptions", x => x.PrescriptionId);
                table.ForeignKey(
                    name: "FK_Prescriptions_MedicalRecords_MedicalRecordId",
                    column: x => x.MedicalRecordId,
                    principalTable: "MedicalRecords",
                    principalColumn: "MedicalRecordId");
                table.ForeignKey(
                    name: "FK_Prescriptions_Patients_PatientId",
                    column: x => x.PatientId,
                    principalTable: "Patients",
                    principalColumn: "ID");
            });

        migrationBuilder.CreateTable(
            name: "PrescriptionItems",
            columns: table => new
            {
                PrescriptionItemId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Frequency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                Duration = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PrescriptionId = table.Column<int>(type: "int", nullable: true),
                MedicationId = table.Column<int>(type: "int", nullable: true),
                CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatorUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                ModifirrUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeleterUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrescriptionItems", x => x.PrescriptionItemId);
                table.ForeignKey(
                    name: "FK_PrescriptionItems_Medications_MedicationId",
                    column: x => x.MedicationId,
                    principalTable: "Medications",
                    principalColumn: "MedicationId");
                table.ForeignKey(
                    name: "FK_PrescriptionItems_Prescriptions_PrescriptionId",
                    column: x => x.PrescriptionId,
                    principalTable: "Prescriptions",
                    principalColumn: "PrescriptionId");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_DoctorId",
            table: "Appointments",
            column: "DoctorId");

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_NurseId",
            table: "Appointments",
            column: "NurseId");

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_PatientId",
            table: "Appointments",
            column: "PatientId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            table: "AspNetRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true,
            filter: "[NormalizedName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            table: "AspNetUserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true,
            filter: "[NormalizedUserName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Doctors_UserID",
            table: "Doctors",
            column: "UserID");

        migrationBuilder.CreateIndex(
            name: "IX_DoctorSchedule_DoctorId",
            table: "DoctorSchedule",
            column: "DoctorId");

        migrationBuilder.CreateIndex(
            name: "IX_MedicalRecords_AppointmentId",
            table: "MedicalRecords",
            column: "AppointmentId",
            unique: true,
            filter: "[AppointmentId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_MedicalRecords_DoctorId",
            table: "MedicalRecords",
            column: "DoctorId");

        migrationBuilder.CreateIndex(
            name: "IX_MedicalRecords_NurseId",
            table: "MedicalRecords",
            column: "NurseId");

        migrationBuilder.CreateIndex(
            name: "IX_Nurses_UserID",
            table: "Nurses",
            column: "UserID");

        migrationBuilder.CreateIndex(
            name: "IX_Patients_UserID",
            table: "Patients",
            column: "UserID");

        migrationBuilder.CreateIndex(
            name: "IX_PrescriptionItems_MedicationId",
            table: "PrescriptionItems",
            column: "MedicationId");

        migrationBuilder.CreateIndex(
            name: "IX_PrescriptionItems_PrescriptionId",
            table: "PrescriptionItems",
            column: "PrescriptionId");

        migrationBuilder.CreateIndex(
            name: "IX_Prescriptions_MedicalRecordId",
            table: "Prescriptions",
            column: "MedicalRecordId");

        migrationBuilder.CreateIndex(
            name: "IX_Prescriptions_PatientId",
            table: "Prescriptions",
            column: "PatientId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AspNetRoleClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens");

        migrationBuilder.DropTable(
            name: "DoctorSchedule");

        migrationBuilder.DropTable(
            name: "PrescriptionItems");

        migrationBuilder.DropTable(
            name: "AspNetRoles");

        migrationBuilder.DropTable(
            name: "Medications");

        migrationBuilder.DropTable(
            name: "Prescriptions");

        migrationBuilder.DropTable(
            name: "MedicalRecords");

        migrationBuilder.DropTable(
            name: "Appointments");

        migrationBuilder.DropTable(
            name: "Doctors");

        migrationBuilder.DropTable(
            name: "Nurses");

        migrationBuilder.DropTable(
            name: "Patients");

        migrationBuilder.DropTable(
            name: "AspNetUsers");
    }
}
