using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.LibraryBookUsage
{
    public class LibraryBookUsageDto : BaseListDto
    {
        public int BookId { get; set; }
        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;
        public int TotalBorrowed { get; set; }
        public int UniqueReaders { get; set; }
        public decimal AvgBorrowDays { get; set; }
        public string Status { get; set; } = null!;

    }
}
