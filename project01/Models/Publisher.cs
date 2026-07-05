using project01.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project01.Models;

    [Table("Publisher")]
    public class Publisher
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int publisherCode { get; set; }

        [Required, MaxLength(100)]
        public string publisherName { get; set; }

        [MaxLength(100)]
        public string publisherCountry { get; set; }

        // Navigation
        public List<Book> Books { get; set; } = new List<Book>();
    }
