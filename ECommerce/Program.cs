using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ECommerce.Data;
using ECommerce.Areas.Identity.Data;
using ECommerce.Service.IServices;
using ECommerce.Service.Services;
using Autofac;
using ECommerce.Service;
using Autofac.Extensions.DependencyInjection;
using ECommerce.Areas.StripePayment.Models;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("ECommerceContextConnection") ?? throw new InvalidOperationException("Connection string 'ECommerceContextConnection' not found.");

builder.Services.AddDbContext<ECommerceContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddIdentity<ECommerceUser,IdentityRole>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddDefaultTokenProviders().AddDefaultUI().AddEntityFrameworkStores<ECommerceContext>();

builder.Services.Configure<StripeSetting>(builder.Configuration.GetSection("StripeSetting"));

// Add services to the container.
builder.Services.AddControllersWithViews();

//AUTO FAC REGISTER
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory())
.ConfigureContainer<ContainerBuilder>(builder =>
{
    builder.RegisterModule(new AutoFacBusinessModule());
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.UseEndpoints(endpoint =>
{
    endpoint.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
    endpoint.MapRazorPages();
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
