# ASP.NET Core Empty → MVC Yapılandırma (Pratik)

## 📂 Klasör Yapısı

```
AspNet_Core_Empty_Pratik/
 ├─ Controllers/
 │   └─ HomeController.cs
 ├─ Models/
 │   └─ HelloModel.cs
 ├─ Views/
 │   ├─ Home/
 │   │  └─ Index.cshtml
 │   └─ Shared/
 │      └─ _Layout.cshtml
 ├─ wwwroot/
 │   └─ css/
 │      └─ site.css
 └─ Program.cs
```

---

## ⚙️ Program.cs Ayarları

* `builder.Services.AddControllersWithViews();` → MVC servislerini ekler.
* `app.UseStaticFiles();` → wwwroot içindeki css/js/img dosyalarını servis eder.
* `app.UseRouting();` → routing mekanizmasını aktif eder.
* `app.MapControllerRoute(...)` → varsayılan routing ayarını yapar (`Home/Index`).
* `app.Run();` → uygulamayı başlatır.

---

## 🧩 Controller

`Controllers/HomeController.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using AspNet_Core_Empty_Pratik.Models;

namespace AspNet_Core_Empty_Pratik.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var vm = new HelloModel
            {
                Message = "ASP.NET Core MVC'ye Hoş Geldin!",
                Time = DateTime.Now
            };
            return View(vm);
        }
    }
}
```

---

## 🗄️ Model

`Models/HelloModel.cs`

```csharp
namespace AspNet_Core_Empty_Pratik.Models
{
    public class HelloModel
    {
        public string Message { get; set; } = "";
        public DateTime Time { get; set; }
    }
}
```

---

## 🎨 View

`Views/Home/Index.cshtml`

```cshtml
@model AspNet_Core_Empty_Pratik.Models.HelloModel
@{
    Layout = "~/Views/Shared/_Layout.cshtml";
    ViewData["Title"] = "Anasayfa";
}

<section>
    <h2>@Model.Message</h2>
    <p>Sunucu zamanı: <strong>@Model.Time</strong></p>
</section>
```

---

## 🖼️ Layout

`Views/Shared/_Layout.cshtml`

```cshtml
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="utf-8" />
    <title>@ViewData["Title"] - MVC Proje Pratik</title>
    <link rel="stylesheet" href="~/css/site.css" />
</head>
<body>
    <header>
        <h1>MVC Proje Pratik</h1>
        <nav><a href="/">Ana Sayfa</a></nav>
    </header>
    <main>
        @RenderBody()
    </main>
    <footer>
        <small>© @DateTime.Now.Year MVC Proje Pratik</small>
    </footer>
</body>
</html>
```

---

## 📦 wwwroot

`wwwroot/css/site.css`

```css
body { font-family: Arial, sans-serif; margin: 0; }
h2 { color: #0b6cff; }
```

---

## 📝 Kavramlar

* **Controller** → İstekleri karşılayan sınıflar.
* **Action** → Controller içindeki metotlar.
* **Model** → Veri yapıları / iş kuralları.
* **View** → HTML çıktısı (cshtml).
* **Razor** → C# + HTML şablonlama motoru.
* **RazorView** → Render edilmiş HTML çıktısı.
* **wwwroot** → Statik dosyaların tutulduğu klasör.
* **builder.Build()** → Uygulama nesnesini oluşturur.
* **app.Run()** → Uygulamayı çalıştırır.
