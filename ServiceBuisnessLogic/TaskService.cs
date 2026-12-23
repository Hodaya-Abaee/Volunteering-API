using Entities;
using Microsoft.Identity.Client;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ServiceBuisnessLogic
{
    public class TaskService(ITaskRepository repoT, ISpecRepository specR)
    {
        //TaskRepository repoT = new TaskRepository(); //יצירת משתנה מסוג הרפוזיטורי
        //List<TaskVolunteer> tasks= new List<TaskVolunteer>(); //יצירת רשימה לשמירת כל המשימות (כולל השדות שלא הוצגו בטאסק טו אד 

        //כשנרצה להציג את כל המשימות API שנפעיל אותה ב  GET פונקציית
        //? TASK REPOSITORY  למה לא מספיקה הפונקציה שב
        //כיון שאני רוצה להציג את הנתונים בתור מחרוזות בצורה יפה
        //service כלומר יש כאן תקינות מסויימת שצריך לעשות וזהו תפקיד ה 
        //לפיכך:
        //ניצור פונקציה שמציגה את כל המשימות, כלומר מחזירה רשימה של משימות
        //באמצעות המשתנה מסוג הרפוזיטורי אני מכניסה את הרשימה שחוזרת לי משם לתוך משתנה חדש
        //ועל הרשימה הזו אני עובדת כלומר משפצת אותה
        //TASK TO SHOW בנוסף יצירת רשימה נוספת מסוג 
        //כיון שזה מה שאני רוצה להציג בסופו של דבר
        //עוברת על כל משימה ברשימת המשימות
        //יצירת משתנים רלוונטיים מסוג מחרוזות
        //מוסיפה אותם לרשימה של ההצגה הסופית ושולחת את כל הפרמטרים הרלוונטיים
        //מחזירה את הרשימה להצגה
        //בהצלחה!
        public List<TaskToShow> GetAllTasksFromService(string? sortBy, string? speciality, string? dateTask, string? location)
        {
            var tasks = repoT.GetTasks();
            if (speciality != null)
                tasks = tasks.Where(t => t.Specialize.ToString() == speciality);
            if (dateTask != null)
                tasks = tasks.Where(t => t.TimeAndDate.Equals(dateTask));
            if (location != null)
                tasks = tasks.Where(t => t.Location.Contains(location));
            if (sortBy != null)
            {
                if (sortBy.Contains("date"))
                    tasks = tasks.OrderBy(tasks => tasks.TimeAndDate);
                if (sortBy.Contains("city"))
                    tasks = tasks.OrderBy(task => task.Location[0]);
            }
            List<TaskToShow> taskToShows = new List<TaskToShow>();

            foreach (var task in tasks)
            {
                string specializationToString = task.Specialize.Name;
                string dateTimeToString = task.TimeAndDate.ToString();
                string statusToString = task.Status.ToString();
                taskToShows.Add(new TaskToShow(task.Id, specializationToString, task.TaskDescription, dateTimeToString, task.Location, statusToString));
            }
            return taskToShows;
        }



        //בהוספהAPIפונקציה שנפעיל אותה ב
        public void Add(TaskToAdd taskToAdd)
        {
            if (taskToAdd.TaskDescription.Length > 10 && taskToAdd.TaskDescription.Length < 30)
            {
                //אם הכל תקין אז יצירת משתנה מסוג המחלקה
                //ואחכ הוספתו למסד נתונים שנמצא ב repository 
                TaskVolunteer taskVolunteer = new TaskVolunteer() { TimeAndDate = taskToAdd.TimeAndDate, Location = taskToAdd.Location, TaskDescription = taskToAdd.TaskDescription, Status = StatusOptions.Opened, SpecializeId= PutSpecialize(taskToAdd)};
                repoT.AddTask(taskVolunteer);
            }
            else
            {
                throw new Exception("The description should be between 10 and 30 letters.");
            }
        }

        //יצירת פונקיה
        //שבודקת לפי התיאור משימה שקיבלתי לאיזה תחום היא נכנסת
        //יצירת רשימה חדשה שמכילה את רשימת התחומים שלי
        //הרשימה מסוג מחרוזת
        //הורדת הING בסוף כל מילה
        // מעבר על התיאור של המשימה ובדיקה על כל מילה האם היא מופיעה ברשימה של המילים ללא ING
        //הפונקציה מחזירה את התחום המדובר מסוג הENUM של ההתמחויות
        // AI בהמשך כדאי לשלב... 
        public int PutSpecialize(TaskToAdd taskToAdd)
        {
            var skills = specR.GetAllList();
            for (int i = 0; i < skills.Count; i++)
            {
                if (skills[i].Name.Substring(skills[i].Name.Length - 4, 3) == "ing")
                    skills[i].Name = skills[i].Name.Substring(0, skills[i].Name.Length - 3);
            }
            Console.WriteLine(skills);
            for (int i = 0; i < skills.Count; i++)
            {
                if (taskToAdd.TaskDescription.Contains(skills[i].Name.ToLower()))
                    return skills[i].Id;
            }
            return 8;
        }


        //פונקציית עדכון
        //API מקבלים עצם מסוג המשימה שאני רוצה לשנות עם כל הערכים מה
        //IDיוצרת עצם שמקבל מהרפוזיטורי את המשימה על ידי ה   
        //NULL בודקת האם הוא 
        //רק אם השדות אינם ריקים הכנס לתוך המשתנה שיצרנו את הערכים של המשימה שיקבלנו
        //לאחר מכן מזמנת את פונקציית העדכון ברפוזיטורי כשאני שולחת את המשתנה החדש שיצרתי
        public void UpdateTask(int id, UpdateTaskDto taskToUpdate)
        {
            var updatedTask = repoT.GetTaskById(id);
            if (updatedTask == null)
            {
                throw new Exception("task not found, please try again.");
            }
            if (taskToUpdate.description != null)
                updatedTask.TaskDescription = taskToUpdate.description;
            if (taskToUpdate.dateTime != null)
                updatedTask.TimeAndDate = DateTime.Parse(taskToUpdate.dateTime);
            if (taskToUpdate.location != null)
                updatedTask.Location = taskToUpdate.location;
            if (taskToUpdate.status != null)
                updatedTask.Status = (StatusOptions)Enum.Parse(typeof(StatusOptions), taskToUpdate.status, true);
            if (taskToUpdate.speciality != null)
            {
                // Allow speciality to be provided either as an id ("3") or as a name ("plumbing").
                if (int.TryParse(taskToUpdate.speciality, out var specId))
                {
                    updatedTask.SpecializeId = specId;
                    updatedTask.Specialize = specR.GetAllList().FirstOrDefault(s => s.Id == specId);
                }
                //////////////////
                else
                {
                    var spec = specR.GetAllList()
                                .FirstOrDefault(s => string.Equals(s.Name, taskToUpdate.speciality, StringComparison.OrdinalIgnoreCase));
                    if (spec != null)
                    {
                        updatedTask.SpecializeId = spec.Id;
                        updatedTask.Specialize = spec;
                    }
                    else
                    {
                        throw new Exception($"Speciality '{taskToUpdate.speciality}' was not found.");
                    }
                }
            }
            repoT.UpdateTask(updatedTask);
        }

        public TaskToShow GetById(int id)
        {
            var t= repoT.GetTaskById(id);
            string specializationToString = t.Specialize.Name.ToString();
            string dateTimeToString = t.TimeAndDate.ToString();
            string statusToString = t.Status.ToString();
            return new TaskToShow(id, specializationToString,t.TaskDescription, dateTimeToString, t.Location, statusToString);
        }

        public IEnumerable<TaskToShow> GetAllOpenedTasks()
        {
            var openTasks = repoT.GetTasks().Where(x => x.Status == StatusOptions.Opened);
            List<TaskToShow> taskToShows = new List<TaskToShow>();

            foreach (var task in openTasks)
            {
                string specializationToString = task.Specialize.Name.ToString();
                string dateTimeToString = task.TimeAndDate.ToString();
                string statusToString = task.Status.ToString();
                taskToShows.Add(new TaskToShow(task.Id, specializationToString, task.TaskDescription, dateTimeToString, task.Location, statusToString));
            }
            return taskToShows;
        }

        public void UpdateTaskStatus(int id, string status)
        {
            UpdateTask(id, new UpdateTaskDto(id.ToString(), null, null, status));
        }

        //public IEnumerable<TaskToShow> FilterTasks(string? speciality, string? dateTask, string? location)
        //{
        //   var tasks=repoT.GetTasks();
        //    if(speciality != null)
        //        tasks=tasks.Where(t=>t.Specialize.ToString() == speciality);
        //    if(dateTask != null)
        //        tasks=tasks.Where(t=>t.TimeAndDate.Equals(dateTask));
        //    if(location != null)
        //        tasks=tasks.Where(t=>t.Location.Contains(location));
        //    List<TaskToShow> taskToShows = new List<TaskToShow>();

        //    foreach (var task in tasks)
        //    {
        //        string specializationToString = task.Specialize?.Name ?? task.SpecializeId.ToString();
        //        string dateTimeToString = task.TimeAndDate.ToString();
        //        string statusToString = task.Status.ToString();
        //        taskToShows.Add(new TaskToShow(task.Id, specializationToString, statusToString, dateTimeToString, task.Location, statusToString));
        //    }
        //    return taskToShows;

        //}
    }
}
