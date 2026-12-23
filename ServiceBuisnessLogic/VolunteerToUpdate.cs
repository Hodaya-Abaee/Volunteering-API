using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBuisnessLogic
{
    public record VolunteerToUpdate(string? fullName = null, string? email = null);
    // List<string>? spec = null
}