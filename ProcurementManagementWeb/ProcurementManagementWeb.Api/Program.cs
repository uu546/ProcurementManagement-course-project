using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi.Models;
using ProcurementManagementWeb.Api.Middleware;
using ProcurementManagementWeb.Application;
using ProcurementManagementWeb.Infrastructure;
using ProcurementManagementWeb.Infrastructure.Data;
using ProcurementManagementWeb.Infrastructure.Data.Seeders;
using ProcurementManagementWeb.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices()
    .AddInfrastructureServices(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularClient", policy =>
    {
        string[] origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()!;

        policy.WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ProcurementManagementWeb",
        Version = "v1"
    });
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Введите JWT токен",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
              new OpenApiSecurityScheme
              {
                  Reference = new OpenApiReference
                  {
                      Type = ReferenceType.SecurityScheme,
                      Id = "Bearer"
                  }
              },
              new string[] { }
        }
    });
});

builder.Services.AddControllers();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

string imagesPath = builder.Configuration["Images:PhysicalPath"]!;
string imagesRoot = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", imagesPath));

Directory.CreateDirectory(imagesRoot);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imagesRoot),
    RequestPath = "/images"
});

app.UseCors("AngularClient");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .AllowAnonymous();

using (IServiceScope scope = app.Services.CreateScope())
{
    ApplicationDbContext db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    RoleManager<IdentityRole<int>> roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<
        int>>>();
    UserManager<ApplicationUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<
        ApplicationUser>>();

    await app.Services.ApplyMigrateAsync(db);
    await app.Services.SeedRoleAsync(roleManager);
    await app.Services.SeedDepartmentAsync(db);
    await app.Services.SeedProductAsync(db);
    await app.Services.SeedManagerAsync(db, userManager);
    await app.Services.SeedEmployeeAsync(db, userManager);
    await app.Services.SeedPurchaseRequestAsync(db, userManager);
}

app.Run();

public partial class Program { }