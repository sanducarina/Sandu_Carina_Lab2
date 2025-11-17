using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sandu_Carina_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        // Cărțile scrise de acest autor
        public ICollection<Book>? Books { get; set; }

        [Display(Name = "Author")]
        public string FullName => FirstName + " " + LastName;
    }
}

