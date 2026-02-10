using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Data.SqlClient;
using System.Data;
using CcmApp.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
  .AddCookie(options =>
  {
    options.LoginPath = "/Auth/Login";
    options.AccessDeniedPath = "/Auth/Denied";
  });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IDbConnection>(_ =>
  new SqlConnection(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<UserRepo>();
builder.Services.AddScoped<PatientRepo>();
builder.Services.AddScoped<ConsentRepo>();
builder.Services.AddScoped<CarePlanRepo>();
builder.Services.AddScoped<ActivityRepo>();
builder.Services.AddScoped<BillingRepo>();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
  name: "default",
  pattern: "{controller=Patients}/{action=Index}/{id?}");


app.Run();
