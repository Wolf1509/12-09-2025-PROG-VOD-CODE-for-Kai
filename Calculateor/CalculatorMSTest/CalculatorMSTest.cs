// Used to allow for us to create an object of the calcuator class
using Calculator;

namespace CalculatorMSTest
{

    [TestClass] // Attribute specifying that the class is a test class
    public sealed class CalculatorMSTest
    {       

        [TestMethod]
        public void AddNumbers_InputTwoInt_ReturnCorrectAddition() // gonna be building this as our unit test
        {
            // 3 steps of unit testing
            // AAA --> Arrange | Act | Assert

            // Arrange --> Iniitialize all the data you need to test
                // to be able to create an object for that class we need to add it as a dependency as well as say using at the top
            Calculators calc = new Calculators();

            // Act --> Call the method being tested
            int restult = calc.AddNumber(10 , 30);

            // Assert --> Implement the testing
            Assert.AreEqual(40 , restult); // AreEqual (Expected , Actal)

        }


        [TestMethod]
        public void IsOddNumber_InputOneInt_ReturnBoolTrue()
        {
            Calculators calc = new Calculators();

            bool restult = calc.IsOddNumber(3);

            Assert.AreEqual( true , restult); 
        }


    }
}
