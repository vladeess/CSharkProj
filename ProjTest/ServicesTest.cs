using AutoMapper;
using ProjBLL.Services;
using ProjBLL.Profiles;
using ProjBLL.DTO;
using ProjBLL.Interfaces;

namespace ProjTest
{
    public class ServicesTest
    {
        private IMapper mapper;
        private const string TEST_NAME = "TestName";
        private const string TEST_NAME_UPDATE = "TestNameUpdate";

        [SetUp]
        public void Setup()
        {
            mapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new ScheduleProfile());
                cfg.AddProfile(new GroupProfile());
                cfg.AddProfile(new SubjectProfile());
                cfg.AddProfile(new ClassroomProfile());
                cfg.AddProfile(new ClsProfile());
                cfg.AddProfile(new SubjectClsProfile());
                cfg.AddProfile(new UserProfile());
            }).CreateMapper();
        }

        [Test]
        public void ClassroomServiceTest()
        {
            var fileName = "classrooms.xml";
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var fileDB = Path.Combine(baseDirectory, fileName);
            Assert.That(Path.Exists(fileDB), Is.True, string.Format("File {0} not exists in directory: {1}", fileName, baseDirectory));
            var classroomService = new ClassroomService(mapper);
            Assert.That(classroomService, Is.Not.Null);
            var items = classroomService.GetAll();
            Assert.That(items, Is.Not.Null);
            classroomService.Add(new ClassroomDTO() { Name = TEST_NAME });
            var item = classroomService.FindByKey(TEST_NAME);
            Assert.That(item, Is.Not.Null);
            Assert.That(item.Name, Is.EqualTo(TEST_NAME));
            classroomService.DeleteByKey(TEST_NAME);
            item = classroomService.FindByKey(TEST_NAME);
            Assert.That(item, Is.Null);
        }
        [Test]
        public void ClsServiceTest()
        {
            var clsService = new ClsService(mapper);
            Assert.That(clsService, Is.Not.Null);
        }
        [Test]
        public void SubjectClsServiceTest()
        {
            var subjectClsService = new SubjectClsService(mapper);
            Assert.That(subjectClsService, Is.Not.Null);
        }

        [Test]
        public void GroupServiceTest()
        {
            var fileName = "groups.xml";
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var fileDB = Path.Combine(baseDirectory, fileName);
            Assert.That(Path.Exists(fileDB), Is.True, string.Format("File {0} not exists in directory: {1}", fileName, baseDirectory));
            var groupService = new GroupService(mapper);
            Assert.That(groupService, Is.Not.Null);
            var items = groupService.GetAll();
            Assert.That(items, Is.Not.Null);
            groupService.Add(new GroupDTO() { Name = TEST_NAME });
            var item = groupService.FindByKey(TEST_NAME);
            Assert.That(item, Is.Not.Null);
            Assert.That(item.Name, Is.EqualTo(TEST_NAME));
            groupService.DeleteByKey(TEST_NAME);
            item = groupService.FindByKey(TEST_NAME);
            Assert.That(item, Is.Null);
        }
        [Test]
        public void ScheduleServiceTest()
        {
            var fileName = "schedules.xml";
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var fileDB = Path.Combine(baseDirectory, fileName);
            Assert.That(Path.Exists(fileDB), Is.True, string.Format("File {0} not exists in directory: {1}", fileName, baseDirectory));
            var scheduleService = new ScheduleService(mapper);
            Assert.That(scheduleService, Is.Not.Null);
            var items = scheduleService.GetAll();
            Assert.That(items, Is.Not.Null);
            scheduleService.Add(new ScheduleDTO()
            {
                Group = TEST_NAME,
                SubjectClasses = []
            });
            var item = scheduleService.FindByKey(TEST_NAME);
            Assert.That(item, Is.Not.Null);
            Assert.That(item.Group, Is.EqualTo(TEST_NAME));
            scheduleService.DeleteByKey(TEST_NAME);
            item = scheduleService.FindByKey(TEST_NAME);
            Assert.That(item, Is.Null);
        }
        [Test]
        public void SubjectServiceTest()
        {
            var fileName = "subjects.xml";
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var fileDB = Path.Combine(baseDirectory, fileName);
            Assert.That(Path.Exists(fileDB), Is.True, string.Format("File {0} not exists in directory: {1}", fileName, baseDirectory));
            var subjectService = new SubjectService(mapper);
            Assert.That(subjectService, Is.Not.Null);
            var items = subjectService.GetAll();
            Assert.That(items, Is.Not.Null);
            subjectService.Add(new SubjectDTO()
            {
                Name = TEST_NAME
            });
            var item = subjectService.FindByKey(TEST_NAME);
            Assert.That(item, Is.Not.Null);
            Assert.That(item.Name, Is.EqualTo(TEST_NAME));
            subjectService.DeleteByKey(TEST_NAME);
            item = subjectService.FindByKey(TEST_NAME);
            Assert.That(item, Is.Null);
        }
        [Test]
        public void UserServiceTest()
        {
            var fileName = "users.xml";
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var fileDB = Path.Combine(baseDirectory, fileName);
            Assert.That(Path.Exists(fileDB), Is.True, string.Format("File {0} not exists in directory: {1}", fileName, baseDirectory));
            var userService = new UserService(mapper);
            Assert.That(userService, Is.Not.Null);
            var items = userService.GetAll();
            Assert.That(items, Is.Not.Null);
            userService.Add(new UserDTO()
            {
                Name = TEST_NAME,
                Group = TEST_NAME,
                Login = TEST_NAME,
                Password = TEST_NAME,
                Role = TEST_NAME,
                Salt = TEST_NAME
            });
            var item = userService.FindByKey(TEST_NAME);
            Assert.That(item, Is.Not.Null);
            Assert.That(item.Name, Is.EqualTo(TEST_NAME));
            userService.DeleteByKey(TEST_NAME);
            item = userService.FindByKey(TEST_NAME);
            Assert.That(item, Is.Null);
        }
    }
}