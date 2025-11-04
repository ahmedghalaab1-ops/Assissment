using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assissment_Ahmed_ghalaab.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string UserPassword { get; set; }
        public string Email { get; set; }
        public String UserPhone { get; set; }
        public string UserRole { get; set; }
        public string JobTitle { get; set; }
        public decimal Salary { get; set; }
        [ForeignKey(nameof(DepartmentID))]
        public Department Department { get; set; }
        public int DepartmentID { get; set; }
        public ICollection<LeaveRequest> leaveRequests { get; set; }
    }
}
