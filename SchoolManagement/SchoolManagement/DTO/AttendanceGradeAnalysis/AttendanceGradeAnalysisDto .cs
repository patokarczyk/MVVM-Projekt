using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.AttendanceGradeAnalysis
{
    class AttendanceGradeAnalysisDto : BaseListDto
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public decimal OverallAverage { get; set; }
        public decimal AttendancePercentage { get; set; }
        public string Status { get; set; } = null!;
        public List<StudentSubjectGradeDto> SubjectAverages { get; set; } = new();
    }
    public class StudentSubjectGradeDto
    {
        public string SubjectName { get; set; } = null!;
        public decimal AverageGrade { get; set; }
    }
}
