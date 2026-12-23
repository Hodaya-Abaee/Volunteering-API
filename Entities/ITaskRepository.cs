using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public interface ITaskRepository
    {
        IEnumerable<TaskVolunteer> GetTasks();
        void AddTask(TaskVolunteer tv);
        void UpdateTask(TaskVolunteer task);
        void DeleteTask(TaskVolunteer task);
        public TaskVolunteer GetTaskById(int id);
    }
}
