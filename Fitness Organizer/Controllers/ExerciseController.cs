using Fitness_Organizer.Business;
using Fitness_Organizer.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Organizer.Controllers
{
    public class ExerciseController : IController<Exercise>
    {
        private ICRUD<Exercise> exerciseBusiness;
        

        public ExerciseController()
        {
            this.exerciseBusiness = new ExerciseBusiness();
        }


        /// <summary>
        /// Contructor that allows for dependency injection of an ICRUD<Exercise> implementation.
        /// </summary>
        /// <param name="object"></param>
        public ExerciseController(ICRUD<Exercise>exerciseBusiness)
        {
            this.exerciseBusiness = exerciseBusiness;
        }

        /// <summary>
        /// Adds a new exercise to the system. Throws an exception if an exercise with the same ID already exists.
        /// </summary>
        /// <param name="item"></param>
        /// <exception cref="ArgumentException"></exception>
        public void Add(Exercise item)
        {
            if (this.exerciseBusiness.Get(item) != null)
            {

                throw new ArgumentException("Exercise with this ID already exists.");
            }
           this.exerciseBusiness.Add(item);
        }

        /// <summary>
        /// Deletes an existing exercise from the system. Throws an exception if the exercise is not found.
        /// </summary>
        /// <param name="item"></param>
        /// <exception cref="ArgumentException"></exception>
        public void Delete(Exercise item)
        {
            if (this.exerciseBusiness.Get(item) == null)
            {
                throw new ArgumentException("Exercise not found.");
            }
            this.exerciseBusiness.Delete(item);
        }

        public Exercise Get(Exercise item)
        {
            var result = this.exerciseBusiness.Get(item);
            if (result == null)
            {
                throw new ArgumentException("Exercise not found.");
            }
            return result;
        }

        /// <summary>
        /// Lists all exercises in the system. Throws an exception if no exercises are found.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public List<Exercise> ListAll()
        {
            var list = this.exerciseBusiness.GetAll();
            if (list.Count == 0)
            { 
                throw new ArgumentException("No exercises found."); 
            }
            return list;
        }

        /// <summary>
        /// Updates an existing exercise in the system. Throws an exception if the exercise is not found.
        /// </summary>
        /// <param name="item"></param>
        /// <exception cref="ArgumentException"></exception>
        public void Update(Exercise item)
        {
            if (this.exerciseBusiness.Get(item) == null)
            {
                throw new ArgumentException("Exercise not found.");
            }
            this.exerciseBusiness.Update(item);
        }
    }
}
