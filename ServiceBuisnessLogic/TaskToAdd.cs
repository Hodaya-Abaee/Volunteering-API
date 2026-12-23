using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBuisnessLogic
{
   //בהוספת משימה בפוסט אז אני רוצה שישנה לי רק את שלושת השדות הללו ושאר השדות משתנים אוטומתית
    public record TaskToAdd(string TaskDescription, DateTime TimeAndDate, string Location);
}
