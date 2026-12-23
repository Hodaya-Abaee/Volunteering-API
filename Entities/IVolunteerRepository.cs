using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public interface IVolunteerRepository
    {
        IEnumerable<Volunteer> GetVolunteers();
        void AddVolunteer(Volunteer v);
        void UpdateVolunteer(Volunteer volunteer);
        void AddSpeciality(int id, Specializations speciality);
        Volunteer GetVolunteerById(int id);
    }
}