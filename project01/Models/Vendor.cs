using project01.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project01.Models;

    [Table("Vendor")]
    public class Vendor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int vendorCode { get; set; }

        [Required, MaxLength(20)]
        public string contactNo { get; set; }

        // Navigation
        public List<Book> Books { get; set; } = new List<Book>();
    }
