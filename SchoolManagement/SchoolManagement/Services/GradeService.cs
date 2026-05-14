using SchoolManagement.DTO.Grades;
using SchoolManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.Services
{
    class GradeService : BaseService<GradeDto, GradeCreateDto, GradeEditDto>
    {
        public override int Add(GradeCreateDto dto)
        {
            Grade record = new()
            {
                StudentId = dto.StudentId,
                SubjectId = dto.SubjectId,
                TeacherId = dto.TeacherId,
                GradeValue = dto.GradeValue,
                GradeDate = dto.GradeDate,
                CreationDateTime = DateTime.Now
            };
            Context.Grades.Add(record);
            Context.SaveChanges();
            return record.Id;
        }

        public override void Delete(int id)
        {
            Grade? record = Context.Grades
                .FirstOrDefault(p => p.Id == id);
            if (record is not null)
            {
                record.DeleteDateTime = DateTime.Now;
                Context.SaveChanges();
            }
        }

        public override ICollection<GradeDto> GetAll()
        {
            return Context.Grades.Where(p => p.DeleteDateTime == null)
                .Select(p => new GradeDto
                {
                    Id = p.Id,
                    StudentId = p.StudentId,
                    SubjectId = p.SubjectId,
                    TeacherId = p.TeacherId,
                    GradeValue = p.GradeValue,
                    GradeDate = p.GradeDate
                }).ToList();
        }

        public override GradeCreateDto InitializeModel()
        {
            return new GradeCreateDto
            {
                StudentId = default,
                SubjectId = default,
                TeacherId = default,
                GradeValue = default,
                GradeDate = DateOnly.FromDateTime(DateTime.Now)
            };
        }

        public override void Update(GradeEditDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
