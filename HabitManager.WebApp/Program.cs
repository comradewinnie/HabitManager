using HabitManager.Shared.Services;
using HabitManager.WebApp.Filters;
using HabitManager.WebApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<RedirectOnUnauthorizedApiFilter>();  // izlaižam caur filtru katru izmesto izņēmumu
});

builder.Services.AddTransient<BearerTokenHandler>(sp =>  // MI pateica, kā pierakstīties notikumam
{
    var authService = sp.GetRequiredService<IAuthService>();  // lai piekļutu tokenam
    var httpContextAccessor = sp.GetRequiredService<IHttpContextAccessor>();  // lai izmainītu pašreizējo pieprasījumu

    var handler = new BearerTokenHandler(authService);
    handler.OnUnauthorizedAsync += () =>
    {
        var context = httpContextAccessor.HttpContext;
        if (context is not null)
            context.Items["UnauthorizedApiCall"] = true;

        return Task.CompletedTask;
    };

    return handler;
});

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
    app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
    }));
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapGet("/", () => Results.Redirect("/account/login"));

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();
