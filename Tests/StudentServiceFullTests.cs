using Xunit;
using DeanOfficeSystem.BLL.Services;
using DeanOfficeSystem.BLL.Entities;
using DeanOfficeSystem.BLL.Exceptions;
using System.Linq;

namespace DeanOfficeSystem.Tests
{
    public class StudentServiceFullTests
    {
        [Fact]
        public void AddStudent_Valid_AddsStudent()
        {
            var studentRepo = new FakeRepository<Student>();
            var groupRepo = new FakeRepository<Group>();
            var service = new StudentService(studentRepo, groupRepo);

            service.AddStudent("Ivan", "Ivanov");

            Assert.Single(studentRepo.GetAll());
            Assert.Equal("Ivan", studentRepo.GetAll().First().FirstName);
        }

        [Fact]
        public void AddStudent_Invalid_Throws()
        {
            var service = new StudentService(new FakeRepository<Student>(), new FakeRepository<Group>());
            Assert.Throws<DeanOfficeException>(() => service.AddStudent("", "Ivanov"));
        }

        [Fact]
        public void RemoveStudent_Existing_Removes()
        {
            var repo = new FakeRepository<Student>();
            var groupRepo = new FakeRepository<Group>();
            var service = new StudentService(repo, groupRepo);

            repo.Add(new Student { Id = 1, FirstName = "A" });
            service.RemoveStudent(1);
            Assert.Empty(repo.GetAll());
        }

        [Fact]
        public void RemoveStudent_NotFound_Throws()
        {
            var repo = new FakeRepository<Student>();
            var service = new StudentService(repo, new FakeRepository<Group>());
            Assert.Throws<DeanOfficeException>(() => service.RemoveStudent(42));
        }

        [Fact]
        public void UpdateStudent_Existing_Updates()
        {
            var repo = new FakeRepository<Student>();
            var groupRepo = new FakeRepository<Group>();
            var service = new StudentService(repo, groupRepo);

            repo.Add(new Student { Id = 1, FirstName = "Old", LastName = "Name" });
            service.UpdateStudent(1, "New", "Name2");

            var updated = repo.GetById(1);
            Assert.Equal("New", updated.FirstName);
            Assert.Equal("Name2", updated.LastName);
        }

        [Fact]
        public void UpdateStudent_NotFound_Throws()
        {
            var service = new StudentService(new FakeRepository<Student>(), new FakeRepository<Group>());
            Assert.Throws<DeanOfficeException>(() => service.UpdateStudent(5, "N", "N"));
        }

        [Fact]
        public void AssignToGroup_Valid_UpdatesGroupId()
        {
            var studentRepo = new FakeRepository<Student>();
            var groupRepo = new FakeRepository<Group>();
            var service = new StudentService(studentRepo, groupRepo);

            var student = new Student { Id = 1, FirstName = "Test" };
            var group = new Group { Id = 100, Name = "IPZ-21", Course = 2 };
            studentRepo.Add(student);
            groupRepo.Add(group);

            service.AssignToGroup(1, 100);
            var updated = studentRepo.GetById(1);
            Assert.Equal(100, updated.GroupId);
        }

        [Fact]
        public void AssignToGroup_StudentNotFound_Throws()
        {
            var service = new StudentService(new FakeRepository<Student>(), new FakeRepository<Group>());
            Assert.Throws<DeanOfficeException>(() => service.AssignToGroup(1, 1));
        }

        [Fact]
        public void AssignToGroup_GroupNotFound_Throws()
        {
            var studentRepo = new FakeRepository<Student>();
            var groupRepo = new FakeRepository<Group>();
            var service = new StudentService(studentRepo, groupRepo);
            studentRepo.Add(new Student { Id = 1, FirstName = "A" });
            Assert.Throws<DeanOfficeException>(() => service.AssignToGroup(1, 999));
        }

        [Fact]
        public void RemoveFromGroup_RemovesGroupId()
        {
            var studentRepo = new FakeRepository<Student>();
            var groupRepo = new FakeRepository<Group>();
            var service = new StudentService(studentRepo, groupRepo);

            studentRepo.Add(new Student { Id = 1, FirstName = "A", GroupId = 5 });
            service.RemoveFromGroup(1);
            var s = studentRepo.GetById(1);
            Assert.Null(s.GroupId);
        }

        [Fact]
        public void GetAll_GetById_Search_GetStudentsByGroup_Works()
        {
            var studentRepo = new FakeRepository<Student>();
            var groupRepo = new FakeRepository<Group>();
            var service = new StudentService(studentRepo, groupRepo);

            studentRepo.Add(new Student { Id = 1, FirstName = "Ivan", LastName = "Ivanov", GroupId = 10 });
            studentRepo.Add(new Student { Id = 2, FirstName = "Petr", LastName = "Petrov", GroupId = 20 });

            var all = service.GetAll();
            Assert.Equal(2, all.Count);

            var byId = service.GetById(1);
            Assert.Equal("Ivan", byId.FirstName);

            var search = service.Search("Pet");
            Assert.Single(search);

            var byGroup = service.GetStudentsByGroup(10);
            Assert.Single(byGroup);
        }

        [Fact]
        public void DormitoryRelated_GetStudentsInDormitoryAndByRoom_Works()
        {
            var studentRepo = new FakeRepository<Student>();
            var groupRepo = new FakeRepository<Group>();
            var service = new StudentService(studentRepo, groupRepo);

            studentRepo.Add(new Student { Id = 1, FirstName = "A", RoomNumber = 101 });
            studentRepo.Add(new Student { Id = 2, FirstName = "B", RoomNumber = null });
            studentRepo.Add(new Student { Id = 3, FirstName = "C", RoomNumber = 101 });

            var residents = service.GetStudentsInDormitory();
            Assert.Equal(2, residents.Count);

            var room101 = service.GetStudentsByRoom(101);
            Assert.Equal(2, room101.Count);
        }
    }
}
