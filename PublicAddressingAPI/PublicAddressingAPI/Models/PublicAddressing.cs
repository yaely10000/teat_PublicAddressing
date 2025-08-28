using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;


namespace PublicAddressingAPI.Models
{
    public class PublicAddressing
    {
        [Key]
        public int PublicAddressingId { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public string AddresserName { get; set; } = "";

        [Column(TypeName = "varchar(10)")]
        public string AddresserPhone { get; set; } = "";

        [Column(TypeName = "nvarchar(100)")]
        public string AddresserEmail { get; set; } = "";

        public int UnitId { get; set; }


        [Column(TypeName = "nvarchar(max)")]
        public string Description { get; set; } = "";

        public DateTime? CreateDate { get; set; }

       
        
        [ForeignKey("UnitId")]
        public Unit? Unit { get; set; }

    }

    
}
