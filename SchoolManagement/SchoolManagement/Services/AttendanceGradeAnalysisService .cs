using SchoolManagement.DTO.AttendanceGradeAnalysis;
using SchoolManagement.Models.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.Services
{
    class AttendanceGradeAnalysisService : BaseService<AttendanceGradeAnalysisDto, object, object>
    {

        public override ICollection<AttendanceGradeAnalysisDto> GetAll()
        {
            var students = Context.Students
                .Where(s => s.DeleteDateTime == null)
                .ToList();

            var result = students.Select((s, index) =>
            {
                var totalClasses = Context.Attendances.Count(a => a.StudentId == s.Id);
                var presentClasses = Context.Attendances.Count(a => a.StudentId == s.Id && a.Present);
                decimal attendancePct = totalClasses == 0 ? 0 : (decimal)presentClasses / totalClasses * 100;

                var grades = Context.Grades
                    .Where(g => g.StudentId == s.Id && g.DeleteDateTime == null)
                    .ToList();

                decimal overallAvg = grades.Select(g => g.GradeValue).DefaultIfEmpty(0).Average();


                var subjects = grades
                    .GroupBy(g => g.SubjectId)
                    .Select(g => new StudentSubjectGradeDto
                    {
                        SubjectName = Context.Subjects.First(sub => sub.Id == g.Key).SubjectName,
                        AverageGrade = g.Average(x => x.GradeValue)
                    })
                    .ToList();

                string status = "Good";
                if (overallAvg < 3 || attendancePct < 50) status = "Fail";
                else if (overallAvg < 4 || attendancePct < 70) status = "Warning";

                return new AttendanceGradeAnalysisDto
                {
                    Id = index + 1,
                    StudentId = s.Id,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    AttendancePercentage = Math.Round(attendancePct, 2),
                    OverallAverage = Math.Round(overallAvg, 2),
                    Status = status,
                    SubjectAverages = subjects
                };
            }).ToList();

            return result;
        }

        public override int Add(object dto) => throw new NotImplementedException();
        public override void Delete(int id) => throw new NotImplementedException();
        public override void Update(object dto) => throw new NotImplementedException();
        public override object InitializeModel() => null!;
    }
}

