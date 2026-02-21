using System;
using TaxCalulatorApp.Models.BusinessLogic.Interface;

namespace TaxCalulatorApp.Models.BusinessLogic.Implementation
{
    public class TaxCalculator : ITaxCalculator
    {
        public decimal Calculator(decimal taxableIncome)
        {
            switch(taxableIncome)
            {
                case <= 3000000:
                    return taxableIncome * (15 / 100m);
                case <= 12000000:
                    return taxableIncome * (18 / 100m);  
                case <= 25000000:
                    return taxableIncome * (21 / 100m);
                case <= 50000000:
                    return taxableIncome * (23 / 100m);
                case > 50000000:
                    return taxableIncome * (25 / 100m);
                default:
                    Console.WriteLine("no input found");  
            }
        }
    }
}
