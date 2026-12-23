using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Reflection
    {
        public int Id { get; set; }
        public string Comment { get; set; }
        public int Stars { get; set; }
        public TaskVolunteer TaskVolunteer { get; set; }
    }
}
