using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
    using Microsoft.EntityFrameworkCore;

namespace PublicAddressingAPI.Models
{

    public class UnitReportDto
    {
        public int UnitID { get; set; }
        public int CurrentMonthCount { get; set; }
        public int PreviousMonthCount { get; set; }
        public int SameMonthLastYearCount { get; set; }
    }


}
