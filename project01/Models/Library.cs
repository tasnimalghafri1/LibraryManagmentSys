using project01.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project01.Models;

    [Table("Library")]
    public class Library
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int libraryId { get; set; }

        [Required, MaxLength(100)]
        public string libraryName { get; set; }

        [MaxLength(150)]
        public string libraryAddress { get; set; }

        [Required, MaxLength(20)]
        public string contactNo { get; set; }

        // Navigation
        public List<Book> Books { get; set; } = new List<Book>();

        public Admin? Admin { get; set; }
    }
