using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.Classes
{
    public class ClassCreateDto
    {
        required public string ClassName { get; set; }
        required public int TeacherId { get; set; }
    }
}
