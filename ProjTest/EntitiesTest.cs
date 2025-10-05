using ProjDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjTest
{
    public class EntitiesTest
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void ClassroomTest()
        {
            var item = new Classroom();
            Assert.That(item, Is.Not.Null);
        }
        [Test]
        public void ClsTest()
        {
            var item = new Cls();
            Assert.That(item, Is.Not.Null);
        }
        [Test]
        public void SubjectClsTest()
        {
            var item = new SubjectCls();
            Assert.That(item, Is.Not.Null);
        }
        [Test]
        public void GroupTest()
        {
            var item = new Group();
            Assert.That(item, Is.Not.Null);
        }
        [Test]
        public void ScheduleTest()
        {
            var item = new Schedule();
            Assert.That(item, Is.Not.Null);
        }
        [Test]
        public void SubjectTest()
        {
            var item = new Subject();
            Assert.That(item, Is.Not.Null);
        }
        [Test]
        public void UserTest()
        {
            var item = new User();
            Assert.That(item, Is.Not.Null);
        }
    }
}
