using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class TaskRepository(DataContext dataContext):ITaskRepository
    {
        //DataContext dataContext = new DataContext();

        public IEnumerable<TaskVolunteer> GetTasks() => dataContext.Tasks.Include(t=>t.Specialize);
        public void AddTask(TaskVolunteer tv) { 
            dataContext.Tasks.Add(tv); 
            dataContext.SaveChanges();
        }
        public void UpdateTask(TaskVolunteer task)
        {
            var taskToUpdate = dataContext.Tasks.FirstOrDefault(t => t.Id == task.Id);
            taskToUpdate.Specialize = task.Specialize;
            taskToUpdate.TaskDescription = task.TaskDescription;
            taskToUpdate.TimeAndDate = task.TimeAndDate;
            taskToUpdate.Location = task.Location;
            taskToUpdate.Status = task.Status;
            dataContext.SaveChanges();
        }
        public void DeleteTask(TaskVolunteer task) => dataContext.Tasks.Remove(task);

        public TaskVolunteer GetTaskById(int id) => dataContext.Tasks.Where(t => t.Id == id).Include(t => t.Specialize).FirstOrDefault();
            
    }
}