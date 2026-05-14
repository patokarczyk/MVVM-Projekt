using SchoolManagement.DTO.Exams;
using SchoolManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.Services
{
    class ExamService : BaseService<ExamDto, ExamCreateDto, ExamEditDto>
    {
        public override int Add(ExamCreateDto dto)
        {
            Exam record = new()
            {
                ClassId = dto.ClassId,
                SubjectId = dto.SubjectId,
                ExamDate = dto.ExamDate,
                CreationDateTime = DateTime.Now
            };
            Context.Exams.Add(record);
            Context.SaveChanges();
            return record.Id;
        }

        public override void Delete(int id)
        {
            Exam? record = Context.Exams
                .FirstOrDefault(p => p.Id == id);
            if (record is not null)
            {
                record.DeleteDateTime = DateTime.Now;
                Context.SaveChanges();
            }
        }

        public override ICollection<ExamDto> GetAll()
        {
            return Context.Exams.Where(p => p.DeleteDateTime == null)
                .Select(p => new ExamDto
                {
                    Id = p.Id,
                    ClassId = p.ClassId,
                    SubjectId = p.SubjectId,
                    ExamDate = p.ExamDate
                }).ToList();
        }

        public override ExamCreateDto InitializeModel()
        {
            return new ExamCreateDto
            {
                ClassId = default,
                SubjectId = default,
                ExamDate = DateOnly.FromDateTime(DateTime.Now)
            };
        }

        public override void Update(ExamEditDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
