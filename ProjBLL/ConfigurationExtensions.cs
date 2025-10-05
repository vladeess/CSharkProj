using Microsoft.Extensions.DependencyInjection;

using ProjDAL;
using ProjBLL.DTO;
using ProjBLL.Services;
using ProjBLL.Profiles;
using ProjBLL.Interfaces;

namespace ProjBLL
{
    public static class ConfigurationExtensions
    {
        public static void ConfigureBLL(this IServiceCollection services, string connection)
        {

            services.ConfigureDAL(connection);

            services.AddAutoMapper(
                typeof(UserProfile),
                typeof(GroupProfile),
                typeof(SubjectProfile),
                typeof(ScheduleProfile),
                typeof(ClassroomProfile),
                typeof(ClsProfile),
                typeof(SubjectClsProfile)
                );
          
            services.AddTransient<IService<UserDTO>, UserService>();
            services.AddTransient<IService<GroupDTO>, GroupService>();
            services.AddTransient<IService<SubjectDTO>, SubjectService>();
            services.AddTransient<IService<ScheduleDTO>, ScheduleService>();
            services.AddTransient<IService<ClassroomDTO>, ClassroomService>();
            services.AddTransient<IService<ClsDTO>, ClsService>();
            services.AddTransient<IService<SubjectClsDTO>, SubjectClsService>();
        }
    }
}
