using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// MVC servisleri (Controller + View) eklenir
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Hata sayfasý / HSTS (opsiyonel, development dýþý)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// HTTPS yönlendirme (opsiyonel ama önerilir)
app.UseHttpsRedirection();

// wwwroot içindeki dosyalarý (css/js/img) servis etmek için
app.UseStaticFiles();

// Routing middleware'i
app.UseRouting();

// (Kimlik doðrulama/Yetkilendirme varsa) app.UseAuthentication(); app.UseAuthorization();

// Varsayýlan route: / => HomeController.Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Uygulamayý çalýþtýr
app.Run();

/*
==================== KAVRAMLAR ve METOT AÇIKLAMALARI ====================

Controller:
- Gelen HTTP isteklerini karþýlayan sýnýflardýr. Ýþ mantýðýný koordine eder, Model'den veri alýr ve View'e iletir.
- Örnek: HomeController, ProductController.

Action:
- Bir Controller içindeki tek tek uç noktalar (metotlar). URL ile eþleþir, iþlem yapar ve sonuç döner.
- Örnek: Index(), Details(int id).

Model:
- Uygulamanýn veri/iþ kurallarýný temsil eden sýnýflar. View'e taþýnacak veriyi tutar.
- Örnek: HelloModel { Message, Time }.

View:
- Kullanýcýya gösterilen HTML çýktýsýnýn üretildiði þablon dosyalarý (.cshtml).
- Controller, Model'i View'e gönderir; View Razor ile HTML üretir.

Razor:
- .cshtml dosyalarýnda C# ile HTML'i birleþtiren sözdizimi/motor.
- Örnek: @Model.Message, @DateTime.Now gibi C# ifadelerini HTML içinde yazabilirsin.

RazorView:
- Razor ile derlenmiþ ve çalýþtýrýlan View çýktýsý (render edilmiþ HTML).

wwwroot:
- Statik dosyalarýn (css/js/img) public olarak servis edildiði kök klasördür.
- app.UseStaticFiles() ile etkinleþir, /css/site.css gibi path'lerle eriþilir.

builder.Build():
- Servisleri ve middleware konfigurasyonlarýný tanýmladýktan sonra WebApplication örneðini oluþturur.
- Bu örnek üzerinden pipeline (UseRouting, UseStaticFiles vb.) çalýþýr.

app.Run():
- Uygulamayý baþlatýr ve gelen HTTP isteklerini kabul etmeye baþlar.
- Pipeline'ýn son adýmýdýr (terminal middleware).
*/
