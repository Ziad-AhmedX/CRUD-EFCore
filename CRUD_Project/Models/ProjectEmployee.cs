using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Project.Models
{
   public class ProjectEmployee
    {
        public int EmpId {get; set; } 

        public int ProjId { get; set; } 

        public int? WorkHours {  get; set; } 

        public virtual Employee Employee { get; set; }  

        public virtual Project Project{ get; set; }

    }
}
