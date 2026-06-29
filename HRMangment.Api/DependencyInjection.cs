using FluentValidation;
using FluentValidation.AspNetCore;
using HRMangment.Api.Authentication;
using HRMangment.Api.DataBase;
using HRMangment.Api.Services.Account;
using HRMangment.Api.Services.Auth;
using HRMangment.Api.Services.BackGroundService;
using HRMangment.Api.Services.CashFundService;
using HRMangment.Api.Services.CertificateService;
using HRMangment.Api.Services.EmployeeContracts;
using HRMangment.Api.Services.EmployeeDocuments;
using HRMangment.Api.Services.EmployeeDues;
using HRMangment.Api.Services.EmployeeWallet;
using HRMangment.Api.Services.EmployeeWarnings;
using HRMangment.Api.Services.ExpiringDocuments;
using HRMangment.Api.Services.HotelFilesService;
using HRMangment.Api.Services.LeaveRequests;
using HRMangment.Api.Services.Mailing;
using HRMangment.Api.Services.MyDepartment;
using HRMangment.Api.Services.MyEmployee;
using HRMangment.Api.Services.MyMedicalCheckup;
using HRMangment.Api.Services.MyPosition;
using HRMangment.Api.Services.TaxProfileService;
using HRMangment.Api.Settings;
using HRMangment.Api.Validators.Account;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace HRMangment.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            // Swagger + SignalR
            services.AddSwaggerGen();
            services.AddSignalR();

            // CORS
           services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            // DbContext
            services.AddDbContext<ApplicationDbContext>(opt =>
                opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // ================= JWT CONFIG =================

            services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.sectionName));

            var jwtSection = configuration.GetSection(JwtOptions.sectionName);
            if (!jwtSection.Exists())
            {
                throw new InvalidOperationException(
                    $"JWT section '{JwtOptions.sectionName}' is missing from configuration.");
            }

            var key = jwtSection.GetValue<string>("Key");
            var issuer = jwtSection.GetValue<string>("Issuer");
            var audience = jwtSection.GetValue<string>("Audience");
            var expiryMinutes = jwtSection.GetValue<int?>("ExpiryMinutes") ?? 60;

            if (string.IsNullOrWhiteSpace(key) ||
                string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException(
                    "Jwt config is invalid. Make sure Key, Issuer, and Audience are set in the Jwt section in appsettings.json.");
            }

            var keyBytes = Encoding.UTF8.GetBytes(key);

            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(o =>
                {
                    o.SaveToken = true;
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

                        ValidateIssuer = true,
                        ValidIssuer = issuer,

                        ValidateAudience = true,
                        ValidAudience = audience,

                        ValidateLifetime = true
                    };
                });

            // ================= MAIL SETTINGS =================

            services.Configure<MailSettings>(configuration.GetSection("MailSettings"));
            services.AddTransient<IEmailSender, MailService>();

            // ================= SERVICES =================

            services.AddScoped<IJwtProvider, JwtProvider>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IPositionService, PositionService>();
            services.AddScoped<IExpiringDocumentsSyncService, ExpiringDocumentsSyncService>();
            services.AddHostedService<DocumentPriorityUpdater>();
            services.AddHostedService<DocumentsDailySyncHostedService>();
            services.AddScoped<IHotelFilesService, HotelFilesService>();
            services.AddScoped<ITaxProfileService, TaxProfileService>();
            services.AddScoped<ICertificateService, CertificateService>();
            services.AddScoped<IEmployeeWarningsService, EmployeeWarningsService>();
            services.AddScoped<IEmployeeContractsService, EmployeeContractsService>();
            services.AddScoped<ILeaveRequestsService, LeaveRequestsService>();
            services.AddScoped<ICashFundService, CashFundService>();
            services.AddScoped<IEmployeeDuesService, EmployeeDuesService>();
            services.AddScoped<IEmployeeDocumentStorageService, EmployeeDocumentStorageService>();
            services.AddScoped<IEmployeeWalletService, EmployeeWalletService>();
            services.AddScoped<IMedicalCheckupService, MedicalCheckupService>();

            // ================= FLUENT VALIDATION =================

            // AddControllers() انت بتنده عليها في Program.cs بالفعل هنا بس بنفعل الفالديشن
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<ChangePasswordRequestValidator>();

            return services;
        }
    }
}