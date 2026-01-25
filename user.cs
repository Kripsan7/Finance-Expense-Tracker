using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Budget.Models
{
    public class user
    {
        [Key]
        [DisplayName ("ID")]
        public int budget_ID { get; set; }

        [Required]
        [MaxLength (200)]
        [DisplayName("Budget_Name")]
        public string Budget_name { get; set; }

        [Required]
        [DisplayName("Time")]
        public DateTime Month { get; set; }


        [Required]
        [MaxLength (200)]
        [DisplayName("Income")]
        public string Income_source { get; set; }

        [Required]
        [DisplayName ("Amount")]
        public double amount { get; set; }



    }
}
