using Demo.BusinessLogic.Profiles;
using Demo.BusinessLogic.Services.DepartmentServices;
using Demo.BusinessLogic.Services.EmployeeServices;
using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Models.IdentityModel;
using Demo.DataAccess.Repositories.UnitOfWork;
using Demo.Presentation.Helper;
using Demo.Presentation.Services.FileServices;
using Demo.Presentation.Settings;
using Demo.Presentation.Utilities;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo.Presentation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Add services to the container.

            builder.Services.AddControllersWithViews(options => options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
            //builder.Services.AddScoped<ApplicationDbContext>();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                options.UseLazyLoadingProxies();
            });
            //builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            //builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            builder.Services.AddScoped<IDepartmentService, DepartmentService>();
            builder.Services.AddAutoMapper(M => M.AddProfile(new MappingProfiles()));
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IFileService, FileService>();

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                            .AddEntityFrameworkStores<ApplicationDbContext>()
                            .AddDefaultTokenProviders();

            //builder.Services.AddAuthentication(options =>
            //{
            //    options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
            //    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
            //    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
            //}).AddCookie(option =>
            //{
            //    option.LoginPath = "/Account/Login";
            //    option.AccessDeniedPath = "/Shared/Error";
            //    option.ExpireTimeSpan = TimeSpan.FromDays(5);
            //    option.ForwardSignOut = "/Account/Logout";
            //});

            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSetting"));
            builder.Services.Configure<SmsSettings>(builder.Configuration.GetSection("Twilio"));
            builder.Services.AddTransient<IMailService, MailService>();
            builder.Services.AddTransient<ISmsService, SmsService>();



            //builder.Services.AddAuthentication(o =>
            //{
            //    o.DefaultAuthenticateScheme = GoogleDefaults.AuthenticationScheme;
            //    o.DefaultChallengeScheme= GoogleDefaults.AuthenticationScheme;
            //}).AddGoogle(o =>
            //{
            //    IConfiguration GoogleAuthSection = builder.Configuration.GetSection("Authentication:Google");
            //    o.ClientId = GoogleAuthSection["ClientId"]!;
            //    o.ClientSecret = GoogleAuthSection["ClientSecret"]!;
            //});


            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
                options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
                options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
            })
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Shared/Error";
                options.ExpireTimeSpan = TimeSpan.FromDays(5);
            })
            .AddGoogle(options =>
            {
                IConfiguration GoogleAuthSection = builder.Configuration.GetSection("Authentication:Google");
                options.ClientId = GoogleAuthSection["ClientId"]!;
                options.ClientSecret = GoogleAuthSection["ClientSecret"]!;
            });

            #endregion Add services to the container.

            var app = builder.Build();

            #region Configure the HTTP request pipeline (MiddleWares)

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            #endregion Configure the HTTP request pipeline (MiddleWares)

            app.Run();
        }
    }
}