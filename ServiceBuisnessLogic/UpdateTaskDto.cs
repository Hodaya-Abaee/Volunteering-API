using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBuisnessLogic
{
    public record UpdateTaskDto (string? description=null, string? dateTime = null, string? location = null, string? status = null, string? speciality = null);
}
