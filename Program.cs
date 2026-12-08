using HairSalon.Web.Components;
using HairSalon.Web.Components.Account;
using HairSalon.Web.Data;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using HairSalon.Web.Services;
using HairSalon.Web.Clients;

namespace HairSalon.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

			builder.Services.AddControllersWithViews();
			builder.Services.AddScoped<ServiceCatalog>();
            builder.Services.AddScoped<StylistCatalog>();
            builder.Services.AddScoped<AppointmentService>();
            builder.Services.AddScoped<AppointmentApiClient>();
            builder.Services.AddHttpClient<ServiceApiClient>();
            builder.Services.AddHttpClient<StylistApiClient>();

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddCascadingAuthenticationState();
            builder.Services.AddScoped<IdentityUserAccessor>();
            builder.Services.AddScoped<IdentityRedirectManager>();
            builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

            builder.Services.AddAuthentication(options =>
                {
                    options.DefaultScheme = IdentityConstants.ApplicationScheme;
                    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
                })
                .AddIdentityCookies();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();

            builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

            var app = builder.Build();

            await RoleSeeder.SeedAsync(app.Services);

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
            {
				await SalonDataSeeder.SeedAsync(app.Services);

				var adminEmail = app.Configuration["AdminAccount:Email"];

				if (!string.IsNullOrWhiteSpace(adminEmail))
				{
					await AdminSeeder.SeedAsync(app.Services, adminEmail);
				}

				app.UseMigrationsEndPoint();
			}
			else
			{
				app.UseExceptionHandler("/Error");
				app.UseHsts();
			}

			app.UseHttpsRedirection();

            app.UseAntiforgery();
            app.MapControllers();
            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            // Add additional endpoints required by the Identity /Account Razor components.
            app.MapAdditionalIdentityEndpoints();

            await app.RunAsync();
        }
    }
}
