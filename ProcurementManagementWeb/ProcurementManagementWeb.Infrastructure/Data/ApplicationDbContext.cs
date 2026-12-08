using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProcurementManagementWeb.Domain.Entities;
using ProcurementManagementWeb.Infrastructure.Identity;

namespace ProcurementManagementWeb.Infrastructure.Data;

/// <summary>
/// Класс контекста Ef Core.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
{

    /// <summary>
    /// Конструктор контекста Ef Core.
    /// </summary>
    /// <param name="options">Параметры контекста.</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Таблица товаров.
    /// </summary>
    public DbSet<ProductEntity> Products { get; set; }

    /// <summary>
    /// Таблица отделов.
    /// </summary>
    public DbSet<DepartmentEntity> Departments { get; set; }

    /// <summary>
    /// Таблица заявок на закупку.
    /// </summary>
    public DbSet<PurchaseRequestEntity> PurchaseRequests { get; set; }

    /// <summary>
    /// Таблица позиций заявок на закупку.
    /// </summary>
    public DbSet<PurchaseRequestItemEntity> PurchaseRequestItems { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        builder.Entity<IdentityRole<int>>().ToTable("AspNetRoles", "identity");
        builder.Entity<IdentityUserRole<int>>().ToTable("AspNetUserRoles", "identity");
        builder.Entity<IdentityUserClaim<int>>().ToTable("AspNetUserClaims", "identity");
        builder.Entity<IdentityRoleClaim<int>>().ToTable("AspNetRoleClaims", "identity");
        builder.Entity<IdentityUserLogin<int>>().ToTable("AspNetUserLogins", "identity");
        builder.Entity<IdentityUserToken<int>>().ToTable("AspNetUserTokens", "identity");
    }
}