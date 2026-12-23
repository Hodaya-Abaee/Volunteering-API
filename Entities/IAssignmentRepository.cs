using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public interface IAssignmentRepository
    {
        List<Assignment> GetAssignments();
        void AddAssignment(Assignment a);
        void UpdateAssignment(Assignment assignment);
        void DeleteAssignment(Assignment assignment);
        Assignment GetById(int idV, int idT);
    }
}
