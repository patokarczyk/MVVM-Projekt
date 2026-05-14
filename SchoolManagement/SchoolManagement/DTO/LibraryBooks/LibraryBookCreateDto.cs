using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.LibraryBooks
{
    public class LibraryBookCreateDto
    {
        required public string Title { get; set; }
        required public string Author { get; set; }
        required public int Year { get; set; }
    }
}
