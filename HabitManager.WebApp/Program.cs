using HabitManager.Shared;
using HabitManager.Shared.Http;
using HabitManager.Shared.Services;
using HabitManager.WebApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddTransient<BearerTokenHandler>();

// Piekļuve pašreizējam pieprasījumam un sesijas izveide:
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".HabitManager.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromHours(8);
});

// HttpClient bez BearerTokenHandler pieprasījumiem neaizsargātiem endpointiem:
builder.Services.AddHttpClient<IAuthService, MvcAuthService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5146/");
    client.Timeout = TimeSpan.FromSeconds(5);
});
// HttpClient ar BearerTokenHandler pieprasījumiem aizsargātiem endpointiem:
builder.Services.AddHttpClient<IHabitProvider, HabitApiService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5146/");
    client.Timeout = TimeSpan.FromSeconds(5);
}).AddHttpMessageHandler<BearerTokenHandler>();

builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
