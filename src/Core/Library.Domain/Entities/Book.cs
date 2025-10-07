using Library.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.Entities
{
    public class Book:BaseEntity
    {
        [Required]
        public string Name { get; set; }
        public int PageCount { get; set; }
        public int AuthorId { get; set; }
        public  Author Author { get; set; }
        public List<ReservedItem> ReservedItems { get; set; } = new();
        public object ReservedItem { get; set; }
    }
}
