using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class DataContext:DbContext
    {
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<TaskVolunteer> Tasks { get; set; }
        public DbSet<Volunteer> Volunteers { get; set; }
        public DbSet<Reflection> Reflections { get; set; }
        public DbSet<Specializations> Specializations {  get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=ChesedDB");
        }

        //static DataContext() {


        //    Tasks = new List<TaskVolunteer>()
        //    {
        //        new TaskVolunteer(){Id=111, Specialize=Specialization.Cleaning, TaskDescription="Cleaning your house", TimeAndDate=new DateTime(2026,1,12,12,30,0), Location="Jerusalem, Yosef Vaiz 3", Status=StatusOptions.Opened},
        //        new TaskVolunteer(){Id=222, Specialize=Specialization.Cooking, TaskDescription="Cooking a tasty meal for lunch", TimeAndDate=new DateTime(2026,2,3,11,16,5), Location="Petach-Tikva, Harishonim 12", Status=StatusOptions.Assigned},
        //        new TaskVolunteer(){Id=333, Specialize=Specialization.Driving, TaskDescription="Driving 10 kids to school in Givat Shaul", TimeAndDate=new DateTime(2025,4,17,10,15,14), Location="Jerusalem, Givat-Shaul 27", Status=StatusOptions.Completed},
        //    };

        //    Volunteers = new List<Volunteer>() 
        //    {

        //        new Volunteer(){Id=1, FullName="", PhoneNumber="", Email="", Specialities=new List<Specialization>()},

        //    };
        //    Volunteers[0].Specialities.Add(Specialization.Baking);
        //    Volunteers[0].Specialities.Add(Specialization.Cooking);
        //    Volunteers[1].Specialities.Add(Specialization.Folding);
        //    Volunteers[1].Specialities.Add(Specialization.Babysitting);
        //    Volunteers[2].Specialities.Add(Specialization.Babysitting);
        //    Volunteers[2].Specialities.Add(Specialization.Cooking);
        //    Volunteers[3].Specialities.Add(Specialization.Folding);
        //    Volunteers[3].Specialities.Add(Specialization.Driving);


        //    Assignments = new List<Assignment>()
        //    {
        //        new Assignment(){VolunteerId=1, TaskId=222, ReportingTime=new DateTime()},
        //        new Assignment(){VolunteerId=2, TaskId=333, ReportingTime=new DateTime()},
        //        new Assignment(){VolunteerId=4, TaskId=444, ReportingTime=new DateTime()},
        //    };
        //}
    }
}
