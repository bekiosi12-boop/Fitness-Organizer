using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Organizer.Business
{
    /// <summary>
    /// ICRUD is a generic interface that defines the basic operations for Create, Read, Update, and Delete (CRUD) functionality on a specified type T. 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ICRUD<T>
    {
        void Add(T item);
        void Update(T item);
        void Delete(T item);
        T Get(T item);
        List<T> GetAll();
    }
}
