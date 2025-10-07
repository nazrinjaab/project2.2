using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.Entities.Common
{
   public class ReservedItem:BaseEntity
    {
        [Required]
        public string FinCode { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; }
        public Status Status { get; set; }
    }
}
