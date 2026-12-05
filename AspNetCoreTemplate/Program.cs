using AspNetCoreTemplate.Application.Extensions;
using AspNetCoreTemplate.Authorization.Extensions;
using AspNetCoreTemplate.Components.Account;
using AspNetCoreTemplate.Domain.Authorization.Roles;
using AspNetCoreTemplate.Domain.Authorization.Users;
using AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore;
using AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore.Extensions;
using AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore.Seed;
using AspNetCoreTemplate.Host.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------
// Blazor
// --------------------------------------------------



// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, 
    IdentityRevalidatingAuthenticationStateProvider>();

// --------------------------------------------------
// Cache
// --------------------------------------------------

builder.Services.AddHybridCache();

// --------------------------------------------------
// Authentication
// --------------------------------------------------

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();


// --------------------------------------------------
// Database
// --------------------------------------------------

var connectionString = 
    builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found.");
builder.Services.AddAspNetCoreTemplateEntityFrameworkCore(connectionString);

builder.Services
    .AddAspNetCoreTemplateApplication();

builder.Services
    .AddAspNetCoreTemplateAuthorization();

// ASP.NET Core infrastructure
builder.Services.AddHttpContextAccessor();

//builder.Services.AddDbContext<AspNetCoreTemplateDbContext>((sp, options) =>
//{
//    options.UseSqlServer(connectionString);

//    options.AddInterceptors(
//        sp.GetRequiredService<AuditingSaveChangesInterceptor>());
//});


// --------------------------------------------------
// Identity
// --------------------------------------------------


builder.Services
    .AddIdentityCore<User>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;

        options.Stores.SchemaVersion =
            IdentitySchemaVersions.Version3;
    })
    .AddRoles<Role>()
    .AddEntityFrameworkStores<AspNetCoreTemplateDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<
    IEmailSender<User>,
    IdentityNoOpEmailSender>();




// --------------------------------------------------
// Development
// --------------------------------------------------

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

//---------------------------------------------------
// Swagger
//---------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --------------------------------------------------
// Build
// --------------------------------------------------

var app = builder.Build();

await app.Services.SeedDatabaseAsync();


// --------------------------------------------------
// HTTP Pipeline
// --------------------------------------------------

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
// --------------------------------------------------
// Identity endpoints
// --------------------------------------------------
app.MapAdditionalIdentityEndpoints();

app.Run();
