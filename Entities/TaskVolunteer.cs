using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public enum StatusOptions
    {
        Opened, Assigned, Completed
    }
    public class TaskVolunteer
    {
        public int Id { get; init; }
        public int SpecializeId { get; set; }
        public Specializations Specialize { get; set; }
        public string TaskDescription { get; set; }
        public DateTime TimeAndDate { get; set; }
        public string Location { get; set; }
        public StatusOptions Status { get; set; }
        public int? ReflectionId { get; set; }
        public Reflection Reflection { get; set; }
    }
}
