using Xunit;
using DeanOfficeSystem.BLL.Services;
using DeanOfficeSystem.BLL.Entities;
using DeanOfficeSystem.BLL.Exceptions;

namespace DeanOfficeSystem.Tests
{
    public class DormitoryServiceTests
    {
        [Fact]
        public void SettleStudent_FreeRoom_ShouldSettle()
        {
            var roomRepo = new FakeRepository<DormitoryRoom>();
            var studentRepo = new FakeRepository<Student>();
            var service = new DormitoryService(roomRepo, studentRepo);

            var student = new Student { Id = 1, FirstName = "Oleg" };
            var room = new DormitoryRoom { Id = 1, RoomNumber = 101, Capacity = 2, Occupied = 0 };

            studentRepo.Add(student);
            roomRepo.Add(room);

            service.SettleStudent(1, 101);

            var updatedRoom = roomRepo.GetById(1);
            var updatedStudent = studentRepo.GetById(1);

            Assert.Equal(1, updatedRoom.Occupied);
            Assert.Equal(101, updatedStudent.RoomNumber);
        }

        [Fact]
        public void SettleStudent_FullRoom_ShouldThrowException()
        {
            var roomRepo = new FakeRepository<DormitoryRoom>();
            var studentRepo = new FakeRepository<Student>();
            var service = new DormitoryService(roomRepo, studentRepo);

            var student = new Student { Id = 2, FirstName = "Max" };
            var room = new DormitoryRoom { Id = 1, RoomNumber = 101, Capacity = 2, Occupied = 2 };

            studentRepo.Add(student);
            roomRepo.Add(room);

            var exception = Assert.Throws<DeanOfficeException>(() => service.SettleStudent(2, 101));
            Assert.Equal("Room is full.", exception.Message);
        }
    }
}