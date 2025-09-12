using CRUD_Project.Data;
using CRUD_Project.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Project.Services
{
    public class EmployeeService
    {

        public static void EmployeeHandler()
        {
            bool exit = false;
            while (!exit)
            {
                try
                {
                    int choice = 0;
                    Console.WriteLine("===== Employee Menu =====");
                    Console.WriteLine("1 - Add Employee");
                    Console.WriteLine("2 - Edit Employee");
                    Console.WriteLine("3 - Display Employee");
                    Console.WriteLine("4 - Delete Employee");
                    Console.WriteLine("5 - Exit");
                    Console.Write("Please enter your choice (1-4): ");
                    choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            AddEmployee();
                            break;
                        case 2:
                            EditEmployee();
                            break;
                        case 3:
                            DisplayEmployee();
                            break;
                        case 4:
                            DeleteEmployee();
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

        public static void AddEmployee()
        {
            Employee employee = new Employee();
            while (true)
            {
                int userChoice = 0;
                try
                {
                   

                    Console.Write("First Name: ");
                    employee.FName = Console.ReadLine();

                    Console.Write("Last Name: ");
                    employee.LName = Console.ReadLine();

                    Console.Write("Age: ");
                    employee.Age = int.Parse(Console.ReadLine());


                    
                    Console.WriteLine("Do you want to add a Department Id?");
                    Console.WriteLine("Press 1 to add, 2 to skip.");

                    userChoice = int.Parse(Console.ReadLine());

                    if (userChoice == 1)
                    {
                        Console.Write("Department Id: ");
                        employee.DeptId = int.Parse(Console.ReadLine());
                        
                       
                    }
                    
                    using (var db = new AppDbContext())
                    {
                        db.Employees.Add(employee);
                        db.SaveChanges();
                    }

                    
                    Console.WriteLine("Employee added successfully!");
                    break; 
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

        public static void EditEmployee()
        {
            
            try
            {
                int editedEmployeeId;

                Console.Write("Enter Employee Id: ");
                editedEmployeeId = int.Parse(Console.ReadLine());

                using (var db = new AppDbContext())
                {
                    var editedEmployee = db.Employees.Find(editedEmployeeId);

                    Console.Write(
                        "1- Edit Employee Data\n" +
                        "2- Assign Employee to Department\n" +
                        "3- Assign Employee To Project\n" +
                        "4- remove Employee from Project\n"

                    );

                    int ifVar = int.Parse(Console.ReadLine());

                    // ------------------- 1- Edit Employee Data -------------------
                    if (ifVar == 1)
                    {
                        Console.Write("First Name: ");
                        editedEmployee.FName = Console.ReadLine();

                        Console.Write("Last Name: ");
                        editedEmployee.LName = Console.ReadLine();

                        Console.Write("Age: ");
                        editedEmployee.Age = int.Parse(Console.ReadLine());

                        db.SaveChanges();
                        Console.WriteLine("Operation completed successfully.");
                    }

                    // ------------------- 2- Assign Employee to Department -------------------
                    else if (ifVar == 2)
                    {
                        Console.WriteLine("Department Id: ");
                        editedEmployee.DeptId = int.Parse(Console.ReadLine());

                        db.SaveChanges();
                        Console.WriteLine("Operation completed successfully.");
                    }

                    // ------------------- 3- Assign Employee To Project -------------------
                    else if (ifVar == 3)
                    {
                        int projectId;
                        int? workHours = null; 

                        Console.Write("Enter Project Id: ");
                        projectId = int.Parse(Console.ReadLine());

                        Console.WriteLine("Do you want to add a Work Hours?");
                        Console.WriteLine("Press 1 to add, 2 to skip.");

                        int userChoice = int.Parse(Console.ReadLine());

                        if (userChoice == 1)
                        {
                            Console.Write("Enter Work Hours: ");
                            workHours = int.Parse(Console.ReadLine());
                        }
                       

                        var project = db.Projects.Find(projectId);

                        if (project == null || editedEmployee == null)
                        {
                            Console.WriteLine("Employee or Project not found!");
                            return;
                        }

                        var empProj = new ProjectEmployee
                        {
                            EmpId = editedEmployeeId,
                            ProjId = projectId,
                            WorkHours = workHours
                        };

                        db.projectEmployees.Add(empProj);
                        db.SaveChanges();

                        Console.WriteLine("Operation completed successfully.");
                    }

                    // ------------------- 4- remove Employee from Project -------------------
                    else if (ifVar == 4)
                    {
                        int projectId;

                        Console.Write("Enter Project Id: ");
                        projectId = int.Parse(Console.ReadLine());

                        var empProj = db.projectEmployees
                            .FirstOrDefault(ep => ep.ProjId == projectId && ep.EmpId == editedEmployeeId);

                        if (empProj == null)
                        {
                            Console.WriteLine($"Employee {editedEmployeeId} is not assigned to Project {projectId}.");
                            return;
                        }

                        db.projectEmployees.Remove(empProj);
                        db.SaveChanges();

                        Console.WriteLine("Operation completed successfully.");
                    }
                }
            }
            catch (Exception ex) {
                Console.WriteLine(ex.Message);
            }
            
            }

        public static void DisplayEmployee()
        {
            try
            {
                int employeeId;
                Console.Write("Enter Employee Id: ");
                employeeId = int.Parse(Console.ReadLine());

                using (var db = new AppDbContext())
                {
                    var employee = db.Employees
                        .Include(e => e.Department)
                        .FirstOrDefault(e => e.Id == employeeId);

                    if (employee == null)
                    {
                        Console.WriteLine("Employee not found");
                        return;
                    }

                    var projectsId = db.projectEmployees
                        .Where(ep => ep.EmpId == employeeId)
                        .Select(ep => ep.ProjId)
                        .ToList();

                    List<string> projectsName = new List<string>();
                    foreach (var projectId in projectsId)
                    {
                        Project item = db.Projects.Find(projectId);
                        projectsName.Add(item.Name);
                    }

                    string deptName = employee.Department?.Name ?? "Not in Department";
                    string employeeProjectsname = projectsName.Any()
                        ? string.Join(",", projectsName)
                        : "No Projects";

                    Console.WriteLine($"Id: {employee.Id}" +
                        $", Name: {employee.FName} {employee.LName}" +
                        $", Age: {employee.Age}" +
                        $", Department Id: {employee.DeptId}" +
                        $", Department Name: {deptName}" +
                        $", Projects: {employeeProjectsname}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        public static void DeleteEmployee()
        {
            Employee deletedEmployee = null;
            try
            {
                Console.Write("Enter Department Id: ");
                int deletedId = int.Parse(Console.ReadLine());

                using (var db = new AppDbContext())
                {
                    deletedEmployee = db.Employees.Find(deletedId);
                    db.Employees.Remove(deletedEmployee);
                    db.SaveChanges();
                }

                Console.WriteLine("Department Removed successfully!");
            }
            catch (Exception ex)
            {
                if (deletedEmployee == null)
                {
                    Console.WriteLine("Department not found.");
                }
                else { Console.WriteLine("Error " + ex.Message); }

            }


        }
    }
}
