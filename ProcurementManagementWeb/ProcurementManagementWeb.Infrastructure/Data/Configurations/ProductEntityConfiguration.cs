using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcurementManagementWeb.Domain.Entities;

namespace ProcurementManagementWeb.Infrastructure.Data.Configurations;

/// <summary>
/// Класс конфигурации сущности товара.
/// </summary>
public class ProductEntityConfiguration : IEntityTypeConfiguration<ProductEntity>
{
    public void Configure(EntityTypeBuilder<ProductEntity> entity)
    {
        entity.ToTable("products", "catalog",
            tb => tb.HasComment("Таблица товаров."));

        entity.Property(e => e.Id)
            .HasColumnName("id")
            .HasComment("PK.")
            .IsRequired();

        entity.Property(e => e.Code)
            .HasColumnName("code")
            .HasMaxLength(20)
            .HasComment("Код товара. Неизменяемый, по нему связывается история закупок для ML.")
            .IsRequired();

        entity.Property(e => e.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .HasComment("Наименование товара.")
            .IsRequired();

        entity.Property(e => e.Price)
            .HasColumnName("price")
            .HasColumnType("decimal(18,2)")
            .HasComment("Текущая цена товара в рублях.")
            .IsRequired();

        entity.Property(e => e.ImageUrl)
            .HasColumnName("image_url")
            .HasMaxLength(500)
            .HasComment("Относительный URL изображения товара. Null, если изображения нет.");

        entity.HasIndex(e => e.Code)
            .IsUnique()
            .HasDatabaseName("ix_products_code");
    }
}