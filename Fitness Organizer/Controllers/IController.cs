using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Organizer.Controllers
{
    /// <summary>
    /// Interface defining the contract for a controller that manages CRUD operations for a specific type T. It provides
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IController<T>
    {
        void Add(T item);
        void Delete(T item);
        T Get(T item);
        void Update(T item);
        List<T> ListAll();
    }
}
