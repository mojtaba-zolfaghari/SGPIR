using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGPIR.Application.UnitOfWork
{
    //beacuse it is just live test i just write interface so you can find out i need to implement this but i do not have time 
    public interface IUnitOfWork
    {
        Task SaveChangesAsync();
    }
}
