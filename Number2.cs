using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Assessment
{
    public class Number2
    {
        static int DiffBetweenProductAndSumOfDigits(int a)
        {

        
            int firstDigit = a % 10;
            int secondDigit = (a / 10) % 10;
            int thirdDigit = (a / 100) % 10;
            
            //product of digits
            int productOfDigits = firstDigit * secondDigit * thirdDigit;

            // sum of digits
            int sumOfDigits = firstDigit + secondDigit + thirdDigit;


            // difference
            int difference = productOfDigits - sumOfDigits;

            return difference;

        }


    }
}