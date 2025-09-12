using CRUD_Project.Data;
using CRUD_Project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Project.Services
{
    public class ProjectService
    {

        public static void ProjectHandler()
        {
            bool exit = false;
            while (!exit)
            {
                try
                {
                    int choice = 0;
                    Console.WriteLine("===== Project Menu =====");
                    Console.WriteLine("1 - Add Project");
                    Console.WriteLine("2 - Edit Project");
                    Console.WriteLine("3 - Display Project");
                    Console.WriteLine("4 - Delete Project");
                    Console.WriteLine("5 - Exit");
                    Console.Write("Please enter your choice (1-5): ");
                    choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            AddProject();
                            break;
                        case 2:
                            EditProject();
                            break;
                        case 3:
                            DisplayProject();
                            break;
                        case 4:
                            DeleteProject();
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
    
        
        public static void AddProject()
        {
            Project project = new Project();
            while (true)
            {
                int userChoice = 0;
                try
                {
                    Console.Write("ID: ");
                    project.Id = int.Parse(Console.ReadLine());

                    Console.Write("Name: ");
                    project.Name = Console.ReadLine();

                   
                    Console.WriteLine("Do you want to add a Project Location?");
                    Console.WriteLine("Press 1 to add, 2 to skip.");
                   userChoice = int.Parse(Console.ReadLine());

                    if (userChoice == 1)
                    {
                        Console.Write("Project Location: ");
                        project.Location = Console.ReadLine();
                        userChoice = 0; 
                    }

                    Console.WriteLine("Do you want to add a Project City?");
                    Console.WriteLine("Press 1 to add, 2 to skip.");
                    userChoice = int.Parse(Console.ReadLine());

                    if (userChoice == 1)
                    {
                        Console.Write("Project City: ");
                        project.Location = Console.ReadLine();
                    }

                

                   

                    using (var db = new AppDbContext())
                    {
                        db.Projects.Add(project);
                        db.SaveChanges();
                    }


                    Console.WriteLine("project  added successfully!");
                   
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

        public static void EditProject()
        {
            try
            {
                int editedProjectId;

                Console.Write("Enter Project Id: ");
                editedProjectId = int.Parse(Console.ReadLine());

                using (var db = new AppDbContext())
                {
                    var editedProject = db.Projects.Find(editedProjectId);
                    if (editedProject == null) 
                    {
                        Console.WriteLine("Project not found");
                        return; 
                    }

                    Console.WriteLine(

                        "1- Edit Employee Data\n" +
                        "2- Assign Employee To Project\n" 
    
                    );

                    int ifVar = int.Parse(Console.ReadLine());

                    // ------------------- 1- Edit Project Data -------------------
                    if (ifVar == 1)
                    {
                        Console.Write("Name: ");
                        editedProject.Name = Console.ReadLine();

                        Console.Write("Location: ");
                        editedProject.Location = Console.ReadLine();

                        Console.Write("City: ");
                        editedProject.City = (Console.ReadLine());

                        db.SaveChanges();
                        Console.WriteLine("Operation completed successfully.");
                    }

                    // ------------------- 2- Assign Employee To Project -------------------
                    else if (ifVar == 2)
                    {
                        int projectId;
                        int? workHours = null; 

                        Console.Write("Enter employee Id: ");
                        projectId = int.Parse(Console.ReadLine());



                        int userChoice = int.Parse(Console.ReadLine());

                        if (userChoice == 1)
                        {
                            Console.Write("Enter Work Hours: ");
                            workHours = int.Parse(Console.ReadLine());
                        }


                    

                        var assignedemployee = db.Projects.Find(projectId);

                        if (editedProject == null || assignedemployee == null)
                        {
                            Console.WriteLine("Employee or Project not found!");
                            return;
                        }

                        var empProj = new ProjectEmployee
                        {
                            EmpId = projectId,
                            ProjId = editedProjectId,
                            WorkHours = workHours
                        };

                        db.projectEmployees.Add(empProj);
                        db.SaveChanges();

                        Console.WriteLine("Operation completed successfully.");
                    }

                   
             
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }


        public static void DisplayProject()
        {
            try
            {
                int projectId;
                Console.Write("Enter Project Id: ");
                projectId = int.Parse(Console.ReadLine());

                using (var db = new AppDbContext())
                {
                    var project = db.Projects
                        .Include(p => p.ProjectEmployees)
                        .ThenInclude(pe => pe.Employee)
                        .FirstOrDefault(p => p.Id == projectId);

                    if (project == null)
                    {
                        Console.WriteLine("Project not found");
                        return;
                    }

                    var employeesName = project.ProjectEmployees
                        .Select(pe => pe.Employee.FName + " " + pe.Employee.LName)
                        .ToList();

                    string employeeProjectsname = employeesName.Any()
                        ? string.Join(", ", employeesName)
                        : "No Employees Assigned";

                    Console.WriteLine($"Project Id: {project.Id}" +
                        $", Project Name: {project.Name}" +
                        $", Project Location: {project.Location}" +
                        $", Project City: {project.City}" +
                        $"\nEmployees: {employeeProjectsname}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public static void DeleteProject()
        {
            Project deletedProject = null;
            try
            {
                Console.Write("Enter Department Id: ");
                int deletedId = int.Parse(Console.ReadLine());

                using (var db = new AppDbContext())
                {
                    deletedProject = db.Projects.Find(deletedId);
                    db.Projects.Remove(deletedProject);
                    db.SaveChanges();
                }

                Console.WriteLine("Department Removed successfully!");
            }
            catch (Exception ex)
            {
                if (deletedProject == null)
                {
                    Console.WriteLine("Department not found.");
                }
                else { Console.WriteLine("Error " + ex.Message); }

            }


        }
    }
}
