using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcurementManagementWeb.Domain.Entities;

namespace ProcurementManagementWeb.Infrastructure.Data.Configurations;

/// <summary>
/// Класс конфигурации сущности отдела.
/// </summary>
public class DepartmentEntityConfiguration : IEntityTypeConfiguration<DepartmentEntity>
{
    public void Configure(EntityTypeBuilder<DepartmentEntity> entity)
    {
        entity.ToTable("departments", "catalog",
            tb => tb.HasComment("Таблица отделов."));

        entity.Property(e => e.Id)
            .HasColumnName("id")
            .HasComment("PK.")
            .IsRequired();

        entity.Property(e => e.Code)
            .HasColumnName("code")
            .HasMaxLength(20)
            .HasComment("Код отдела. Неизменяемый, по нему связывается история закупок для ML.")
            .IsRequired();

        entity.Property(e => e.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .HasComment("Наименование отдела.")
            .IsRequired();

        entity.HasIndex(e => e.Code)
            .IsUnique()
            .HasDatabaseName("ix_departments_code");
    }
}