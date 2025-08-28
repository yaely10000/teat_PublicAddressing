using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
    using Microsoft.EntityFrameworkCore;

namespace PublicAddressingAPI.Models
{

    public class Unit
    {
        public Unit()
        {
            //PublicAddressings = new HashSet<PublicAddressing>();
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int UnitID { get; set; }
        public string Title { get; set; }

        //public ICollection<PublicAddressing> PublicAddressings { get; set; }

    }



}
