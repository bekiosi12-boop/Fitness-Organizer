using NUnit.Framework;
using Fitness_Organizer.Presentation; 

namespace Fitness_Organizer.Tests.TestPresentation
{
    [TestFixture]
    public class TestValidator
    {
        
        [TestCase("")]
        [TestCase("   ")]
        public void IsStringNoValid_InvalidInput_ReturnsTrue(string input)
        {
            // Act
            bool result = Validators.IsStringNoValid(input);


            Assert.IsTrue(result, $"String '{input}' should be considered invalid.");
        }

        [TestCase("Push Ups")]
        [TestCase("Leg Day 1")]
        public void IsStringNoValid_ValidInput_ReturnsFalse(string input)
        {
            
            bool result = Validators.IsStringNoValid(input);

            
            Assert.IsFalse(result, $"String '{input}' should be considered valid.");
        }

        
        [TestCase(-5)]
        [TestCase(0)]
        [TestCase(-100)]
        public void IsIntNoValid_InvalidInput_ReturnsTrue(int input)
        {
            
            bool result = Validators.IsIntNoValid(input);

            
            Assert.IsTrue(result, $"Integer {input} should be considered invalid (must be > 0).");
        }

        [TestCase(1)]
        [TestCase(10)]
        [TestCase(100)]
        public void IsIntNoValid_ValidInput_ReturnsFalse(int input)
        {
            
            bool result = Validators.IsIntNoValid(input);

            
            Assert.IsFalse(result, $"Integer {input} should be considered valid.");
        }
    }
}