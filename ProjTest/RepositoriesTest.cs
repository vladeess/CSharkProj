using AutoMapper;
using ProjBLL.Profiles;
using ProjBLL.Interfaces;
using ProjDAL.Repositories;
using ProjDAL.Entities;

namespace ProjTest
{
    public class RepositoriesTest
    {
        private const string TEST_NAME = "TestName";
        private const string TEST_NAME_UPDATE = "TestNameUpdate";

        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void ClassroomRepositoryTest()
        {
            var fileName = "classrooms.xml";
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var fileDB = Path.Combine(baseDirectory, fileName);
            Assert.That(Path.Exists(fileDB), Is.True, string.Format("File {0} not exists in directory: {1}", fileName, baseDirectory));
            var classroomRepository = new ClassroomRepository();
            Assert.That(classroomRepository, Is.Not.Null);
            classroomRepository.Create(new Classroom() { Name = TEST_NAME });
            var items = classroomRepository.GetAll();
            Assert.That(items, Is.Not.Null);
            var count = items.FindAll(i => i.Name.Equals(TEST_NAME)).Count;
            Assert.That(count, Is.EqualTo(1));
            classroomRepository.Delete(new Classroom() { Name = TEST_NAME });
            items = classroomRepository.GetAll();
            Assert.That(items, Is.Not.Null);
            count = items.FindAll(i => i.Name.Equals(TEST_NAME)).Count;
            Assert.That(count, Is.EqualTo(0));
        }
        [Test]
        public void ClsRepositoryTest()
        {
            var clsRepository = new ClsRepository();
            Assert.That(clsRepository, Is.Not.Null);
        }
        [Test]
        public void SubjectClsRepositoryTest()
        {
            var subjectClsRepository = new SubjectClsRepository();
            Assert.That(subjectClsRepository, Is.Not.Null);
        }

        [Test]
        public void GroupRepositoryTest()
        {
            var fileName = "groups.xml";
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var fileDB = Path.Combine(baseDirectory, fileName);
            Assert.That(Path.Exists(fileDB), Is.True, string.Format("File {0} not exists in directory: {1}", fileName, baseDirectory));
            var groupRepository = new GroupRepository();
            Assert.That(groupRepository, Is.Not.Null);
            groupRepository.Create(new Group() { Name = TEST_NAME });
            var items = groupRepository.GetAll();
            Assert.That(items, Is.Not.Null);
            items = groupRepository.GetAll();
            Assert.That(items, Is.Not.Null);
            var count = items.FindAll(i => i.Name.Equals(TEST_NAME)).Count;
            Assert.That(count, Is.EqualTo(1));
            groupRepository.Delete(new Group() { Name = TEST_NAME });
            items = groupRepository.GetAll();
            Assert.That(items, Is.Not.Null);
            count = items.FindAll(i => i.Name.Equals(TEST_NAME)).Count;
            Assert.That(count, Is.EqualTo(0));
        }
        [Test]
        public void ScheduleRepositoryTest()
        {
            var fileName = "schedules.xml";
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var fileDB = Path.Combine(baseDirectory, fileName);
            Assert.That(Path.Exists(fileDB), Is.True, string.Format("File {0} not exists in directory: {1}", fileName, baseDirectory));
            var scheduleRepository = new ScheduleRepository();
            Assert.That(scheduleRepository, Is.Not.Null);
            scheduleRepository.Create(new Schedule()
            {
                Group = TEST_NAME,
                SubjectClasses = []
            });
            var items = scheduleRepository.GetAll();
            Assert.That(items, Is.Not.Null);
            items = scheduleRepository.GetAll();
            Assert.That(items, Is.Not.Null);
            var count = items.FindAll(i => i.Group.Equals(TEST_NAME)).Count;
            Assert.That(count, Is.EqualTo(1));
            scheduleRepository.Delete(new Schedule()
            {
                Group = TEST_NAME,
                SubjectClasses = []
            });
            items = scheduleRepository.GetAll();
            Assert.That(items, Is.Not.Null);
            count = items.FindAll(i => i.Group.Equals(TEST_NAME)).Count;
            Assert.That(count, Is.EqualTo(0));
        }
        [Test]
        public void SubjectRepositoryTest()
        {
            var fileName = "subjects.xml";
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var fileDB = Path.Combine(baseDirectory, fileName);
            Assert.That(Path.Exists(fileDB), Is.True, string.Format("File {0} not exists in directory: {1}", fileName, baseDirectory));
            var subjectRepository = new SubjectRepository();
            Assert.That(subjectRepository, Is.Not.Null);
            subjectRepository.Create(new Subject()
            {
                Name = TEST_NAME
            });
            var items = subjectRepository.GetAll();
            Assert.That(items, Is.Not.Null);
            items = subjectRepository.GetAll();
            Assert.That(items, Is.Not.Null);
            var count = items.FindAll(i => i.Name.Equals(TEST_NAME)).Count;
            Assert.That(count, Is.EqualTo(1));
            subjectRepository.Delete(new Subject()
            {
                Name = TEST_NAME
            });
            items = subjectRepository.GetAll();
            Assert.That(items, Is.Not.Null);
            count = items.FindAll(i => i.Name.Equals(TEST_NAME)).Count;
            Assert.That(count, Is.EqualTo(0));
        }
        [Test]
        public void UserRepositoryTest()
        {
            var fileName = "users.xml";
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var fileDB = Path.Combine(baseDirectory, fileName);
            Assert.That(Path.Exists(fileDB), Is.True, string.Format("File {0} not exists in directory: {1}", fileName, baseDirectory));
            var userRepository = new UserRepository();
            Assert.That(userRepository, Is.Not.Null);
            userRepository.Create(new User()
            {
                Name = TEST_NAME,
                Group = TEST_NAME,
                Login = TEST_NAME,
                Password = TEST_NAME,
                Role = TEST_NAME,
                Salt = TEST_NAME
            });
            var items = userRepository.GetAll();
            Assert.That(items, Is.Not.Null);
            items = userRepository.GetAll();
            Assert.That(items, Is.Not.Null);
            var count = items.FindAll(i => i.Name.Equals(TEST_NAME)).Count;
            Assert.That(count, Is.EqualTo(1));
            userRepository.Delete(new User()
            {
                Name = TEST_NAME,
                Group = TEST_NAME,
                Login = TEST_NAME,
                Password = TEST_NAME,
                Role = TEST_NAME,
                Salt = TEST_NAME
            });
            items = userRepository.GetAll();
            Assert.That(items, Is.Not.Null);
            count = items.FindAll(i => i.Name.Equals(TEST_NAME)).Count;
            Assert.That(count, Is.EqualTo(0));
        }
    }
}