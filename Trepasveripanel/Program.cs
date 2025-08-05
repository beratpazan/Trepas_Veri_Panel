using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Trepasveripanel.Data;
using Trepasveripanel.Models; 

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();

// Veritabaný Baðlamýný Ekle
builder.Services.AddDbContext<TrepasDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Kimlik Doðrulama (Authentication) Servislerini Ekle
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";        
        options.LogoutPath = "/Account/Logout";      
        options.AccessDeniedPath = "/Account/AccessDenied"; 
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30); 
        options.SlidingExpiration = true;            
    });

// Swagger/API belgeleri için gerekli servisler 
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// HTTP Ýstek Ýþleme Hattýný Yapýlandýr 
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); 
    app.UseSwagger();                
    app.UseSwaggerUI();              // Swagger UI'a eriþim yolu saðlar
}
else 
{
    app.UseExceptionHandler("/Home/Error"); 
    app.UseHsts();                         
}

app.UseHttpsRedirection(); 
app.UseStaticFiles();      

app.UseRouting(); 

app.UseAuthentication(); 
app.UseAuthorization();  


app.MapControllerRoute(
    name: "admin",
    pattern: "Admin/{controller=Admin}/{action=Dashboard}/{id?}"); 


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();