using CompetitionCatalogMini1111.Data;
using CompetitionCatalogMini1111.Services;
using CompetitionCatalogMini1111.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Регистрираме DbContext с connection string от appsettings.json
builder.Services.AddDbContext<CompetitionDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Глобална antiforgery защита за всички POST заявки
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// AutoMapper открива профилите в Web проекта (Mappings/WebProfile)
builder.Services.AddAutoMapper(cfg => { }, typeof(Program));

// Регистрираме сървисите
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<ICompetitionService, CompetitionService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    // Добавяме демо данни само в режим Development
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<CompetitionDbContext>();

    DemoData.Seed(db);
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
