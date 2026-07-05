using project01.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project01.Models;

    [Table("Employee")]
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int empId { get; set; }

        [Required, MaxLength(100)]
        public string empName { get; set; }

        [MaxLength(100)]
        public string designation { get; set; }

        [MaxLength(20)]
        public string mobileNo { get; set; }

        // Navigation
        public List<Book> Books { get; set; } = new List<Book>();

        public List<Member> Members { get; set; } = new List<Member>();

        public List<Admin> Admins { get; set; } = new List<Admin>();
    }
