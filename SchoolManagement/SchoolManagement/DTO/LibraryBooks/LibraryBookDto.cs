using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.LibraryBooks
{
    public class LibraryBookDto : BaseListDto
    {
        required public string Title { get; set; }
        required public string Author { get; set; }
        required public int Year { get; set; }
    }
}
