using BibliographyGenerationApp.Contracts;
using BibliographyGenerationApp.Contracts.Account;
using BibliographyGenerationApp.Data;
using BibliographyGenerationApp.Services;
using BibliographyGenerationApp.Services.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<BibliographyDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IDepositOrderService, DepositOrderService>();
builder.Services.AddScoped<IDepositOrderBookService, DepositOrderToBookService>();
builder.Services.AddScoped<IIdentityService, IdentityService>();
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<BibliographyDbContext>()
.AddDefaultTokenProviders();
builder.Services.Configure<IdentityOptions>(options =>
{
    options.User.RequireUniqueEmail = true;
});
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(Program).Assembly);
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();