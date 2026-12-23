using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBuisnessLogic
{
    public class AssignmentService(IAssignmentRepository repoAs, IVolunteerRepository repoV, ITaskRepository repoT, ISpecRepository repoS)
    {
        public List<AssignmentToShow> GetAllAssignmentsFromService(string? sortBy = null)
        {
            var assignments = repoAs.GetAssignments();
            if (sortBy != null)
            {
                if (sortBy.Contains("date"))
                    assignments = assignments.OrderBy(assignment => assignment.ReportingTime).ToList();
            }
            List<AssignmentToShow> assignmentsToShow = new List<AssignmentToShow>();

            string dateToShow;
            var sentinel = new DateTime(2000, 1, 1);
            foreach (var assignment in assignments)
            {
                if (assignment.ReportingFinishedDate.HasValue && assignment.ReportingFinishedDate.Value != sentinel)
                {
                    dateToShow = assignment.ReportingFinishedDate.Value.ToString();
                }
                else
                {
                    dateToShow = "---";
                }

                assignmentsToShow.Add(new AssignmentToShow(assignment.Id, assignment.ReportingTime.ToString(), assignment.TaskId.ToString(), assignment.VolunteerId.ToString(), dateToShow));
            }
            return assignmentsToShow;
        }

        public AssignmentToShow GetById(int idV, int idT)
        {
            var a = repoAs.GetById(idV, idT);
            if (a == null)
                throw new Exception($"Assignment with id {idV} and task id {idT} not found");
            var sentinel = new DateTime(2000, 1, 1);
            string dateToShow = (a.ReportingFinishedDate.HasValue && a.ReportingFinishedDate.Value != sentinel) ? a.ReportingFinishedDate.Value.ToString() : "---";
            AssignmentToShow ats = new(idV, a.ReportingTime.ToString(), a.TaskId.ToString(), a.VolunteerId.ToString(), dateToShow);
            return ats;
        }

        public AssignmentToShow AddAssignment(AssignmentToAdd assignmentToAdd)
        {
            if ((assignmentToAdd == null) || (assignmentToAdd.VolunteerId == null) || (assignmentToAdd.TaskId == null))
            {
                throw new Exception("Please fill in all required fields ");
            }

            if (!ValidVolunteerID(int.Parse(assignmentToAdd.VolunteerId)))
            {
                throw new Exception("Invalid volunteer ID");
            }
            if (!ValidTaskID(int.Parse(assignmentToAdd.TaskId)))
            {
                throw new Exception("Invalid task ID");
            }

            //בדיקת תקינות שהמשימה פתוחה
            var task = repoT.GetTaskById(int.Parse(assignmentToAdd.TaskId));
            if (task.Status != StatusOptions.Opened)
            {
                throw new Exception("The task is not open for assignment");
            }

            //בדיקה שלרשימת ההתמחויות של המתנדב שלי יש את ההתמחות הנדרשת למשימה
            //אלא אם כן ההתמחות למשימה היא לא ידועה ואז אין צורך בבדיקת תקינות הזו
            var specId = repoT.GetTaskById(int.Parse(assignmentToAdd.TaskId)).SpecializeId;
            var spec = repoS.GetSpecById(specId);

            if ((spec != null) && (spec.Name != "Unknown"))
            {
                var volunteerSpecs = repoV.GetVolunteerById(int.Parse(assignmentToAdd.VolunteerId)).Specialities;
                if (!volunteerSpecs.Contains(spec))
                {
                    throw new Exception("The volunteer does not have the required specialization for this task");
                }
            }
            task.Status = StatusOptions.Assigned;
            Assignment assignment = new Assignment() { VolunteerId = int.Parse(assignmentToAdd.VolunteerId), TaskId = int.Parse(assignmentToAdd.TaskId), ReportingTime = DateTime.Now };
            repoAs.AddAssignment(assignment);
            return new AssignmentToShow(assignment.Id, assignment.ReportingTime.ToString(), assignment.TaskId.ToString(), assignment.VolunteerId.ToString(), "---");
        }

        public bool ValidVolunteerID(int volunteerId)
        {
            if (repoV.GetVolunteerById(volunteerId) == null)
                return false;
            return true;
        }

        public bool ValidTaskID(int taskId)
        {
            if (repoT.GetTaskById(taskId) == null)
                return false;
            return true;
        }
        
        public void UpdateAssignment(int idV, int idT, AssignmentToUpdate atu)
        {
            var assignment = repoAs.GetById(idV, idT);
            if (assignment == null)
            {
                throw new Exception($"Assignment with volunteer id {idV} and task id {idT} not found");
            }

            if (atu.ReportingFinishedDate != null)
            {
                //בדיקה שתאריך סיום נמצא אחרי תאריך לקיחת שיבוץ
                if (DateTime.Parse(atu.ReportingFinishedDate) <= assignment.ReportingTime)
                {
                    //הכנסת תאריך סיום
                    //ושינוי סטטוס המשימה לסטטוס הושלם
                    assignment.ReportingFinishedDate = DateTime.Parse(atu.ReportingFinishedDate);
                    var task = repoT.GetTaskById(idT);
                    task.Status = StatusOptions.Completed;
                }
                else
                {
                    throw new Exception("The reporting finished date must be after the reporting time");
                }
            }
            repoAs.UpdateAssignment(assignment);
        }
    }
}
