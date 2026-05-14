using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.Teachers
{
    public class TeacherDto : BaseListDto
    {
        required public string FirstName { get; set; }
        required public string LastName { get; set; }
        required public DateOnly HireDate { get; set; }
    }
}
