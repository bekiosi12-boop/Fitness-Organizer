using Fitness_Organizer.Data.Models;
using Microsoft.EntityFrameworkCore;
using Fitness_Organizer.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Organizer.Business
{
    public class ExerciseBusiness : ICRUD<Exercise>
    {
        private FitnessOrganizerDbContext context;
        private FitnessOrganizerDbContext dbContext;

        public ExerciseBusiness()
        {
        }

        public ExerciseBusiness(FitnessOrganizerDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        /// <summary>
        /// Add exercise to the database. 
        /// </summary>
        /// <param name="item"></param>
        public void Add(Exercise item)
        {
            using (context = new FitnessOrganizerDbContext())
            {
                context.Exercises.Add(item);
                context.SaveChanges();
            }
        }
        /// <summary>
        /// Delete exercise from the database.
        /// </summary>
        /// <param name="item"></param>
        public void Delete(Exercise item)
        {
            using (context = new FitnessOrganizerDbContext())
            {
                var exercise = context.Exercises.Find(item.Id);
                if (exercise != null)
                {
                    context.Exercises.Remove(exercise);
                    context.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Get exercise from the database by its ID.
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public Exercise Get(Exercise item)
        {
            using (context = new FitnessOrganizerDbContext())
            {
                
                return context.Exercises.Where(x => x.Id == item.Id)
                    .Include(x => x.WorkoutPlan).FirstOrDefault();
            }
        }
        /// <summary>
        /// Get all exercises from the database.
        /// </summary>
        /// <returns></returns>

        public List<Exercise> GetAll()
        {
            using (context = new FitnessOrganizerDbContext())
            {
                return context.Exercises.Include(x => x.WorkoutPlan).ToList();
            }
        }

        /// <summary>
        /// Update exercise in the database.
        /// </summary>
        /// <param name="item"></param>
        public void Update(Exercise item)
        {
            using (context = new FitnessOrganizerDbContext())
            {
                var exercise = context.Exercises.Find(item.Id);
                if (exercise != null)
                {
                    context.Entry(exercise).CurrentValues.SetValues(item);
                    context.SaveChanges();
                }
            }
        }
    }
}
