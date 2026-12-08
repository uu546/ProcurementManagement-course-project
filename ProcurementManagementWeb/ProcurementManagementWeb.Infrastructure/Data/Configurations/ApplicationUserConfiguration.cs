using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcurementManagementWeb.Infrastructure.Identity;

namespace ProcurementManagementWeb.Infrastructure.Data.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> entity)
    {
        entity.ToTable("AspNetUsers", "identity",
            tb => tb.HasComment("Таблица пользователей системы."));

        entity.Property(u => u.FirstName)
            .HasColumnName("FirstName")
            .HasMaxLength(100)
            .HasComment("Имя пользователя.")
            .IsRequired();

        entity.Property(u => u.LastName)
             .HasColumnName("LastName")
             .HasMaxLength(100)
             .HasComment("Фамилия пользователя.")
             .IsRequired();

        entity.Property(u => u.LastName)
            .HasColumnName("LastName")
            .HasMaxLength(100)
            .HasComment("Фамилия пользователя.")
            .IsRequired();

        entity.Property(u => u.RefreshToken)
            .HasColumnName("RefreshToken")
            .HasColumnType("text")
            .HasComment("Токен обновления, для получения нового AccessToken.")
            .IsRequired(false);

        entity.Property(u => u.RefreshTokenExpiryTime)
            .HasColumnName("RefreshTokenExpiryTime")
            .HasColumnType("timestamp with time zone")
            .HasComment("Время истечения токена обновления.")
            .IsRequired(false);

        entity.Property(e => e.DepartmentId)
            .HasColumnName("DepartmentId")
            .HasComment("Id отдела к которому относится пользователь.")
            .IsRequired();

        entity.HasOne(u => u.DepartmentEntity)
            .WithMany()
            .HasForeignKey(u => u.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(u => u.DepartmentId)
            .HasDatabaseName("ix_AspNetUsers_DepartmentId");
    }
}