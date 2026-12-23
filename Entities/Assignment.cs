using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Assignment
    {
        public int Id { get; set; }
        public int VolunteerId { get; init; }
        public int TaskId { get; init; }
        public DateTime ReportingTime { get; set; }

        public DateTime? ReportingFinishedDate { get; set; }
    }
}