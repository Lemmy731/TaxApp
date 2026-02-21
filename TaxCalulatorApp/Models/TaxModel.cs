using System.ComponentModel.DataAnnotations;

namespace TaxCalulatorApp.Models
{
    public class TaxModel
    {
            [Required]  
            [DataType(DataType.Currency)]
            public decimal TaxableIncome { get; set; }
            public decimal Tax { get; set; }
    }
}
