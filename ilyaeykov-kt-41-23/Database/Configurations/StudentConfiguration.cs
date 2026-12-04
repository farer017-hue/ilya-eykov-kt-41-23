using ilyaeykov_kt_41_23.Database.Helpers;
using ilyaeykov_kt_41_23.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ilyaeykov_kt_41_23.Database.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public const string TableName = "cd_student";

    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable(TableName);
        builder.HasKey(p => p.StudentId).HasName("pk_cd_student");

        builder.Property(p => p.StudentId)
            .HasColumnName("student_id").HasColumnType(ColumnType.Int)
            .IsRequired().ValueGeneratedOnAdd()
            .HasComment("Идентификатор студента");

        builder.Property(p => p.FirstName)
            .HasColumnName("c_student_firstname").HasColumnType(ColumnType.String)
            .IsRequired().HasMaxLength(100)
            .HasComment("Имя студента");

        builder.Property(p => p.LastName)
            .HasColumnName("c_student_lastname").HasColumnType(ColumnType.String)
            .IsRequired().HasMaxLength(100)
            .HasComment("Фамилия студента");

        builder.Property(p => p.MiddleName)
            .HasColumnName("c_student_middlename").HasColumnType(ColumnType.String)
            .IsRequired().HasMaxLength(100)
            .HasComment("Отчество студента");

        builder.Property(p => p.GroupId)
            .HasColumnName("group_id").HasColumnType(ColumnType.Int)
            .IsRequired()
            .HasComment("Идентификатор академической группы");

        builder.Property(p => p.IsDeleted)
            .HasColumnName("c_student_isdeleted").HasColumnType(ColumnType.Bool)
            .IsRequired()
            .HasComment("Признак удаления студента");

        builder.HasOne(p => p.Group)
            .WithMany(p => p.Students)
            .HasForeignKey(p => p.GroupId)
            .HasConstraintName("fk_cd_student_cd_group")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.GroupId).HasDatabaseName("ix_cd_student_group_id");

        builder.Navigation(p => p.Group).AutoInclude();
    }
}
