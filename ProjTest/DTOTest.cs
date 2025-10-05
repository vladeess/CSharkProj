using ProjBLL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjTest
{
    public class DTOTest
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void ClassroomTest()
        {
            var item = new ClassroomDTO();
            Assert.That(item, Is.Not.Null);
        }
        [Test]
        public void ClsTest()
        {
            var item = new ClsDTO();
            Assert.That(item, Is.Not.Null);
        }
        [Test]
        public void SubjectClsTest()
        {
            var item = new SubjectClsDTO();
            Assert.That(item, Is.Not.Null);
        }
        [Test]
        public void GroupTest()
        {
            var item = new GroupDTO();
            Assert.That(item, Is.Not.Null);
        }
        [Test]
        public void ScheduleTest()
        {
            var item = new ScheduleDTO();
            Assert.That(item, Is.Not.Null);
        }
        [Test]
        public void SubjectTest()
        {
            var item = new SubjectDTO();
            Assert.That(item, Is.Not.Null);
        }
        [Test]
        public void UserTest()
        {
            var item = new UserDTO();
            Assert.That(item, Is.Not.Null);
        }
    }
}
