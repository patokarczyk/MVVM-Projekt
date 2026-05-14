using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.Exams
{
    public class ExamCreateDto
    {
        required public int ClassId { get; set; }
        required public int SubjectId { get; set; }
        required public DateOnly ExamDate { get; set; }
    }
}
