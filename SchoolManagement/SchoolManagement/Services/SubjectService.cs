using SchoolManagement.DTO.Subjects;
using SchoolManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.Services
{
    class SubjectService : BaseService<SubjectDto, SubjectCreateDto, SubjectEditDto>
    {
        public override int Add(SubjectCreateDto dto)
        {
            Subject record = new()
            {
                SubjectName = dto.SubjectName,
                CreationDateTime = DateTime.Now
            };
            Context.Subjects.Add(record);
            Context.SaveChanges();
            return record.Id;
        }

        public override void Delete(int id)
        {
            Subject? record = Context.Subjects
                .FirstOrDefault(p => p.Id == id);
            if (record is not null)
            {
                record.DeleteDateTime = DateTime.Now;
                Context.SaveChanges();
            }
        }

        public override ICollection<SubjectDto> GetAll()
        {
            return Context.Subjects.Where(p => p.DeleteDateTime == null)
                .Select(p => new SubjectDto
                {
                    Id = p.Id,
                    SubjectName = p.SubjectName
                }).ToList();
        }

        public override SubjectCreateDto InitializeModel()
        {
            return new SubjectCreateDto
            {
                SubjectName = default
            };
        }

        public override void Update(SubjectEditDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
