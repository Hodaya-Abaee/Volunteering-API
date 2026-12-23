using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBuisnessLogic
{
    public record TaskToShow(int id, string specialization, string description, string dateTime, string location, string status);
}
