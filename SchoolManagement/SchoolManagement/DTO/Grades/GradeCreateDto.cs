using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.Grades
{
    public class GradeCreateDto
    {
        required public int StudentId { get; set; }
        required public int SubjectId { get; set; }
        required public int TeacherId { get; set; }
        required public decimal GradeValue { get; set; }
        required public DateOnly GradeDate { get; set; }
    }
}
