using ilyaeykov_kt_41_23.Database.Helpers;
using ilyaeykov_kt_41_23.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ilyaeykov_kt_41_23.Database.Configurations;

public class DisciplineConfiguration : IEntityTypeConfiguration<Discipline>
{
    public const string TableName = "cd_discipline";

    public void Configure(EntityTypeBuilder<Discipline> builder)
    {
        builder.ToTable(TableName);
        builder.HasKey(p => p.DisciplineId).HasName("pk_cd_discipline");

        builder.Property(p => p.DisciplineId)
            .HasColumnName("discipline_id").HasColumnType(ColumnType.Int)
            .IsRequired().ValueGeneratedOnAdd()
            .HasComment("Идентификатор дисциплины");

        builder.Property(p => p.DisciplineName)
            .HasColumnName("c_discipline_name").HasColumnType(ColumnType.String)
            .IsRequired().HasMaxLength(100)
            .HasComment("Название дисциплины");

        builder.Property(p => p.IsHumanitarian)
            .HasColumnName("c_discipline_ishumanitarian").HasColumnType(ColumnType.Bool)
            .IsRequired()
            .HasComment("Признак гуманитарной дисциплины");

        builder.Property(p => p.IsTechnical)
            .HasColumnName("c_discipline_istechnical").HasColumnType(ColumnType.Bool)
            .IsRequired()
            .HasComment("Признак технической дисциплины");

        builder.Property(p => p.IsDeleted)
            .HasColumnName("c_discipline_isdeleted").HasColumnType(ColumnType.Bool)
            .IsRequired()
            .HasComment("Признак удаления дисциплины");
    }
}
