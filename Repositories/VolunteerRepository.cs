using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class VolunteerRepository(DataContext dataContext) : IVolunteerRepository
    {
        //DataContext dataContext=new DataContext();
        public IEnumerable<Volunteer> GetVolunteers() => dataContext.Volunteers.Include(v => v.Specialities).ToList();
        public void AddVolunteer(Volunteer v)
        {
            dataContext.Volunteers.Add(v);
            dataContext.SaveChanges();
        }
        public void UpdateVolunteer(Volunteer volunteer)
        {
            var volunteerToUpdate = dataContext.Volunteers.FirstOrDefault(v => v.Id == volunteer.Id);
            volunteerToUpdate.FullName = volunteer.FullName;
            volunteerToUpdate.PhoneNumber = volunteer.PhoneNumber;
            volunteerToUpdate.Email = volunteer.Email;
            volunteerToUpdate.Specialities = volunteer.Specialities;
            dataContext.SaveChanges();
        }


        public void AddSpeciality(int id, Specializations speciality)
        {
            var volunteer =
            dataContext.Volunteers.Include(v => v.Specialities).FirstOrDefault(v => v.Id == id);

            if (volunteer == null)
                return;

            volunteer.Specialities.Add(speciality);
            dataContext.SaveChanges();
        }
        public Volunteer GetVolunteerById(int id) => dataContext.Volunteers.Where(v => v.Id == id).Include(v => v.Specialities).FirstOrDefault();
    
    }
}
