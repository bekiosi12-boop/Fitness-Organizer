using Fitness_Organizer.Data.Models;
using Microsoft.EntityFrameworkCore;
using Fitness_Organizer.Data;
using Fitness_Organizer.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Organizer.Business
{
    public class WorkoutBusiness : ICRUD<WorkoutPlan>
    {
        private FitnessOrganizerDbContext _context;
        private FitnessOrganizerDbContext dbContext;

        public WorkoutBusiness()
        {
        }

        public WorkoutBusiness(FitnessOrganizerDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        /// <summary>
        /// Add new workout plan to the database
        /// </summary>
        /// <param name="item"></param>
        public void Add(WorkoutPlan item)
        {
            using (_context = new FitnessOrganizerDbContext())
            {
                _context.WorkoutPlans.Add(item);
                _context.SaveChanges();
            }
        }
        /// <summary>
        /// Delete workout plan from the database
        /// </summary>
        /// <param name="item"></param>
        public void Delete(WorkoutPlan item)
        {
            using (_context = new FitnessOrganizerDbContext())
            {
                _context.WorkoutPlans.Remove(item);
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Get workout plan from the database by id, including its exercises
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public WorkoutPlan Get(WorkoutPlan item)
        {
            using (_context = new FitnessOrganizerDbContext())
            {
                return _context.WorkoutPlans
            .Include(x => x.Exercises)
            .FirstOrDefault(x => x.Id == item.Id);
            }
        }

        /// <summary>
        /// List all workout plans from the database.
        /// </summary>
        /// <returns></returns>
        public List<WorkoutPlan> GetAll()
        {
            using (_context = new FitnessOrganizerDbContext())
            {
                return _context.WorkoutPlans.Include(x => x.Exercises).ToList();
            }
        }

        /// <summary>
        /// Update workout plan in the database by id.
        /// </summary>
        /// <param name="item"></param>
        public void Update(WorkoutPlan item)
        {
            using (_context = new FitnessOrganizerDbContext())
            {
                var existingPlan = _context.WorkoutPlans.Find(item.Id);
                if (existingPlan != null)
                {
                    existingPlan.Name = item.Name;
                    existingPlan.Difficulty = item.Difficulty;
                    _context.SaveChanges();
                }
            }
        }
    }
}

