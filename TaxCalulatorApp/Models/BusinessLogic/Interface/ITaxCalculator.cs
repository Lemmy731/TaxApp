namespace TaxCalulatorApp.Models.BusinessLogic.Interface
{
    public interface ITaxCalculator
    {
        decimal Calculator(decimal taxableIncome);
    }

}
