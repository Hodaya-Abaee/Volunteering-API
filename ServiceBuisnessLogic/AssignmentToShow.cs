using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBuisnessLogic
{
    public record AssignmentToShow(int id, string reportingTime, string taskId, string volunteerId, string? reportingFinishedDate);
}
