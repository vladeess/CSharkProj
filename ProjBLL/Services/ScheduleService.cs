using ProjBLL.DTO;
using ProjBLL.Interfaces;
using ProjDAL.Repositories;
using ProjDAL.Entities;
using AutoMapper;
using ProjDAL.Classes;

namespace ProjBLL.Services
{
    public class ScheduleService(IMapper mapper) : IScheduleService
    {
        private readonly ScheduleRepository scheduleRepository = new ();
       
        private readonly IMapper mapper = mapper;

        public void Add(ScheduleDTO item)
        {
            Schedule schedule = mapper.Map<Schedule>(item); 
            scheduleRepository.Create(schedule); 
        }

        public void DeleteByKey(string key)
        {
            var list = new List<Schedule>(scheduleRepository.GetAll());
            var schedule = list.FindAll(e => e.Group.Equals(key)).First();
            scheduleRepository.Delete(schedule);
        }

        public ScheduleDTO? FindByKey(string key)
        {
            var list = scheduleRepository.GetAll();
            ScheduleDTO? scheduleDTO = null;
            var schedules = list.Select(mapper.Map<Schedule, ScheduleDTO>).Where(e => e.Group.Equals(key)).ToList();
            if (schedules.Count > 0)
            {
                scheduleDTO = schedules.First();
            }
            return scheduleDTO;
        }

        public List<ScheduleDTO> GetAll()
            => [.. scheduleRepository.GetAll().Select(mapper.Map<Schedule, ScheduleDTO>)];
            
        public void Update(ScheduleDTO item)
        {
            Schedule schedule = mapper.Map<Schedule>(item);
            scheduleRepository.Update(schedule);
        }

        public List<ScheduleTable> GetTable()
        {
            List<ScheduleTable> table = [];
            GetAll().ForEach(schedule => 
                schedule.SubjectClasses.ForEach(cls => 
                    cls.Classes.ForEach(e => table.Add(new ScheduleTable()
            {
                Group = schedule.Group,
                Subject = cls.Subject,
                Hours = cls.Hours,
                Type = e.Type,
                Day = e.Day,
                Time = e.Time,
                Classroom = e.Classroom
            }))));
            return table;
        }
    }
}