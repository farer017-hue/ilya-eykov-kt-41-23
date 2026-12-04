using ilyaeykov_kt_41_23.Database.Helpers;
using ilyaeykov_kt_41_23.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ilyaeykov_kt_41_23.Database.Configurations;

public class GroupConfiguration : IEntityTypeConfiguration<Group>
{
    public const string TableName = "cd_group";

    public void Configure(EntityTypeBuilder<Group> builder)
    {
        builder.ToTable(TableName);
        builder.HasKey(p => p.GroupId).HasName("pk_cd_group");

        builder.Property(p => p.GroupId)
            .HasColumnName("group_id").HasColumnType(ColumnType.Int)
            .IsRequired().ValueGeneratedOnAdd()
            .HasComment("Идентификатор группы");

        builder.Property(p => p.GroupName)
            .HasColumnName("c_group_name").HasColumnType(ColumnType.String)
            .IsRequired().HasMaxLength(100)
            .HasComment("Название академической группы");

        builder.Property(p => p.Specialty)
            .HasColumnName("c_group_specialty").HasColumnType(ColumnType.String)
            .IsRequired().HasMaxLength(100)
            .HasComment("Специальность");

        builder.Property(p => p.Year)
            .HasColumnName("c_group_year").HasColumnType(ColumnType.Int)
            .IsRequired()
            .HasComment("Год поступления");

        builder.Property(p => p.IsDeleted)
            .HasColumnName("c_group_isdeleted").HasColumnType(ColumnType.Bool)
            .IsRequired()
            .HasComment("Признак удаления группы");
    }
}
