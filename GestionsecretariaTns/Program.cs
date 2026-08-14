using GestionsecretariaTns.Components;
using GestionsecretariaTns.Data;
using GestionsecretariaTns.Services;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Razor Components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// MudBlazor
builder.Services.AddMudServices();

// DbContext Factory (recommandé pour Blazor Server)
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Pour les services qui utilisent encore ApplicationDbContext
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IDbContextFactory<ApplicationDbContext>>()
      .CreateDbContext());

// TimeProvider
builder.Services.AddSingleton(TimeProvider.System);

// Services
builder.Services.AddScoped<LoginService>();
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<UserSessionService>();
builder.Services.AddScoped<ServiceService>();
builder.Services.AddScoped<DetteService>();
builder.Services.AddScoped<PaiementDetteService>();
builder.Services.AddScoped<DepenseService>();
// Gushiraho NotificationService ngo iboneke mu mapaji yose
builder.Services.AddScoped<NotificationService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();