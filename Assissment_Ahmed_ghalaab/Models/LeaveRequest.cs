using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assissment_Ahmed_ghalaab.Models
{
    public class LeaveRequest
    {
        [Key]
        public int RequestID { get; set; }

        [ForeignKey(nameof(UserID))]
        public User User { get; set; }
        public int UserID { get; set; }
        public DateOnly StartDate { get; set; }
        public string LeaveType { get; set; }
        public string RequestStatus { get; set; }
    }
}
