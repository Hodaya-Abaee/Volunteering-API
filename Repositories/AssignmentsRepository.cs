using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class AssignmentsRepository(DataContext dataContext) : IAssignmentRepository
    {
        public List<Assignment> GetAssignments() => dataContext.Assignments.ToList();
        public Assignment GetById(int idV, int idT) => dataContext.Assignments.FirstOrDefault(a => a.TaskId == idT && a.VolunteerId == idV);
        public void AddAssignment(Assignment a) { dataContext.Assignments.Add(a); dataContext.SaveChanges(); }
        public void UpdateAssignment(Assignment assignment)
        {
            var assignmentToUpdate = dataContext.Assignments.FirstOrDefault(a => a.TaskId == assignment.TaskId && a.VolunteerId == assignment.VolunteerId);
            assignmentToUpdate.ReportingTime = assignment.ReportingTime;
            assignmentToUpdate.ReportingFinishedDate = assignment.ReportingFinishedDate;
            dataContext.SaveChanges();
        }
        public void DeleteAssignment(Assignment assignment) => dataContext.Assignments.Remove(assignment);
    }
}
