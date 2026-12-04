using ilyaeykov_kt_41_23.Database.Helpers;
using ilyaeykov_kt_41_23.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ilyaeykov_kt_41_23.Database.Configurations;

public class CreditConfiguration : IEntityTypeConfiguration<Credit>
{
    public const string TableName = "cd_credit";

    public void Configure(EntityTypeBuilder<Credit> builder)
    {
        builder.ToTable(TableName);
        builder.HasKey(p => p.CreditId).HasName("pk_cd_credit");

        builder.Property(p => p.CreditId)
            .HasColumnName("credit_id").HasColumnType(ColumnType.Int)
            .IsRequired().ValueGeneratedOnAdd()
            .HasComment("Идентификатор зачёта");

        builder.Property(p => p.StudentId)
            .HasColumnName("student_id").HasColumnType(ColumnType.Int)
            .IsRequired()
            .HasComment("Идентификатор студента");

        builder.Property(p => p.DisciplineId)
            .HasColumnName("discipline_id").HasColumnType(ColumnType.Int)
            .IsRequired()
            .HasComment("Идентификатор дисциплины");

        builder.Property(p => p.IsPassed)
            .HasColumnName("c_credit_ispassed").HasColumnType(ColumnType.Bool)
            .IsRequired()
            .HasComment("Признак сдачи зачёта");

        builder.Property(p => p.Year)
            .HasColumnName("c_credit_year").HasColumnType(ColumnType.Int)
            .IsRequired()
            .HasComment("Год получения зачёта");

        builder.HasOne(p => p.Student)
            .WithMany(p => p.Credits)
            .HasForeignKey(p => p.StudentId)
            .HasConstraintName("fk_cd_credit_cd_student")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.StudentId).HasDatabaseName("ix_cd_credit_student_id");

        builder.HasOne(p => p.Discipline)
            .WithMany(p => p.Credits)
            .HasForeignKey(p => p.DisciplineId)
            .HasConstraintName("fk_cd_credit_cd_discipline")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.DisciplineId).HasDatabaseName("ix_cd_credit_discipline_id");
    }
}
