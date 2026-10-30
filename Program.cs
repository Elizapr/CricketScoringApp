using CricketScoringApp.Data;
using CricketScoringApp.Data.Entities;
using CricketScoringApp.Middleware;
using CricketScoringApp.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

namespace CricketScoringApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();
        builder.Services.AddDbContext<AppDbContext>();


        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.AccessDeniedPath = "/Account/AccessDenied";
            // options.LogoutPath = "/Account/Logout";
        });
        builder.Services.AddHttpContextAccessor();
        // builder.Services.AddDistributedMemoryCache();// need to ask
        builder.Services.AddSession();

        builder.Services.AddScoped<IPasswordHasher<Account>, PasswordHasher<Account>>();
        builder.Services.AddScoped<IAccountService, AccountService>();
        builder.Services.AddScoped<ScoringService>();
        builder.Services.AddScoped<SetupService>();
        builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

        builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add<WebUserContextViewDataFilter>();
            });
        var app = builder.Build();
        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        // DbSeeder.Seed(context);

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();
        app.UseSession();
        app.UseMiddleware<WebUserContextMiddleware>();

        app.MapStaticAssets();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}
