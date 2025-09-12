using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Project.Models
{
    public class Project
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public string? Location { get; set; }

        public string? City { get; set; }

        public virtual List<ProjectEmployee> ProjectEmployees { get; set; }



    }
}
