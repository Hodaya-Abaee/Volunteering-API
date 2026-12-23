using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBuisnessLogic
{
    public class VolunteerService(IVolunteerRepository repoV, ISpecRepository specR)
    {
        public List<VolunteerToShow> GetAllVolunteersFromService(string? sortBy = null)
        {
            var volunteers = repoV.GetVolunteers();
            if (sortBy != null)
            {
                if (sortBy.Contains("name"))
                    volunteers = volunteers.OrderBy(volunteer => volunteer.FullName);
            }
            List<VolunteerToShow> volunteersToShow = new List<VolunteerToShow>();

            foreach (var volunteer in volunteers)
            {
                volunteersToShow.Add(new VolunteerToShow(volunteer.Id, volunteer.FullName, volunteer.Email, ShowSpecialities(volunteer.Id)));
            }
            return volunteersToShow;
        }

        public List<string> ShowSpecialities(int id)
        {
            var volunteers = repoV.GetVolunteers();
            List<string> volunteersToShow = new List<string>();
            int i = 0;
            foreach (var volunteer in volunteers)
            {
                if (volunteer.Id == id)
                {
                    for (i = 0; i < volunteer.Specialities.Count; i++)
                    {
                        volunteersToShow.Add(volunteer.Specialities[i].ToString());
                    }
                }
            }
            return volunteersToShow;
        }

        public VolunteerToShow GetById(int id)
        {
            var v = repoV.GetVolunteerById(id);

            if (v == null)
                throw new Exception($"Volunteer with id {id} not found");

            VolunteerToShow vts = new(id, v.FullName, v.Email, ShowSpecialities(id));
            return vts;
        }

        public VolunteerToShow AddVolunteer(VolunteerToAdd volunteerToAdd)
        {
            if ((volunteerToAdd != null) && (volunteerToAdd.fullName.Length > 0) && (volunteerToAdd.phoneNumber.Length > 0) && (volunteerToAdd.email.Length > 0))
            {
                Volunteer v = new Volunteer() { FullName = volunteerToAdd.fullName, PhoneNumber = volunteerToAdd.phoneNumber, Email = volunteerToAdd.email, Specialities = TurnToSpeciality(volunteerToAdd.specialities) };
                repoV.AddVolunteer(v);
                return new VolunteerToShow(v.Id, v.FullName, v.Email, ShowSpecialities(v.Id));
            }
            else
            {
                throw new Exception("Invalid input");
            }
        }

        public List<Specializations> TurnToSpeciality(List<string> specializations)
        {
            List<Specializations> result = new List<Specializations>();
            List<Specializations> specList = specR.GetAllList();
            foreach (var spec in specializations)
            {
                foreach (var s in specList)
                {
                    if (spec == s.Name)
                        result.Add(s);
                }
            }
            return result;
        }


        //id חיפוש המתנדב על ידי 
        //ושמירתו בתוך משתנה
        //ואז מתבצעת העדכון-על המשתנה שיצרתי
        //לאחר מכן מזמנת את פונקציית העדכון ברפוזיטורי כשאני שולחת את המשתנה החדש שיצרתי
        public void UpdateVolunteer(int id, VolunteerToUpdate volunteerToUpdate)
        {
            var updatedVolunteer = repoV.GetVolunteerById(id);
            if (updatedVolunteer == null)
            {
                throw new Exception("volunteer not found, please try again.");
            }
            if (volunteerToUpdate.fullName != null)
                updatedVolunteer.FullName = volunteerToUpdate.fullName;
            if (volunteerToUpdate.email != null)
                updatedVolunteer.Email = volunteerToUpdate.email;

            repoV.UpdateVolunteer(updatedVolunteer);
        }

        public void UpdateVolunteerSpec(int id, string spec)
        {
            var updatedVolunteer = repoV.GetVolunteerById(id);
            if (updatedVolunteer == null)
            {
                throw new Exception("volunteer not found, please try again.");
            }
            var specList = specR.GetAllList();
            Specializations specializations = new Specializations();
            foreach (var specialization in specList)
            {
                if (specialization.Name.Equals(spec))
                {
                    specializations = specialization;
                    break;
                }
            }
            updatedVolunteer.Specialities.Add(specializations);
            repoV.UpdateVolunteer(updatedVolunteer);
        }
    }
}
