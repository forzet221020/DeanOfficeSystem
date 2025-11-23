namespace DeanOfficeSystem.BLL.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int? GroupId { get; set; }
        public int? RoomNumber { get; set; } 
    }

    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Course { get; set; }
    }

    public class DormitoryRoom
    {
        public int Id { get; set; } 
        public int RoomNumber { get; set; }
        public int Capacity { get; set; }
        public int Occupied { get; set; }
    }
}