using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.Exams
{
    public class ExamEditDto
    {
        required public int ClassId { get; set; }
        required public int SubjectId { get; set; }
        required public DateOnly ExamDate { get; set; }
    }
}
