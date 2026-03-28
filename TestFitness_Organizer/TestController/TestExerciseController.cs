using Moq;
using NUnit.Framework;
using Fitness_Organizer.Business;
using Fitness_Organizer.Controllers;
using Fitness_Organizer.Data.Models;
using System;
using System.Collections.Generic;

namespace Fitness_Organizer.Tests.TestController
{
    [TestFixture]
    public class TestExerciseController
    {
        private Mock<ICRUD<Exercise>> mockBusiness;
        private ExerciseController controller;

        [SetUp]
        public void Setup()
        {
            
            mockBusiness = new Mock<ICRUD<Exercise>>();

            
            controller = new ExerciseController(mockBusiness.Object);
        }

        [Test]
        public void Add_ExerciseAlreadyExists_ThrowsException()
        {
            
            var ex = new Exercise { Id = 1, Name = "Push Up" };
            
            mockBusiness.Setup(m => m.Get(It.IsAny<Exercise>())).Returns(new Exercise());

            
            var exception = Assert.Throws<ArgumentException>(() => controller.Add(ex));
            Assert.AreEqual("Exercise with this ID already exists.", exception.Message);
        }

        [Test]
        public void Add_NewExercise_DoesNotThrow()
        {
            
            var ex = new Exercise { Id = 1, Name = "New Exercise" };
            
            mockBusiness.Setup(m => m.Get(It.IsAny<Exercise>())).Returns((Exercise)null);

            
            Assert.DoesNotThrow(() => controller.Add(ex));
        }

        [Test]
        public void Update_ExerciseNotFound_ThrowsException()
        {
            
            mockBusiness.Setup(m => m.Get(It.IsAny<Exercise>())).Returns((Exercise)null);

            
            var exception = Assert.Throws<ArgumentException>(() => controller.Update(new Exercise { Id = 10 }));
            Assert.AreEqual("Exercise not found.", exception.Message);
        }

        [Test]
        public void Delete_ExerciseNotFound_ThrowsException()
        {
            
            mockBusiness.Setup(m => m.Get(It.IsAny<Exercise>())).Returns((Exercise)null);

            
            var exception = Assert.Throws<ArgumentException>(() => controller.Delete(new Exercise { Id = 10 }));
            Assert.AreEqual("Exercise not found.", exception.Message);
        }

        [Test]
        public void ListAll_EmptyList_ThrowsException()
        {
            
            mockBusiness.Setup(m => m.GetAll()).Returns(new List<Exercise>());

            
            var exception = Assert.Throws<ArgumentException>(() => controller.ListAll());
            Assert.AreEqual("No exercises found.", exception.Message);
        }
    }
}