using Xunit;
using DeanOfficeSystem.BLL.Services;
using DeanOfficeSystem.BLL.Entities;
using DeanOfficeSystem.Tests;
using System.Linq;

namespace DeanOfficeSystem.Tests
{
    public class GroupServiceTests
    {
        [Fact]
        public void AddGroup_ValidData_ShouldAddGroup()
        {
            var repo = new FakeRepository<Group>();
            var service = new GroupService(repo);

            service.AddGroup("IPZ-21", 2);

            Assert.Single(repo.GetAll());
            Assert.Equal("IPZ-21", repo.GetAll().First().Name);
        }

        [Fact]
        public void UpdateGroup_ValidData_ShouldUpdateGroup()
        {
            var repo = new FakeRepository<Group>();
            var service = new GroupService(repo);

            var g = new Group { Id = 1, Name = "Old", Course = 1 };
            repo.Add(g);

            service.UpdateGroup(1, "New", 3);

            var updated = repo.GetById(1);
            Assert.Equal("New", updated.Name);
            Assert.Equal(3, updated.Course);
        }

        [Fact]
        public void RemoveGroup_Existing_Removes()
        {
            var repo = new FakeRepository<Group>();
            var service = new GroupService(repo);

            var g = new Group { Id = 1, Name = "ToRemove", Course = 1 };
            repo.Add(g);

            service.RemoveGroup(1);

            Assert.Empty(repo.GetAll());
        }
    }
}
