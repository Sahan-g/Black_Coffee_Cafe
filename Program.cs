using Black_Coffee_Cafe.Data;
using Black_Coffee_Cafe.Models;
using Black_Coffee_Cafe.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Stripe;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("defaultConnection"));
});

builder.Services.AddDefaultIdentity<User>()
    .AddDefaultTokenProviders()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.Configure<AdminSeedOptions>(builder.Configuration.GetSection(AdminSeedOptions.SectionName));
builder.Services.Configure<StripeOptions>(builder.Configuration.GetSection(StripeOptions.SectionName));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

var stripeOptions = builder.Configuration.GetSection(StripeOptions.SectionName).Get<StripeOptions>() ?? new StripeOptions();
if (!string.IsNullOrWhiteSpace(stripeOptions.SecretKey))
{
    StripeConfiguration.ApiKey = stripeOptions.SecretKey;
}

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var serviceProvider = scope.ServiceProvider;
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
    var adminSeedOptions = builder.Configuration.GetSection(AdminSeedOptions.SectionName).Get<AdminSeedOptions>() ?? new AdminSeedOptions();

    await EnsureRolesAsync(roleManager);
    await EnsureAdminUserAsync(userManager, adminSeedOptions);
}

app.Run();

static async Task EnsureRolesAsync(RoleManager<IdentityRole> roleManager)
{
    foreach (var role in new[] { "Admin", "User" })
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

static async Task EnsureAdminUserAsync(UserManager<User> userManager, AdminSeedOptions adminSeedOptions)
{
    if (string.IsNullOrWhiteSpace(adminSeedOptions.Email) || string.IsNullOrWhiteSpace(adminSeedOptions.Password))
    {
        return;
    }

    if (await userManager.FindByEmailAsync(adminSeedOptions.Email) != null)
    {
        return;
    }

    var user = new User
    {
        UserName = adminSeedOptions.Email,
        FirstName = adminSeedOptions.FirstName,
        LastName = adminSeedOptions.LastName,
        Email = adminSeedOptions.Email,
        NormalizedEmail = adminSeedOptions.Email.ToUpperInvariant(),
    };

    await userManager.CreateAsync(user, adminSeedOptions.Password);
    await userManager.AddToRoleAsync(user, "Admin");
}
