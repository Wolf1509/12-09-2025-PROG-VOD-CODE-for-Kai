using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Calculator;
using NUnit.Framework.Legacy;

namespace CalculatorNUnitTest
{
    [TestFixture]
    public class CalculatorUNiteTest
    {
        [Test]
        public void AddNumbers_InputTwoInt_ReturnCorrectAddition()
        {
            Calculators calc = new Calculators();

            int restult = calc.AddNumber(10, 30);

            //ClassicAssert.AreEqual(40, restult); // Classic Model
            Assert.That(restult, Is.EqualTo(40)); // Constraint Model

            /*  Classic Model: Multiple Assertions for different test implementations
             *  For Example: ClassicAssert.AreEqual(Expected , Actual) | 
             *  Assert.IsTrue(Result)
             *  
             *  Constraints Model: One Assertions for all different Tests
             *  For Example: Assert.That(Actual , Is.EqualTo(Expected));
             *  Assert.That();
             */
        }

        
        [Test]
        // if we want to pass multiple test values to the test method then we can use test case and int a as a parameter
        [TestCase(11)]
        [TestCase(13)]
        public void IsOddNumber_InputOneInt_ReturnBoolTrue(int a)
        {
            Calculators calc = new Calculators();

            bool restult = calc.IsOddNumber(a);

            ClassicAssert.AreEqual(true, restult);
        }


        [Test]
        public void IsOddRange_InputMinAndMaxValues_ReturnOddRangeList()
        {
            // Arrange
            Calculators calc = new Calculators();
            List<int> expected = new List<int>() { 3 , 5 , 7};

            // Act 
            List<int> result = calc.OddNumberRange( 2 , 8 );

            // Assert
            Assert.That(result , Is.EquivalentTo(expected) );
            Assert.That(result.Count , Is.EqualTo(3) ); // Verifying using count
        }



    }
}
