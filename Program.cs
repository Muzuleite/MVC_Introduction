using Microsoft.EntityFrameworkCore;
using MVC_Introduction.Data;
using MVC_Introduction.DependencyResolvers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<MyContext>(x => x.UseSqlServer(builder.Configuration.GetConnectionString("MyConnection")).UseLazyLoadingProxies());
builder.Services.AddDbContextService();
var app = builder.Build();

app.MapGet("/contact", () => "İletişim");
app.MapGet("/about", () => "Hakkımızda");

app.UseRouting();

app.UseEndpoints(endpoints => 
{
    endpoints.MapDefaultControllerRoute();

});

app.Run();