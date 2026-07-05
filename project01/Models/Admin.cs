using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using project01.Models;
using System.Collections.Generic;
using System.Linq;

namespace project01.Models;

    [Table("Admin")]
    public class Admin
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int adminId { get; set; }

        [Required, MaxLength(100)]
        public string adminName { get; set; }

        [MaxLength(20)]
        public string contactNo { get; set; }

        // FK Employee
        public int empId { get; set; }
        public Employee? Employee { get; set; }

        // FK Library
        public int libraryId { get; set; }
        public Library? Library { get; set; }
    }

