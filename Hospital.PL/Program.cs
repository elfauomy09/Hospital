using Hospital.DAL.DataBase;
using Hospital.DAL.Entities;
using Hospital.DAL.Enum;
using Hospital.DAL.Repo.Abstraction;
using Hospital.DAL.Repo.Implementation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Hospital.BLL.Service.Abstraction;
using Hospital.BLL.Service.Implementation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Enhancement ConnectionString
var connectionString = builder.Configuration.GetConnectionString("Hospital");

builder.Services.AddDbContext<HospitalDbContext>(options =>
    options.UseSqlServer(connectionString));

// Identity
builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 0;
})
.AddEntityFrameworkStores<HospitalDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
});
builder.Services.AddScoped<IDoctorRepo,DoctorRepo>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IDoctorScheduleRepo, DoctorscheduleRepo>();
builder.Services.AddScoped<IDoctorScheduleService,DoctorScheduleService>();
builder.Services.AddScoped<IPatientRepo, PatientRepo>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<INurseRepo, NurseRepo>();
builder.Services.AddScoped<INurseService, NurseService>();
builder.Services.AddScoped<IPrescriptionRepo, PrescriptionRepo>();
builder.Services.AddScoped<IPrescriptionService, PrescriptionService>();
builder.Services.AddScoped<IAppointmentRepo, AppointmentRepo>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IMedicalRecordRepo, MedicalRecordRepo>();
builder.Services.AddScoped<IMedicalRecordService, MedicalRecordService>();
builder.Services.AddScoped<IMedicationRepo, MedicationRepo>();
builder.Services.AddScoped<IMedicationService, MedicationService>();
builder.Services.AddScoped<IPrescriptionItemRepo, PrescriptionItemRepo>();
builder.Services.AddScoped<IPrescriptionItemService, PrescriptionItemService>();

var app = builder.Build();

// Seed default Admin account
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<User>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    const string adminRole = "Admin";
    const string adminEmail = "yousef@gmail.com";
    const string adminUserName = "Yousef_Ahmed";
    const string adminPassword = "Yousef12_4ahmed";

    if (!await roleManager.RoleExistsAsync(adminRole))
    {
        var roleResult = await roleManager.CreateAsync(new IdentityRole(adminRole));
        if (!roleResult.Succeeded)
        {
            throw new Exception("Role creation failed: " + string.Join(" | ", roleResult.Errors.Select(e => e.Description)));
        }
    }

    var adminUser = await userManager.FindByEmailAsync(adminEmail)
                    ?? await userManager.FindByNameAsync(adminUserName);

    if (adminUser == null)
    {
        adminUser = new User
        {
            UserName = adminUserName,
            Email = adminEmail,
            EmailConfirmed = true,
            FullName = "Yousef_Ahmed",
            Role = Role.Admin,
            IsActive = IsActive.Active
        };

        var created = await userManager.CreateAsync(adminUser, adminPassword);
        if (!created.Succeeded)
        {
            throw new Exception("User creation failed: " + string.Join(" | ", created.Errors.Select(e => e.Description)));
        }
    }

    if (!await userManager.IsInRoleAsync(adminUser, adminRole))
    {
        var roleAssign = await userManager.AddToRoleAsync(adminUser, adminRole);
        if (!roleAssign.Succeeded)
        {
            throw new Exception("AddToRole failed: " + string.Join(" | ", roleAssign.Errors.Select(e => e.Description)));
        }
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();