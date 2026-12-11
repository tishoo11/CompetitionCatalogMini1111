using CompetitionCatalogMini11.Web.Infrastructure;
using CompetitionCatalogMini1111.Data;
using CompetitionCatalogMini1111.Data.Entities;
using CompetitionCatalogMini1111.Services;
using CompetitionCatalogMini1111.Services.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Регистрираме DbContext с connection string от appsettings.json
builder.Services.AddDbContext<CompetitionDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ASP.NET Core Identity: потребители, вход, регистрация и роли
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredUniqueChars = 0;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<CompetitionDbContext>();

// Глобална antiforgery защита за всички POST заявки
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// Razor Pages са нужни за страниците на Identity (вход, регистрация)
builder.Services.AddRazorPages();

// AutoMapper открива профилите в Web проекта (Mappings/WebProfile)
builder.Services.AddAutoMapper(cfg => { }, typeof(Program));

// Регистрираме сървисите
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<ICompetitionService, CompetitionService>();

var app = builder.Build();

// Създаваме ролите, ако ги няма
using (var roleScope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedRolesAsync(roleScope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    // Добавяме демо данни и демо организатор само в режим Development
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<CompetitionDbContext>();

    DemoData.Seed(db);
    await IdentitySeeder.SeedDemoOrganizerAsync(scope.ServiceProvider);
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
