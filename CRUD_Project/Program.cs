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

