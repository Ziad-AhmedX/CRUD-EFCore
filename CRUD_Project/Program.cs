/*using CRUD_Project.Data;
using CRUD_Project.Models;
using System.Data;

namespace CRUD_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (AppDbContext db = new()) {
                var e = new Employee() { FName = "Ziad", LName = "Ahmed", Age = 21}; 
                var d = new Department() { Name = "CS", Id = 10};
                db.Departments.Add(d);
             db.Employees.Add(e);
                d.Employees.Add(e);
                db.SaveChanges();

                db.SaveChanges();
                var res = db.Departments.ToList();
                foreach (var item in res) { Console.WriteLine(item.Id); }
            
            
            }
        }
    }
}*/
using CRUD_Project.Data;
using CRUD_Project.Models;
using CRUD_Project.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel;
using System.Linq;

namespace CRUD_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool exit = false;
            int choice = 0;

            while (!exit)
            {
                Console.WriteLine("===== Main Menu =====");
                Console.WriteLine("1 - Employee Management");
                Console.WriteLine("2 - Department Management");
                Console.WriteLine("3 - Project Management");
                Console.WriteLine("4 - Exit");
                Console.Write("Please enter your choice (1-4): ");

                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        EmployeeService.EmployeeHandler();
                        break;
                    case 2:
                        DepartmentService.DepartmentHandler();
                        break;
                    case 3:
                        ProjectService.ProjectHandler();
                        break;
                    case 4:
                        exit = true;    
                        break;
                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            }
            
            

        }
    }
}

