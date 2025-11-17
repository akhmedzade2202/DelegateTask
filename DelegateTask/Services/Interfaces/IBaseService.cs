using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateTask.Service.Interfaces
{
    internal interface IBaseService<T>
    {
        List<T> GetAll();
        T GetById(int id);
        void Delete(int id);
        List<T> Search(string value);

    }
}
