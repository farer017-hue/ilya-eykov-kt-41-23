using ilyaeykov_kt_41_23.Filters.GradeFilters;
using ilyaeykov_kt_41_23.Database;
using ilyaeykov_kt_41_23.Interfaces;
using ilyaeykov_kt_41_23.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ilyaeykov_kt_41_23.Tests.IntegrationTests;

public class GradeServiceIntegrationTests
{
    [Fact]
    public async Task GetAverageByGroupAsync_ОценкиРазныхГруппИДисциплин_УсредняетТолькоПодходящие()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var options = new DbContextOptionsBuilder<StudentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        await using var context = new StudentDbContext(options);
        context.Groups.AddRange(
            new Group { GroupId = 1, GroupName = "КТ-41-23", Specialty = "Информатика", Year = 2023 },
            new Group { GroupId = 2, GroupName = "КТ-42-23", Specialty = "Информатика", Year = 2023 });
        context.Students.AddRange(
            new Student { StudentId = 11, GroupId = 1, FirstName = "Анна", LastName = "Орлова" },
            new Student { StudentId = 12, GroupId = 1, FirstName = "Иван", LastName = "Волков" },
            new Student { StudentId = 21, GroupId = 2, FirstName = "Мария", LastName = "Соколова" });
        context.Disciplines.AddRange(
            new Discipline { DisciplineId = 1, DisciplineName = "Базы данных" },
            new Discipline { DisciplineId = 2, DisciplineName = "Математика" });
        context.Grades.AddRange(
            new Grade { StudentId = 11, DisciplineId = 1, Value = 2, Year = 2026 },
            new Grade { StudentId = 12, DisciplineId = 1, Value = 4, Year = 2026 },
            new Grade { StudentId = 21, DisciplineId = 1, Value = 5, Year = 2026 },
            new Grade { StudentId = 11, DisciplineId = 2, Value = 5, Year = 2026 });
        await context.SaveChangesAsync(cancellationToken);
        var service = new GradeService(context);

        // Act
        var average = await service.GetAverageByGroupAsync(
            new GradeGroupFilter { GroupId = 1, DisciplineId = 1 }, cancellationToken);

        // Assert
        Assert.Equal<double?>(3.0, average);
    }

    [Fact]
    public async Task GetAverageByYearAsync_ОценкиРазныхЛет_УсредняетОценкиВыбранногоГода()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var options = new DbContextOptionsBuilder<StudentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        await using var context = new StudentDbContext(options);
        context.Groups.Add(new Group { GroupId = 1, GroupName = "КТ-41-23", Specialty = "Информатика", Year = 2023 });
        context.Students.Add(new Student { StudentId = 11, GroupId = 1, FirstName = "Анна", LastName = "Орлова" });
        context.Disciplines.Add(new Discipline { DisciplineId = 1, DisciplineName = "Базы данных" });
        context.Grades.AddRange(
            new Grade { StudentId = 11, DisciplineId = 1, Value = 3, Year = 2025 },
            new Grade { StudentId = 11, DisciplineId = 1, Value = 4, Year = 2025 },
            new Grade { StudentId = 11, DisciplineId = 1, Value = 5, Year = 2026 });
        await context.SaveChangesAsync(cancellationToken);
        var service = new GradeService(context);

        // Act
        var average = await service.GetAverageByYearAsync(new GradeYearFilter { Year = 2025 }, cancellationToken);

        // Assert
        Assert.Equal<double?>(3.5, average);
    }

    [Fact]
    public async Task GetAverageByYearAsync_ОценкиЕстьТолькоЗаДругойГод_ВозвращаетNull()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var options = new DbContextOptionsBuilder<StudentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        await using var context = new StudentDbContext(options);
        context.Groups.Add(new Group { GroupId = 1, GroupName = "КТ-41-23", Specialty = "Информатика", Year = 2023 });
        context.Students.Add(new Student { StudentId = 11, GroupId = 1, FirstName = "Анна", LastName = "Орлова" });
        context.Disciplines.Add(new Discipline { DisciplineId = 1, DisciplineName = "Базы данных" });
        context.Grades.Add(new Grade { StudentId = 11, DisciplineId = 1, Value = 5, Year = 2026 });
        await context.SaveChangesAsync(cancellationToken);
        var service = new GradeService(context);

        // Act
        var average = await service.GetAverageByYearAsync(new GradeYearFilter { Year = 2025 }, cancellationToken);

        // Assert
        Assert.Null(average);
    }
}
