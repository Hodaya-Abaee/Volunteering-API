using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public interface ISpecRepository
    {
        List<Specializations> GetAllList();
        Specializations GetSpecById(int id);
    }
}
