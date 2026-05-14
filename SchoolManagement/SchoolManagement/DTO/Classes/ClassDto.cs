using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.Classes
{
    public class ClassDto : BaseListDto
    {
        required public string ClassName { get; set; }
        required public int TeacherId { get; set; }
        required public string TeacherName { get; set; }
    }
}
