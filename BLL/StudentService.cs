using System.Collections.Generic;
using System.Linq;
using DeanOfficeSystem.BLL.Entities;
using DeanOfficeSystem.BLL.Exceptions;
using DeanOfficeSystem.DAL;

namespace DeanOfficeSystem.BLL.Services
{
    public class StudentService
    {
        private readonly IRepository<Student> _studentRepo;
        private readonly IRepository<Group> _groupRepo;

        public StudentService(IRepository<Student> studentRepo, IRepository<Group> groupRepo)
        {
            _studentRepo = studentRepo;
            _groupRepo = groupRepo;
        }

        public void AddStudent(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                throw new DeanOfficeException("Invalid name data.");

            int newId = (_studentRepo.GetAll().Count > 0) ? _studentRepo.GetAll().Max(s => s.Id) + 1 : 1;

            var student = new Student 
            { 
                Id = newId, 
                FirstName = firstName, 
                LastName = lastName,
                GroupId = null,
                RoomNumber = null
            };
            _studentRepo.Add(student);
        }

        public void RemoveStudent(int id)
        {
            var student = _studentRepo.GetById(id);
            if (student == null) throw new DeanOfficeException("Student not found.");
            _studentRepo.Delete(student);
        }

        public void UpdateStudent(int id, string newFirstName, string newLastName)
        {
             var student = _studentRepo.GetById(id);
             if (student == null) throw new DeanOfficeException("Student not found.");
             
             student.FirstName = newFirstName;
             student.LastName = newLastName;
             _studentRepo.Update(student);
        }

        public void AssignToGroup(int studentId, int groupId)
        {
            var student = _studentRepo.GetById(studentId);
            if (student == null) throw new DeanOfficeException("Student not found.");

            var group = _groupRepo.GetById(groupId);
            if (group == null) throw new DeanOfficeException("Group not found.");

            student.GroupId = groupId;
            _studentRepo.Update(student);
        }

        public void RemoveFromGroup(int studentId)
        {
            var student = _studentRepo.GetById(studentId);
            if (student == null) throw new DeanOfficeException("Student not found.");
            
            student.GroupId = null;
            _studentRepo.Update(student);
        }

        public List<Student> GetAll() => _studentRepo.GetAll();

        public Student GetById(int id) => _studentRepo.GetById(id);

        public List<Student> Search(string keyword)
        {
            return _studentRepo.GetAll()
                .Where(s => s.FirstName.Contains(keyword) || s.LastName.Contains(keyword))
                .ToList();
        }

        public List<Student> GetStudentsByGroup(int groupId)
        {
            return _studentRepo.GetAll().Where(s => s.GroupId == groupId).ToList();
        }

        public List<Student> GetStudentsInDormitory()
        {
            return _studentRepo.GetAll().Where(s => s.RoomNumber.HasValue).ToList();
        }

        public List<Student> GetStudentsByRoom(int roomNumber)
        {
            return _studentRepo.GetAll().Where(s => s.RoomNumber == roomNumber).ToList();
        }
    }
}