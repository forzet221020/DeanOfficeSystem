using System.Collections.Generic;
using System.Linq;
using DeanOfficeSystem.BLL.Entities;
using DeanOfficeSystem.BLL.Exceptions;
using DeanOfficeSystem.DAL;

namespace DeanOfficeSystem.BLL.Services
{
    public class GroupService
    {
        private readonly IRepository<Group> _groupRepo;

        public GroupService(IRepository<Group> groupRepo)
        {
            _groupRepo = groupRepo;
        }

        public void AddGroup(string name, int course)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new DeanOfficeException("Invalid group name.");
            
            int newId = (_groupRepo.GetAll().Count > 0) ? _groupRepo.GetAll().Max(g => g.Id) + 1 : 1;

            var group = new Group { Id = newId, Name = name, Course = course };
            _groupRepo.Add(group);
        }

        public void RemoveGroup(int id)
        {
            var group = _groupRepo.GetById(id);
            if (group == null) throw new DeanOfficeException("Group not found.");
            _groupRepo.Delete(group);
        }

        public List<Group> GetAll() => _groupRepo.GetAll();

        public void UpdateGroup(int id, string newName, int newCourse)
        {
            var group = _groupRepo.GetById(id);
            if (group == null) throw new DeanOfficeException("Group not found.");
            if (string.IsNullOrWhiteSpace(newName)) throw new DeanOfficeException("Invalid group name.");

            group.Name = newName;
            group.Course = newCourse;
            _groupRepo.Update(group);
        }
    }
}