using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBuisnessLogic
{
    public record VolunteerToAdd(string fullName, string phoneNumber, string email, List<string> specialities);
}
