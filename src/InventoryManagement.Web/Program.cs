using InventoryManagement.Repositories;
using InventoryManagement.Repositories.Entities;
using InventoryManagement.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Auntenticação baseada em Coockies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/user/login";
        options.AccessDeniedPath = "/user/login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        options.SlidingExpiration = true;
        
    });

//middleware de localização
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { "pt-BR" };

    options.SetDefaultCulture(supportedCultures[0])
        .AddSupportedCultures(supportedCultures)
        .AddSupportedUICultures(supportedCultures);
});


builder.Configuration.AddEnvironmentVariables();

var connectionString = builder.Configuration.GetConnectionString("InventoryManagementConnectionString");

//Injeção das dependências
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ILocationService, LocationService>();
builder.Services.AddScoped<IPartnerService, PartnerService>();
builder.Services.AddScoped<ITransferService, TransferService>();

//Hash de senha para o UserService
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

//Inicialização das interfaces com a connectionString
builder.Services.AddScoped<IUserRepository, UserRepository>(u => new UserRepository(connectionString!));
builder.Services.AddScoped<IProductRepository, ProductRepository>(p => new ProductRepository(connectionString!));
builder.Services.AddScoped<ILocationRepository, LocationRepository>(l => new LocationRepository(connectionString!));
builder.Services.AddScoped<IPartnerRepository, PartnerRepository>(p => new PartnerRepository(connectionString!));
builder.Services.AddScoped<ITransferRepository, TransferRepository>(t => new TransferRepository(connectionString!));
var app = builder.Build();

app.UseExceptionHandler("/Error/Index");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error/Index");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseRequestLocalization();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
