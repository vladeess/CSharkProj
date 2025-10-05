using Microsoft.Extensions.DependencyInjection;

using ProjDAL.Entities;
using ProjDAL.Repositories;
using ProjDAL.Interfaces;

namespace ProjDAL
{
    public static class ConfigurationExtensions
    {
        public static void ConfigureDAL(this IServiceCollection services, string connection)
        {
            // Scoped - сервис создаются единожды для каждого запроса.
            services.AddScoped<IRepository<User>, UserRepository>();
            services.AddScoped<IRepository<Classroom>, ClassroomRepository>();
            services.AddScoped<IRepository<Group>, GroupRepository>();
            services.AddScoped<IRepository<Subject>, SubjectRepository>();
            services.AddScoped<IRepository<Schedule>, ScheduleRepository>();
            services.AddScoped<IRepository<Cls>, ClsRepository>();
            services.AddScoped<IRepository<SubjectCls>, SubjectClsRepository>();
        }
    }
}