using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryEntities
{
    public class Book
    {
        public int BookId { get; set; }

        [Required]
        [MaxLength(40)]
        public string Title { get; set; }

        [MaxLength(20)]
        public string Author { get; set; }
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }
        public int PublisherId { get; set; }
        public virtual Publisher Publisher { get; set; }
    }
}
