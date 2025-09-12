using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CRUD_Project.Models
{
   public class Employee
    {
        public int Id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public int Age { get; set; }    
        public int? DeptId {  get; set; }

        public virtual Department Department { get; set; }

        public virtual List<ProjectEmployee> EmployeeProjects { get; set; }

    }
}
