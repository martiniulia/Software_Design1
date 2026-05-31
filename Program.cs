using FlowerShop.Data;
using FlowerShop.Middleware;
using FlowerShop.Repositories;
using FlowerShop.Repositories.Interfaces;
using FlowerShop.Services;
using FlowerShop.Services.Interfaces;
using FlowerShop.Extensions;
using FlowerShop.Hubs;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(options =>
{
    options.Conventions.Add(new ApiControllerRouteConvention());
});
builder.Services.AddDistributedMemoryCache();

builder.Services.AddHttpClient("CatalogService", client =>
{
    client.BaseAddress = new Uri("http://localhost:5001/");
});
builder.Services.AddHttpClient("OrderService", client =>
{
    client.BaseAddress = new Uri("http://localhost:5002/");
});
builder.Services.AddHttpClient("UserService", client =>
{
    client.BaseAddress = new Uri("http://localhost:5003/");
});
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ), contextLifetime: ServiceLifetime.Scoped, optionsLifetime: ServiceLifetime.Singleton);

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ), ServiceLifetime.Singleton);
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IFlowerRepository, FlowerRepository>();
builder.Services.AddScoped<IBouquetRepository, BouquetRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IFloristRepository, FloristRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOrdersService, OrdersService>();
builder.Services.AddScoped<IFlowerService, FlowerService>();
builder.Services.AddScoped<IBouquetService, BouquetService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IFloristsService, FloristsService>();
builder.Services.AddScoped<IFloristOrdersService, FloristOrdersService>();
builder.Services.AddScoped<ICartService, CartService>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddSingleton<FlowerShop.Events.IEventBus, FlowerShop.Events.InMemoryEventBus>();

builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();

builder.Services.AddTransient<FlowerShop.Events.IEventHandler<FlowerShop.Events.FlowerCreatedEvent>, NotificationService>();
builder.Services.AddTransient<FlowerShop.Events.IEventHandler<FlowerShop.Events.FlowerUpdatedEvent>, NotificationService>();
builder.Services.AddTransient<FlowerShop.Events.IEventHandler<FlowerShop.Events.FlowerDeletedEvent>, NotificationService>();

builder.Services.AddSingleton<FlowerShop.Export.DataExporter<FlowerShop.Models.FlowerExportDto>, FlowerShop.Export.JsonExporter<FlowerShop.Models.FlowerExportDto>>();
builder.Services.AddSingleton<FlowerShop.Export.DataExporter<FlowerShop.Models.FlowerExportDto>, FlowerShop.Export.XmlExporter<FlowerShop.Models.FlowerExportDto>>();
builder.Services.AddSingleton<FlowerShop.Export.DataExporter<FlowerShop.Models.FlowerExportDto>, FlowerShop.Export.CsvExporter<FlowerShop.Models.FlowerExportDto>>();

builder.Services.AddSingleton<FlowerShop.Export.ExportStrategyFactory>();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
    });
builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ApiCorsPolicy", policy =>
    {
        policy.SetIsOriginAllowed(origin => true)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

builder.Services.AddSignalR();

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.Configure<RequestLocalizationOptions>(options => {
    var supported = new[] { new System.Globalization.CultureInfo("en"), new System.Globalization.CultureInfo("ro") };
    options.DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("en");
    options.SupportedCultures = supported;
    options.SupportedUICultures = supported;
    options.RequestCultureProviders.Insert(0, new Microsoft.AspNetCore.Localization.CookieRequestCultureProvider());
});

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

using (var scope = app.Services.CreateScope())
{
    var eventBus = app.Services.GetRequiredService<FlowerShop.Events.IEventBus>();
    var createdHandler = scope.ServiceProvider.GetRequiredService<FlowerShop.Events.IEventHandler<FlowerShop.Events.FlowerCreatedEvent>>();
    var updatedHandler = scope.ServiceProvider.GetRequiredService<FlowerShop.Events.IEventHandler<FlowerShop.Events.FlowerUpdatedEvent>>();
    var deletedHandler = scope.ServiceProvider.GetRequiredService<FlowerShop.Events.IEventHandler<FlowerShop.Events.FlowerDeletedEvent>>();

    eventBus.Subscribe(createdHandler);
    eventBus.Subscribe(updatedHandler);
    eventBus.Subscribe(deletedHandler);
}

app.UseStaticFiles();
app.UseRouting();

app.UseCors("ApiCorsPolicy");
var locOptions = app.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<RequestLocalizationOptions>>().Value;
app.UseRequestLocalization(locOptions);
app.UseSession();
app.UseMiddleware<SessionAuthMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapHub<ChatHub>("/hubs/chat");

app.MapGet("/client", async context =>
{
    context.Response.Redirect("/client/index.html");
    await Task.CompletedTask;
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Flowers}/{action=Index}/{id?}");

app.Run();
