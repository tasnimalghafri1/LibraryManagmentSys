using project01.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project01.Models;

    [Table("Book")]
    public class Book
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int bookId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal bookPrice { get; set; }

        [MaxLength(30)]
        public string bookStatus { get; set; }

        // FK Author
        public int authorCode { get; set; }
        public Author? Author { get; set; }

        // FK Publisher
        public int publisherCode { get; set; }
        public Publisher? Publisher { get; set; }

        // FK Vendor
        public int vendorCode { get; set; }
        public Vendor? Vendor { get; set; }

        // FK Library
        public int libraryId { get; set; }
        public Library? Library { get; set; }

        // FK Employee
        public int empId { get; set; }
        public Employee? Employee { get; set; }
    }
