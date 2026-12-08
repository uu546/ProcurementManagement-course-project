using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcurementManagementWeb.Domain.Entities;

namespace ProcurementManagementWeb.Infrastructure.Data.Configurations;

/// <summary>
/// Класс конфигурации сущности позиции заявки на закупку.
/// </summary>
public class PurchaseRequestItemEntityConfiguration : IEntityTypeConfiguration<PurchaseRequestItemEntity>
{
    public void Configure(EntityTypeBuilder<PurchaseRequestItemEntity> entity)
    {
        entity.ToTable("purchase_request_items", "procurement",
            tb => tb.HasComment("Таблица позиций заявок на закупку."));

        entity.Property(e => e.Id)
            .HasColumnName("id")
            .HasComment("PK.")
            .IsRequired();

        entity.Property(e => e.PurchaseRequestId)
            .HasColumnName("purchase_request_id")
            .HasComment("Id заявки.")
            .IsRequired();

        entity.Property(e => e.ProductId)
            .HasColumnName("product_id")
            .HasComment("Id товара каталога.")
            .IsRequired();

        entity.Property(e => e.Quantity)
            .HasColumnName("quantity")
            .HasComment("Количество товара в заявке.")
            .IsRequired();

        entity.Property(e => e.ProductUnitPrice)
            .HasColumnName("product_unit_price")
            .HasColumnType("decimal(18,2)")
            .HasComment("Цена единицы товара на момент создания заявки.")
            .IsRequired();

        entity.HasOne(e => e.ProductEntity)
            .WithMany()
            .HasForeignKey(e => e.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.PurchaseRequestEntity)
            .WithMany(p => p.PurchaseRequestItemEntities)
            .HasForeignKey(e => e.PurchaseRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.PurchaseRequestId, e.ProductId })
            .IsUnique()
            .HasDatabaseName("ix_purchase_request_items_request_product");
    }
}
