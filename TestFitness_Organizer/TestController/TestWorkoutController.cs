using Moq;
using NUnit.Framework;
using Fitness_Organizer.Business;
using Fitness_Organizer.Controllers;
using Fitness_Organizer.Data.Models;
using System;

namespace Fitness_Organizer.Tests.TestController
{
    [TestFixture]
    public class TestWorkoutController
    {
        private Mock<ICRUD<WorkoutPlan>> mockBusiness;
        private WorkoutController controller;

        [SetUp]
        public void Setup()
        {
            mockBusiness = new Mock<ICRUD<WorkoutPlan>>();
            controller = new WorkoutController(mockBusiness.Object);
        }

        [Test]
        public void Add_WorkoutAlreadyExists_ThrowsException()
        {
             
            var plan = new WorkoutPlan { Id = 1, Name = "Existing Plan" };
            mockBusiness.Setup(m => m.Get(It.IsAny<WorkoutPlan>())).Returns(new WorkoutPlan());

            
            var ex = Assert.Throws<ArgumentException>(() => controller.Add(plan));
            Assert.AreEqual("Workout Plan with this ID already exists.", ex.Message);
        }

        

        [Test]
        public void Get_WorkoutNotFound_ThrowsException()
        {
            
            mockBusiness.Setup(m => m.Get(It.IsAny<WorkoutPlan>())).Returns((WorkoutPlan)null);

            
            var ex = Assert.Throws<ArgumentException>(() => controller.Get(new WorkoutPlan { Id = 99 }));
            Assert.AreEqual("Workout Plan not found.", ex.Message);
        }

        [Test]
        public void Update_WorkoutNotFound_ThrowsException()
        {
            
            mockBusiness.Setup(m => m.Get(It.IsAny<WorkoutPlan>())).Returns((WorkoutPlan)null);

            
            var ex = Assert.Throws<ArgumentException>(() => controller.Update(new WorkoutPlan { Id = 1 }));
            Assert.AreEqual("Workout Plan not found.", ex.Message);
        }

        [Test]
        public void Delete_WorkoutNotFound_ThrowsException()
        {
            
            mockBusiness.Setup(m => m.Get(It.IsAny<WorkoutPlan>())).Returns((WorkoutPlan)null);

            
            var ex = Assert.Throws<ArgumentException>(() => controller.Delete(new WorkoutPlan { Id = 1 }));
            Assert.AreEqual("Workout Plan not found.", ex.Message);
        }
    }
}