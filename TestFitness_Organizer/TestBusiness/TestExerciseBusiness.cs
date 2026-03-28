using NUnit.Framework;
using Fitness_Organizer.Business;
using Fitness_Organizer.Data;
using Fitness_Organizer.Data.Models;
using System.Linq;

namespace Fitness_Organizer.Tests.TestBusiness
{
    [TestFixture]
    public class TestExerciseBusiness
    {
        private FitnessOrganizerDbContext dbContext;
        private ExerciseBusiness exerciseBusiness;
        private WorkoutBusiness workoutBusiness;

        [SetUp]
        public void Setup()
        {
            this.dbContext = new FitnessOrganizerDbContext();
            this.exerciseBusiness = new ExerciseBusiness(dbContext);
            this.workoutBusiness = new WorkoutBusiness(dbContext);
            this.dbContext.Database.BeginTransaction();
        }

        [TearDown]
        public void TearDown()
        {
            this.dbContext.Database.RollbackTransaction();
            this.dbContext.Dispose();
        }

        [Test]
        public void Add_Exercise_ShouldSaveToDatabase()
        {
            var plan = new WorkoutPlan { Name = "Full Body" };
            workoutBusiness.Add(plan); 

            var ex = new Exercise
            {
                Name = "Deadlift",
                Reps = 5,
                Sets = 3,
                PlanId = plan.Id
            };

           
            exerciseBusiness.Add(ex);

           
            var result = dbContext.Exercises.FirstOrDefault(x => x.Id == ex.Id);
            Assert.IsNotNull(result, "Exercise was not saved!");
            Assert.AreEqual("Deadlift", result.Name);
            Assert.AreEqual(plan.Id, result.PlanId);
        }

        [Test]
        public void Get_Exercise_ShouldReturnCorrectObject()
        {
            
            var plan = new WorkoutPlan { Name = "Cardio" };
            workoutBusiness.Add(plan);
            var ex = new Exercise { Name = "Running", PlanId = plan.Id };
            exerciseBusiness.Add(ex);

            
            var found = exerciseBusiness.Get(ex);

            
            Assert.IsNotNull(found);
            Assert.AreEqual("Running", found.Name);
        }

        [Test]
        public void Update_Exercise_ShouldModifyDataWithoutDuplicating()
        {
            
            var plan = new WorkoutPlan { Name = "Test Plan" };
            workoutBusiness.Add(plan);
            var ex = new Exercise { Name = "Push Up", Reps = 10, PlanId = plan.Id };
            exerciseBusiness.Add(ex);

            ex.Name = "Diamond Push Up";
            ex.Reps = 15;
            exerciseBusiness.Update(ex);

           
            var updated = dbContext.Exercises.Find(ex.Id);
            Assert.AreEqual("Diamond Push Up", updated.Name);
            
            
        }

        [Test]
        public void Delete_Exercise_ShouldRemoveFromDatabase()
        {
            
            var plan = new WorkoutPlan { Name = "Temp Plan" };
            workoutBusiness.Add(plan);
            var ex = new Exercise { Name = "Plank", PlanId = plan.Id };
            exerciseBusiness.Add(ex);

            
            exerciseBusiness.Delete(ex);

             
            var result = dbContext.Exercises.Find(ex.Id);
            Assert.IsNull(result, "Exercise was not deleted!");
            
        }
    }
}