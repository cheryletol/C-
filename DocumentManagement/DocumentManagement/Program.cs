using DocumentManagement.Components;
using DocumentManagement.Features.Data;
using DocumentManagement.Features.Helpers;
using DocumentManagement.Features.Repositories.Implementations;
using DocumentManagement.Features.Repositories.Interfaces;
using DocumentManagement.Features.Services.Implementations;
using DocumentManagement.Features.Services.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add MudBlazor services
builder.Services.AddMudServices();


// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DocumentManagement"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DocumentManagement"))
        ));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<IDocumentTypeRepository, DocumentTypeRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<AuthStateProvider>();   
builder.Services.AddScoped<AuthenticationStateProvider>( sp =>
sp.GetRequiredService<AuthStateProvider>());

builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
   
        options.LoginPath = "/login";
        
    });

builder.Services.AddAuthorizationCore();
builder.Services.AddAuthorization();
{
    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error", createScopeForErrors: true);
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }
    app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

    app.UseHttpsRedirection();

    app.UseAuthentication();
    app.UseAuthorization(); 


    app.UseAntiforgery();

    app.MapStaticAssets();
    app.MapRazorComponents<App>()
        .AddInteractiveServerRenderMode();

    app.Run();
}
