using project01.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project01.Models;

    [Table("Member")]
    public class Member
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int memId { get; set; }

        [Required, MaxLength(50)]
        public string fName { get; set; }

        [Required, MaxLength(50)]
        public string lName { get; set; }

        [MaxLength(150)]
        public string address { get; set; }

        [MaxLength(50)]
        public string city { get; set; }

        [MaxLength(50)]
        public string state { get; set; }

        [MaxLength(10)]
        public string pinCode { get; set; }

        [MaxLength(20)]
        public string contactNo { get; set; }

        [MaxLength(30)]
        public string memType { get; set; }

        // Navigation
        public List<Employee> Employees { get; set; } = new List<Employee>();
    }
