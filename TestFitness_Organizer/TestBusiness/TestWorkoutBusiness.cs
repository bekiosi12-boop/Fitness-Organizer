using NUnit.Framework;
using Fitness_Organizer.Business;
using Fitness_Organizer.Data;
using Fitness_Organizer.Data.Models;
using System.Linq;

namespace Fitness_Organizer.Tests.TestBusiness
{
    [TestFixture]
    public class TestWorkoutBusiness
    {
        private FitnessOrganizerDbContext dbContext;
        private WorkoutBusiness workoutBusiness;

        [SetUp]
        public void Setup()
        {
            this.dbContext = new FitnessOrganizerDbContext();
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
        public void AddWorkout_ShouldSaveCorrectly()
        {
            var plan = new WorkoutPlan { Name = "Mass Gain", Difficulty = "Hard" };
            workoutBusiness.Add(plan);

            var result = dbContext.WorkoutPlans.FirstOrDefault(x => x.Id == plan.Id);
            Assert.IsNotNull(result);
            Assert.AreEqual("Mass Gain", result.Name);
        }

        [Test]
        public void UpdateWorkout_ShouldModifyExistingRecord()
        {
            var plan = new WorkoutPlan { Name = "Old Name" };
            workoutBusiness.Add(plan);

            plan.Name = "New Name";
            workoutBusiness.Update(plan);

            var updated = dbContext.WorkoutPlans.Find(plan.Id);
            Assert.AreEqual("New Name", updated.Name);
            
        }
    }
}