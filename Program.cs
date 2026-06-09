// var builder = WebApplication.CreateBuilder(args);

// // Add services to the container.
// builder.Services.AddControllersWithViews();

// var app = builder.Build();

// // Configure the HTTP request pipeline.
// if (!app.Environment.IsDevelopment())
// {
//     app.UseExceptionHandler("/Home/Error");
// }
// app.UseStaticFiles();

// app.UseRouting();

// app.UseAuthorization();

// app.MapControllerRoute(
//     name: "default",
//     pattern: "{controller=Home}/{action=Index}/{id?}");

// app.Run();


using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MRDUIUX.Services; // 💡 USING SERVICE TỪ NAMESPACE MRDUIUX.Services

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 💡 ĐĂNG KÝ SERVICE CHATBOT
// Dùng AddSingleton để đảm bảo chỉ có 1 instance của service quản lý file knowledge.txt.
builder.Services.AddSingleton<IChatbotKnowledgeService, ChatbotKnowledgeService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    // Cập nhật default controller nếu cần, nhưng Home/Index là chuẩn
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();