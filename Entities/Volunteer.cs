using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    //public enum Specialization
    //{
    //    Babysitting, Cooking, Driving, Ironing, Folding, Baking, Cleaning, Unknown
    //}
    public class Volunteer
    {
        public int Id { get; init; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public List<Specializations> Specialities { get; set; } = new();
    }
}
