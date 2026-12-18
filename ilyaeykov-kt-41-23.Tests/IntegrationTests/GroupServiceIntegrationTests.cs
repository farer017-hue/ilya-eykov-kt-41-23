using ilyaeykov_kt_41_23.Filters.GroupFilters;
using ilyaeykov_kt_41_23.Database;
using ilyaeykov_kt_41_23.Interfaces;
using ilyaeykov_kt_41_23.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ilyaeykov_kt_41_23.Tests.IntegrationTests;

public class GroupServiceIntegrationTests
{
    [Fact]
    public async Task GetGroupsAsync_СпециальностьГодИСтатус_ВозвращаетСовпадающуюГруппу()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var options = new DbContextOptionsBuilder<StudentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        await using var context = new StudentDbContext(options);
        context.Groups.AddRange(
            new Group { GroupId = 1, GroupName = "КТ-41-23", Specialty = "Информатика", Year = 2023 },
            new Group { GroupId = 2, GroupName = "КТ-42-23", Specialty = "Математика", Year = 2023 },
            new Group { GroupId = 3, GroupName = "КТ-41-24", Specialty = "Информатика", Year = 2024 },
            new Group { GroupId = 4, GroupName = "КТ-43-23", Specialty = "Информатика", Year = 2023, IsDeleted = true });
        await context.SaveChangesAsync(cancellationToken);
        var service = new GroupService(context);
        var filter = new GroupFilter { Specialty = "Информатика", Year = 2023, IsDeleted = false };

        // Act
        var groups = await service.GetGroupsAsync(filter, cancellationToken);

        // Assert
        Assert.Equal(1, Assert.Single(groups).GroupId);
    }

    [Fact]
    public async Task DeleteGroupAsync_ГруппаСоСтудентами_ПомечаетУдалённымиТолькоГруппуИЕёСтудентов()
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
        context.Disciplines.Add(new Discipline { DisciplineId = 1, DisciplineName = "Базы данных" });
        context.Grades.Add(new Grade { GradeId = 31, StudentId = 11, DisciplineId = 1, Value = 4, Year = 2026 });
        context.Credits.Add(new Credit { CreditId = 41, StudentId = 12, DisciplineId = 1, IsPassed = true, Year = 2026 });
        await context.SaveChangesAsync(cancellationToken);
        var service = new GroupService(context);

        // Act
        var result = await service.DeleteGroupAsync(1, cancellationToken);

        // Assert
        Assert.Equal(GroupWriteResult.Success, result);
        await using var verification = new StudentDbContext(options);
        var groups = await verification.Groups.OrderBy(group => group.GroupId).ToArrayAsync(cancellationToken);
        Assert.Equal(new[] { (1, true), (2, false) }, groups.Select(group => (group.GroupId, group.IsDeleted)));

        var students = await verification.Students.OrderBy(student => student.StudentId).ToArrayAsync(cancellationToken);
        Assert.Equal(new[] { (11, 1, true), (12, 1, true), (21, 2, false) },
            students.Select(student => (student.StudentId, student.GroupId, student.IsDeleted)));

        var grade = Assert.Single(await verification.Grades.ToArrayAsync(cancellationToken));
        Assert.Equal((31, 11, 1, 4, 2026), (grade.GradeId, grade.StudentId, grade.DisciplineId, grade.Value, grade.Year));
        var credit = Assert.Single(await verification.Credits.ToArrayAsync(cancellationToken));
        Assert.Equal((41, 12, 1, true, 2026),
            (credit.CreditId, credit.StudentId, credit.DisciplineId, credit.IsPassed, credit.Year));
    }
}
