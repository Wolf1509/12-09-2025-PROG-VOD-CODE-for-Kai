using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Calculator;
using NUnit.Framework.Legacy;

namespace CustomerNUnitTest
{    
    [TestFixture]
    public class CustomerNUnitTest
    {
        private Customer customer;

        [SetUp]
        public void SetUp()
        {
            customer = new Customer();
        }

        [Test]
        public void Message_InputFirstNameAndLastName_ReturnMessage()
        {
            string message = customer.Message("Khush" , "Hansjee");
            // alternativly you can set it but we just gonna use assert that

            Assert.That(message , Is.EqualTo("Hello Khush Hansjee"));
            Assert.That(message, Does.Match("Hello [A-Z]{1}[a-z]+ [A-Z]{1}[a-z]"));
                                      //[Check Caps]{For first letter}[check lower case for the rest]
        }

    }
}
