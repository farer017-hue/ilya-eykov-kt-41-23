using ilyaeykov_kt_41_23.Filters.StudentFilters;
using ilyaeykov_kt_41_23.Requests;
using ilyaeykov_kt_41_23.Database;
using ilyaeykov_kt_41_23.Interfaces;
using ilyaeykov_kt_41_23.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ilyaeykov_kt_41_23.Tests.IntegrationTests;

public class StudentServiceIntegrationTests
{
    [Fact]
    public async Task GetStudentsByGroupAsync_СтудентыДвухГрупп_ВозвращаетСтудентовВыбраннойГруппы()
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
        await context.SaveChangesAsync(cancellationToken);
        var service = new StudentService(context);

        // Act
        var students = await service.GetStudentsByGroupAsync(
            new StudentGroupFilter { GroupName = "КТ-41-23" }, cancellationToken);

        // Assert
        Assert.Equal(2, students.Length);
        Assert.Equal(new[] { 11, 12 }, students.Select(student => student.StudentId).OrderBy(id => id));
    }

    [Fact]
    public async Task GetStudentsByGroupAsync_ФильтрАктивныхСтудентов_ИсключаетУдалённыхСтудентов()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var options = new DbContextOptionsBuilder<StudentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        await using var context = new StudentDbContext(options);
        context.Groups.Add(new Group { GroupId = 1, GroupName = "КТ-41-23", Specialty = "Информатика", Year = 2023 });
        context.Students.AddRange(
            new Student { StudentId = 11, GroupId = 1, FirstName = "Анна", LastName = "Орлова" },
            new Student { StudentId = 12, GroupId = 1, FirstName = "Иван", LastName = "Волков", IsDeleted = true });
        await context.SaveChangesAsync(cancellationToken);
        var service = new StudentService(context);

        // Act
        var students = await service.GetStudentsByGroupAsync(
            new StudentGroupFilter { GroupName = "КТ-41-23", IsDeleted = false }, cancellationToken);

        // Assert
        Assert.Equal(11, Assert.Single(students).StudentId);
    }

    [Fact]
    public async Task AddStudentAsync_СуществующаяАктивнаяГруппа_СохраняетСтудента()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var options = new DbContextOptionsBuilder<StudentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        await using var context = new StudentDbContext(options);
        context.Groups.Add(new Group { GroupId = 1, GroupName = "КТ-41-23", Specialty = "Информатика", Year = 2023 });
        await context.SaveChangesAsync(cancellationToken);
        var service = new StudentService(context);
        var request = new StudentWriteRequest
        {
            GroupId = 1,
            FirstName = "Анна",
            LastName = "Орлова",
            MiddleName = "Игоревна"
        };

        // Act
        var (result, studentId) = await service.AddStudentAsync(request, cancellationToken);

        // Assert
        Assert.Equal(StudentWriteResult.Success, result);
        Assert.True(studentId > 0);
        await using var verification = new StudentDbContext(options);
        var saved = Assert.Single(await verification.Students.ToArrayAsync(cancellationToken));
        Assert.Equal(studentId, saved.StudentId);
        Assert.Equal(1, saved.GroupId);
        Assert.Equal("Анна", saved.FirstName);
        Assert.Equal("Орлова", saved.LastName);
        Assert.Equal("Игоревна", saved.MiddleName);
        Assert.False(saved.IsDeleted);
    }
}
