using project01.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project01.Models;

    [Table("Author")]
    public class Author
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int authorCode { get; set; }

        [Required, MaxLength(100)]
        public string authorName { get; set; }

        [MaxLength(100)]
        public string authorSubject { get; set; }

        [MaxLength(100)]
        public string authorQualification { get; set; }

        // Navigation
        public List<Book> Books { get; set; } = new List<Book>();
    }
