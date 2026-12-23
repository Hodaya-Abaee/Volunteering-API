using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class SpecialityRepository(DataContext dataContext) : ISpecRepository
    {
        public List<Specializations> GetAllList()
        {
            return dataContext.Specializations.ToList();
        }

        public Specializations GetSpecById(int id) => dataContext.Specializations.FirstOrDefault(s => s.Id == id);
    }
}
