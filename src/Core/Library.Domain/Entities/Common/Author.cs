using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.Entities.Common
{
   public class Author:BaseEntity
    {
        [Required]
        public string Name { get; set; }
        public string? Surname { get; set; }
        public Gender Gender { get; set; }
        public List<Book> Books { get; set; } = new();
    }
}
