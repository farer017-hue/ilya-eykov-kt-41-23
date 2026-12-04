using ilyaeykov_kt_41_23.Database.Helpers;
using ilyaeykov_kt_41_23.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ilyaeykov_kt_41_23.Database.Configurations;

public class GradeConfiguration : IEntityTypeConfiguration<Grade>
{
    public const string TableName = "cd_grade";

    public void Configure(EntityTypeBuilder<Grade> builder)
    {
        builder.ToTable(TableName);
        builder.HasKey(p => p.GradeId).HasName("pk_cd_grade");

        builder.Property(p => p.GradeId)
            .HasColumnName("grade_id").HasColumnType(ColumnType.Int)
            .IsRequired().ValueGeneratedOnAdd()
            .HasComment("Идентификатор оценки");

        builder.Property(p => p.StudentId)
            .HasColumnName("student_id").HasColumnType(ColumnType.Int)
            .IsRequired()
            .HasComment("Идентификатор студента");

        builder.Property(p => p.DisciplineId)
            .HasColumnName("discipline_id").HasColumnType(ColumnType.Int)
            .IsRequired()
            .HasComment("Идентификатор дисциплины");

        builder.Property(p => p.Value)
            .HasColumnName("c_grade_value").HasColumnType(ColumnType.Int)
            .IsRequired()
            .HasComment("Значение оценки");

        builder.Property(p => p.Year)
            .HasColumnName("c_grade_year").HasColumnType(ColumnType.Int)
            .IsRequired()
            .HasComment("Год получения оценки");

        builder.HasOne(p => p.Student)
            .WithMany(p => p.Grades)
            .HasForeignKey(p => p.StudentId)
            .HasConstraintName("fk_cd_grade_cd_student")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.StudentId).HasDatabaseName("ix_cd_grade_student_id");

        builder.HasOne(p => p.Discipline)
            .WithMany(p => p.Grades)
            .HasForeignKey(p => p.DisciplineId)
            .HasConstraintName("fk_cd_grade_cd_discipline")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.DisciplineId).HasDatabaseName("ix_cd_grade_discipline_id");
    }
}
