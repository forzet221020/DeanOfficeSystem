using System;
using DeanOfficeSystem.BLL.Entities;
using DeanOfficeSystem.BLL.Services;
using DeanOfficeSystem.BLL.Exceptions;
using DeanOfficeSystem.DAL;

namespace DeanOfficeSystem.PL
{
    class Program
    {
        static StudentService _studentService = null!;
        static GroupService _groupService = null!;
        static DormitoryService _dormService = null!;

        static void Main(string[] args)
        {
            var studentRepo = new JsonRepository<Student>("students.json");
            var groupRepo = new JsonRepository<Group>("groups.json");
            var roomRepo = new JsonRepository<DormitoryRoom>("rooms.json");

            _studentService = new StudentService(studentRepo, groupRepo);
            _groupService = new GroupService(groupRepo);
            _dormService = new DormitoryService(roomRepo, studentRepo);

            RunMenu();
        }

        static void RunMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== DEAN OFFICE SYSTEM ===");
                Console.WriteLine("1. Student Management");
                Console.WriteLine("2. Group Management");
                Console.WriteLine("3. Dormitory Management");
                Console.WriteLine("0. Exit");
                Console.Write("Select: ");
                
                string? choice = Console.ReadLine();
                try 
                {
                    switch (choice)
                    {
                        case "1": StudentMenu(); break;
                        case "2": GroupMenu(); break;
                        case "3": DormitoryMenu(); break;
                        case "0": return;
                        default: Console.WriteLine("Invalid input."); break;
                    }
                }
                catch(Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.ResetColor();
                    Console.ReadKey();
                }
            }
        }

        static void StudentMenu()
        {
            while(true)
            {
                Console.Clear();
                Console.WriteLine("--- STUDENTS ---");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Remove Student");
                Console.WriteLine("3. Update Student");
                Console.WriteLine("4. List All");
                Console.WriteLine("5. Search");
                Console.WriteLine("6. Assign to Group");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");
                
                string choice = Console.ReadLine() ?? string.Empty;
                if (choice == "0") break;

                try 
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Name: "); string n = Console.ReadLine() ?? string.Empty;
                            Console.Write("Surname: "); string s = Console.ReadLine() ?? string.Empty;
                            _studentService.AddStudent(n, s);
                            break;
                        case "2":
                            Console.Write("ID: "); string? ridStr = Console.ReadLine();
                            if (!int.TryParse(ridStr, out int rid)) { Console.WriteLine("Invalid ID"); Console.ReadKey(); break; }
                            _studentService.RemoveStudent(rid);
                            break;
                        case "3":
                            Console.Write("ID: "); string? uidStr = Console.ReadLine();
                            if (!int.TryParse(uidStr, out int uid)) { Console.WriteLine("Invalid ID"); Console.ReadKey(); break; }
                            Console.Write("New Name: "); string nn = Console.ReadLine() ?? string.Empty;
                            Console.Write("New Surname: "); string ns = Console.ReadLine() ?? string.Empty;
                            _studentService.UpdateStudent(uid, nn, ns);
                            break;
                        case "4":
                            var list = _studentService.GetAll();
                            foreach(var st in list) 
                                Console.WriteLine($"ID: {st.Id} | {st.FirstName} {st.LastName} | Group: {st.GroupId} | Room: {st.RoomNumber}");
                            Console.ReadKey();
                            break;
                        case "5":
                            Console.Write("Query: "); string q = Console.ReadLine() ?? string.Empty;
                            var res = _studentService.Search(q);
                            foreach(var st in res) Console.WriteLine($"{st.FirstName} {st.LastName}");
                            Console.ReadKey();
                            break;
                        case "6":
                            Console.Write("Student ID: "); string? sidInput = Console.ReadLine();
                            if (!int.TryParse(sidInput, out int sid)) { Console.WriteLine("Invalid ID"); Console.ReadKey(); break; }
                            Console.Write("Group ID: "); string? gidInput = Console.ReadLine();
                            if (!int.TryParse(gidInput, out int gid)) { Console.WriteLine("Invalid Group ID"); Console.ReadKey(); break; }
                            _studentService.AssignToGroup(sid, gid);
                            break;
                    }
                }
                catch (DeanOfficeException dex)
                {
                    Console.WriteLine(dex.Message);
                    Console.ReadKey();
                }
            }
        }

        static void GroupMenu()
        {
            while(true)
            {
                Console.Clear();
                Console.WriteLine("--- GROUPS ---");
                Console.WriteLine("1. Add Group");
                Console.WriteLine("2. List Groups");
                Console.WriteLine("3. View Students in Group");
                Console.WriteLine("4. Update Group");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");

                string choice = Console.ReadLine() ?? string.Empty;
                if (choice == "0") break;

                try
                {
                    switch(choice)
                    {
                        case "1":
                            Console.Write("Name: "); string gn = Console.ReadLine() ?? string.Empty;
                            Console.Write("Course: "); string? gcStr = Console.ReadLine();
                            if (!int.TryParse(gcStr, out int gc)) { Console.WriteLine("Invalid course"); Console.ReadKey(); break; }
                            _groupService.AddGroup(gn, gc);
                            break;
                        case "2":
                            foreach(var g in _groupService.GetAll())
                                Console.WriteLine($"ID: {g.Id} | {g.Name} | Course: {g.Course}");
                            Console.ReadKey();
                            break;
                        case "3":
                            Console.Write("Group ID: "); string? gidStr = Console.ReadLine();
                            if (!int.TryParse(gidStr, out int gid)) { Console.WriteLine("Invalid ID"); Console.ReadKey(); break; }
                            var stList = _studentService.GetStudentsByGroup(gid);
                            foreach(var s in stList) Console.WriteLine($"{s.FirstName} {s.LastName}");
                            Console.ReadKey();
                            break;
                        case "4":
                            Console.Write("Group ID: "); string? ugidStr = Console.ReadLine();
                            if (!int.TryParse(ugidStr, out int ugid)) { Console.WriteLine("Invalid ID"); Console.ReadKey(); break; }
                            Console.Write("New Name: "); string ung = Console.ReadLine() ?? string.Empty;
                            Console.Write("New Course: "); string? ugcStr = Console.ReadLine();
                            if (!int.TryParse(ugcStr, out int ugc)) { Console.WriteLine("Invalid course"); Console.ReadKey(); break; }
                            _groupService.UpdateGroup(ugid, ung, ugc);
                            break;
                    }
                }
                catch (Exception ex) { Console.WriteLine(ex.Message); Console.ReadKey(); }
            }
        }

        static void DormitoryMenu()
        {
            while(true)
            {
                Console.Clear();
                Console.WriteLine("--- DORMITORY ---");
                Console.WriteLine("1. Add Room");
                Console.WriteLine("2. Settle Student");
                Console.WriteLine("3. Evict Student");
                Console.WriteLine("4. View Rooms Info");
                Console.WriteLine("5. View Residents");
                Console.WriteLine("6. View Residents by Room");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");

                string choice = Console.ReadLine() ?? string.Empty;
                if (choice == "0") break;

                try
                {
                    switch(choice)
                    {
                        case "1":
                            Console.Write("Room #: "); string? rnStr = Console.ReadLine();
                            if (!int.TryParse(rnStr, out int rn)) { Console.WriteLine("Invalid room number"); Console.ReadKey(); break; }
                            Console.Write("Capacity: "); string? capStr = Console.ReadLine();
                            if (!int.TryParse(capStr, out int cap)) { Console.WriteLine("Invalid capacity"); Console.ReadKey(); break; }
                            _dormService.AddRoom(rn, cap);
                            break;
                        case "2":
                            Console.Write("Student ID: "); string? sidStr = Console.ReadLine();
                            if (!int.TryParse(sidStr, out int sid)) { Console.WriteLine("Invalid ID"); Console.ReadKey(); break; }
                            Console.Write("Room #: "); string? rnumStr = Console.ReadLine();
                            if (!int.TryParse(rnumStr, out int rnum)) { Console.WriteLine("Invalid room number"); Console.ReadKey(); break; }
                            _dormService.SettleStudent(sid, rnum);
                            break;
                        case "3":
                            Console.Write("Student ID: "); string? esidStr = Console.ReadLine();
                            if (!int.TryParse(esidStr, out int esid)) { Console.WriteLine("Invalid ID"); Console.ReadKey(); break; }
                            _dormService.EvictStudent(esid);
                            break;
                        case "4":
                            foreach(var r in _dormService.GetAllRooms())
                                Console.WriteLine($"Room {r.RoomNumber}: {r.Occupied}/{r.Capacity}");
                            Console.ReadKey();
                            break;
                        case "5":
                            var residents = _studentService.GetStudentsInDormitory();
                            foreach(var rs in residents) Console.WriteLine($"ID: {rs.Id} | {rs.FirstName} {rs.LastName} | Room: {rs.RoomNumber}");
                            Console.ReadKey();
                            break;
                        case "6":
                            Console.Write("Room #: "); string? searchRoomStr = Console.ReadLine();
                            if (!int.TryParse(searchRoomStr, out int searchRoom)) { Console.WriteLine("Invalid room number"); Console.ReadKey(); break; }
                            var roomResidents = _studentService.GetStudentsByRoom(searchRoom);
                            foreach(var rr in roomResidents) Console.WriteLine($"ID: {rr.Id} | {rr.FirstName} {rr.LastName}");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex) { Console.WriteLine(ex.Message); Console.ReadKey(); }
            }
        }
    }
}