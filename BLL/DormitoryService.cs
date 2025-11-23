using System.Collections.Generic;
using System.Linq;
using DeanOfficeSystem.BLL.Entities;
using DeanOfficeSystem.BLL.Exceptions;
using DeanOfficeSystem.DAL;

namespace DeanOfficeSystem.BLL.Services
{
    public class DormitoryService
    {
        private readonly IRepository<DormitoryRoom> _roomRepo;
        private readonly IRepository<Student> _studentRepo;

        public DormitoryService(IRepository<DormitoryRoom> roomRepo, IRepository<Student> studentRepo)
        {
            _roomRepo = roomRepo;
            _studentRepo = studentRepo;
        }

        public void AddRoom(int roomNumber, int capacity)
        {
            if (_roomRepo.GetAll().Any(r => r.RoomNumber == roomNumber))
                throw new DeanOfficeException("Room already exists.");

            int newId = (_roomRepo.GetAll().Count > 0) ? _roomRepo.GetAll().Max(r => r.Id) + 1 : 1;

            var room = new DormitoryRoom 
            { 
                Id = newId, 
                RoomNumber = roomNumber, 
                Capacity = capacity, 
                Occupied = 0 
            };
            _roomRepo.Add(room);
        }

        public void SettleStudent(int studentId, int roomNumber)
        {
            var student = _studentRepo.GetById(studentId);
            if (student == null) throw new DeanOfficeException("Student not found.");
            
            if (student.RoomNumber.HasValue) throw new DeanOfficeException("Student already in dormitory.");

            var room = _roomRepo.GetAll().FirstOrDefault(r => r.RoomNumber == roomNumber);
            if (room == null) throw new DeanOfficeException("Room not found.");

            if (room.Occupied >= room.Capacity) throw new DeanOfficeException("Room is full.");

            room.Occupied++;
            student.RoomNumber = roomNumber;

            _roomRepo.Update(room);
            _studentRepo.Update(student);
        }

        public void EvictStudent(int studentId)
        {
            var student = _studentRepo.GetById(studentId);
            if (student == null) throw new DeanOfficeException("Student not found.");
            
            if (!student.RoomNumber.HasValue) throw new DeanOfficeException("Student is not in dormitory.");

            var room = _roomRepo.GetAll().FirstOrDefault(r => r.RoomNumber == student.RoomNumber.Value);
            if (room != null)
            {
                room.Occupied--;
                _roomRepo.Update(room);
            }

            student.RoomNumber = null;
            _studentRepo.Update(student);
        }

        public List<DormitoryRoom> GetAllRooms() => _roomRepo.GetAll();
        
        public List<DormitoryRoom> GetFreeRooms() => _roomRepo.GetAll().Where(r => r.Occupied < r.Capacity).ToList();

        public void UpdateRoom(int roomId, int newRoomNumber, int newCapacity)
        {
            var room = _roomRepo.GetById(roomId);
            if (room == null) throw new DeanOfficeException("Room not found.");
            if (newCapacity < room.Occupied) throw new DeanOfficeException("New capacity less than currently occupied.");

            room.RoomNumber = newRoomNumber;
            room.Capacity = newCapacity;
            _roomRepo.Update(room);
        }
    }
}