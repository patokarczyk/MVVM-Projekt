using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.Subjects
{
    public class SubjectDto : BaseListDto
    {
        required public string SubjectName { get; set; }
    }
}
