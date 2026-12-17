using ilyaeykov_kt_41_23.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ilyaeykov_kt_41_23.ServiceExtensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddDatabaseServices(this IServiceCollection services)
    {
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IGroupService, GroupService>();
        services.AddScoped<IDisciplineService, DisciplineService>();
        services.AddScoped<IGradeService, GradeService>();
        return services;
    }
}
