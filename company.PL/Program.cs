using AutoMapper;
using company.DAL.Data.Contexts;
using company.DAL.Models;
using company.PL.Mapping;
using company.PL.Services;
using company.PLL.Interfaces;
using company.PLL.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//builder.Services.AddScoped<IDepartmentRepository,DepartmentRopository>();
//builder.Services.AddScoped<IEmployeeRebository,EmployeeRebository>();
builder.Services.AddAutoMapper(M => M.AddProfile(new EmployeeProfile())); 
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IScopedService, ScopedService>(); //per request
/*
builder.Services.AddSingleton<ISingeltonService, SingeltonService>();// per application
builder.Services.AddTransient<ITransentService, TransentService>(); //per operation
*/


builder.Services.AddDbContext<CompanyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
