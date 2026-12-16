using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcurementManagementWeb.Domain.Entities;
using ProcurementManagementWeb.Infrastructure.Identity;

namespace ProcurementManagementWeb.Infrastructure.Data.Configurations;

/// <summary>
/// Класс конфигурации сущности заявки на закупку.
/// </summary>
public class PurchaseRequestEntityConfiguration : IEntityTypeConfiguration<PurchaseRequestEntity>
{
    public void Configure(EntityTypeBuilder<PurchaseRequestEntity> entity)
    {
        entity.ToTable("purchase_requests", "procurement",
            tb => tb.HasComment("Таблица заявок на закупку."));

        entity.Property(e => e.Id)
            .HasColumnName("id")
            .HasComment("PK.")
            .IsRequired();

        entity.Property(e => e.CreatorDepartmentId)
            .HasColumnName("creator_department_id")
            .HasComment("Id отдела создателя заявки. Определяет маршрут согласования.")
            .IsRequired();

        entity.Property(e => e.CreatedBy)
            .HasColumnName("created_by")
            .HasComment("Id пользователя-создателя.")
            .IsRequired();

        entity.Property(e => e.CreatorFullName)
       .HasColumnName("creator_full_name")
       .HasComment("ФИО создателя заявки.")
       .IsRequired();

        entity.Property(e => e.Status)
            .HasColumnName("status")
            .HasMaxLength(20)
            .HasConversion<string>()
            .HasComment("Статус согласования заявки.")
            .IsRequired();

        entity.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()")
            .HasComment("Дата и время создания заявки.")
            .IsRequired();

        entity.Property(e => e.DecidedBy)
            .HasColumnName("decided_by")
            .HasComment("Id менеджера, принявшего решение. Null, пока заявка не рассмотрена.");

        entity.Property(e => e.DecidedFullName)
            .HasColumnName("decided_full_name")
            .HasComment("ФИО менеджера, принявшего решение.")
            .IsRequired(false);

        entity.Property(e => e.DecidedAt)
            .HasColumnName("decided_at")
            .HasColumnType("timestamp with time zone")
            .HasComment("Дата и время решения по заявке.");

        entity.Property(e => e.DecisionComment)
            .HasColumnName("decision_comment")
            .HasMaxLength(500)
            .HasComment("Комментарий менеджера при отклонении. Null при согласовании.");

        entity.HasOne(e => e.DepartmentEntity)
            .WithMany()
            .HasForeignKey(e => e.CreatorDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(e => e.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(e => e.DecidedBy)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.CreatorDepartmentId, e.Status })
            .HasDatabaseName("ix_purchase_requests_department_status");
    }
}