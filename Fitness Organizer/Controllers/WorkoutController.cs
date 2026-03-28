using Fitness_Organizer.Business;
using Fitness_Organizer.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Organizer.Controllers
{
    /// <summary>
    /// Provides operations for managing workout plans, including adding, retrieving, updating, deleting, and listing
    /// all plans.
    /// </summary>
    /// <remarks>This controller acts as a mediator between the application and the underlying business logic
    /// for workout plans. It ensures that operations are performed only when the specified workout plan exists or does
    /// not exist, as appropriate. Exceptions are thrown to indicate invalid operations, such as attempting to add a
    /// duplicate plan or access a non-existent plan.</remarks>
    public class WorkoutController : IController<WorkoutPlan>
    {
        private ICRUD<WorkoutPlan> workoutBusiness;
        

        public WorkoutController()
        {
            this.workoutBusiness = new WorkoutBusiness();
        }

        public WorkoutController(ICRUD<WorkoutPlan> workoutBusiness)
        {
            this.workoutBusiness = workoutBusiness;
        }

        /// <summary>
        /// Adds a new workout plan to the collection.
        /// </summary>
        /// <param name="newPlan">The workout plan to add. Must have a unique identifier.</param>
        /// <exception cref="ArgumentException">Thrown if a workout plan with the same identifier already exists in the collection.</exception>
        public void Add(WorkoutPlan item)
        {
            if (this.workoutBusiness.Get(item) != null)
            {
               throw new ArgumentException("Workout Plan with this ID already exists.");
            }
            
            this.workoutBusiness.Add(item);
        }
        

        /// <summary>
        /// Deletes an existing workout plan from the collection.
        /// </summary>
        /// <param name="findPlan"></param>
        /// <exception cref="ArgumentException"></exception>
        public void Delete(WorkoutPlan findPlan)
        {
            if (this.workoutBusiness.Get(findPlan) == null)
            {
                throw new ArgumentException("Workout Plan not found.");
            }

            this.workoutBusiness.Delete(findPlan);
        }

        /// <summary>
        /// Gets a workout plan from the collection based on the provided identifier.
        /// </summary>
        /// <param name="findPlan"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public WorkoutPlan Get(WorkoutPlan findPlan)
        {
            var plan = workoutBusiness.Get(findPlan);
            if (plan == null)
            {
                throw new ArgumentException("Workout Plan not found.");
            }
            return plan;
        }

        /// <summary>
        /// Lists all workout plans in the collection.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public List<WorkoutPlan> ListAll()
        {
            var list = workoutBusiness.GetAll();
            if (list.Count == 0)
            {
                throw new ArgumentException("The list is empty.");
            }
            return list;
        }

        /// <summary>
        /// Update an existing workout plan in the collection with new information.
        /// </summary>
        /// <param name="findPlan"></param>
        /// <exception cref="ArgumentException"></exception>
        public void Update(WorkoutPlan findPlan)
        {
            if (this.workoutBusiness.Get(findPlan) == null)
            {
               throw new ArgumentException("Workout Plan not found.");
            }
            this.workoutBusiness.Update(findPlan);
        }

    }


}
