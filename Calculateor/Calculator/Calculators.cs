namespace Calculator
{
    public class Calculators
    {
        /*  Two Testing Frameworks: 
         *      ~ MSTest
         *      ~ NUnit: More widely used framework
         *      ~ XUnit
         */

        // create a simple AddNumber that will be tested
        public int AddNumber(int a , int b)
        {
            return a + b;
        }

        // Create a method IsOddNumber that will return a bool
        public bool IsOddNumber(int a)
        {
            return (a%2 != 0);
        }

        
        // le new shit

        // Create a list that will store a range of Odd Numbers
        public List<int> NumbersRange = new List<int>();

        // create a method that will return a list of OddNumbers 
        public List<int> OddNumberRange(int min , int max)
        {
            NumbersRange.Clear();

            for (int i = min; i < max; i++)
            {
                if (i % 2 != 0)
                {
                    NumbersRange.Add(i);
                }
            }

            return NumbersRange;
        }

    }
}
