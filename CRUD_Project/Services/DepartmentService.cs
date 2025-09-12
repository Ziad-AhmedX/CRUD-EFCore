using CRUD_Project.Data;
using CRUD_Project.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace CRUD_Project.Services
{
    public static class DepartmentService
    {

        public static void DepartmentHandler()
        {
            bool exit = false;
            while (!exit)
            {
                try
                {
                    int choice = 0;
                    Console.WriteLine("===== Department Menu =====");
                    Console.WriteLine("1 - Add Department");
                    Console.WriteLine("2 - Edit Department");
                    Console.WriteLine("3 - Display Department");
                    Console.WriteLine("4 - Delete Department");
                    Console.WriteLine("5 - Exit");
                    Console.Write("Please enter your choice (1-4): ");
                    choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            AddDepartment();
                            break;
                        case 2:
                            EditDepartment();
                            break;
                        case 3:
                            DisplayDepartment();
                            break;
                        case 4:
                            DeleteDepartment();
                            break;
                        case 5:
                            exit = true;
                            break;
                        default:
                            Console.WriteLine("Invalid option");
                            break;
                    }
                }
                catch (Exception ex) { Console.WriteLine(ex.Message); }
            }
        }
       public static void AddDepartment()
        {
            Department department = new Department();   
            while (true)
            {
                int userChoice = 0;
                try
                {
                    Console.Write("(ID: ");
                    department.Id = int.Parse(Console.ReadLine());

                    Console.Write("Name: ");
                    department.Name = Console.ReadLine();
                 

                   using (var db = new AppDbContext())
                    {
                        db.Departments.Add(department); 
                        db.SaveChanges();
                    }


                    Console.WriteLine("Department added successfully!");
                    
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    Console.WriteLine("Please try again.\n");

                }

                Console.WriteLine("Do you want to exit?");
                Console.WriteLine("Press 1 to exit, 2 to continue...");
                userChoice = int.Parse(Console.ReadLine());

                if (userChoice == 1)
                {
                    Console.WriteLine("Exit...");
                    break;
                }

            }


        }

        public static void EditDepartment()
        {
            try
            {
                Console.Write("Enter Department Id: ");
                int editedDepartmentId = int.Parse(Console.ReadLine());

                using (var db = new AppDbContext())
                {
                    var editedDepartment = db.Departments.Find(editedDepartmentId);
                    if (editedDepartment == null)
                    {
                        Console.WriteLine("Department Not Found");
                        return;
                    }

                    Console.Write(
                        "1- Edit Department Data\n" +
                        "2- Assign Employee to Department\n"
                    );

                    int ifVar = int.Parse(Console.ReadLine());

                    if (ifVar == 1)
                    {
                        Console.Write("Name: ");
                        editedDepartment.Name = Console.ReadLine();

                        db.SaveChanges();
                        Console.WriteLine("Operation completed successfully.");
                    }
                    else if (ifVar == 2)
                    {
                        Console.Write("Employee Id: ");
                        int assignedEmployeeId = int.Parse(Console.ReadLine());

                        var assignedEmployee = db.Employees.Find(assignedEmployeeId);
                        if (assignedEmployee == null)
                        {
                            Console.WriteLine("Employee Not Found");
                            return;
                        }

                        assignedEmployee.DeptId = editedDepartmentId;

                        db.SaveChanges();
                        Console.WriteLine("Operation completed successfully.");
                    }
                }
            }
            catch (Exception ex) {
                Console.WriteLine(ex.Message);
            }
        }

        public static void DisplayDepartment()
        {
            try
            {
                Console.Write("Enter Department Id: ");
                int DepartmentId = int.Parse(Console.ReadLine());

                using (var db = new AppDbContext())
                {
                    var department = db.Departments
                        .Include(d => d.Employees)
                        .FirstOrDefault(d => d.Id == DepartmentId);

                    if (department == null)
                    {
                        Console.WriteLine("Department not found");
                        return;
                    }

                    Console.WriteLine($"Department Id: {department.Id}, Department Name: {department.Name}");
                    Console.WriteLine("Employees: ");

                    if (!department.Employees.Any())
                    {
                        Console.WriteLine("  No employees in this department.");
                    }
                    else
                    {
                        foreach (var employee in department.Employees)
                        {
                            Console.WriteLine($"Employee Id: {employee.Id}, Employee Name: {employee.FName} {employee.LName}, Employee Age: {employee.Age}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        public static void DeleteDepartment() 
        {
            Department deletedDepartment = null; 
            try
            {
                Console.Write("Enter Department Id: ");
                int deletedId = int.Parse(Console.ReadLine());

                using (var db = new AppDbContext())
                {
                    deletedDepartment = db.Departments.Find(deletedId);
                    db.Departments.Remove(deletedDepartment);
                    db.SaveChanges();   
                }

                Console.WriteLine("Department Removed successfully!");
            }
            catch (Exception ex) {
                if (deletedDepartment == null)
                {
                    Console.WriteLine("Department not found.");
                }
                else { Console.WriteLine("Error " + ex.Message); }
                   
            }
        
        
        }

    }
}
