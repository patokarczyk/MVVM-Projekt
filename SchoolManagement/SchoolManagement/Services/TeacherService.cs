using SchoolManagement.DTO.Teachers;
using SchoolManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.Services
{
    class TeacherService : BaseService<TeacherDto, TeacherCreateDto, TeacherEditDto>
    {
        public override int Add(TeacherCreateDto dto)
        {
            Teacher record = new()
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                HireDate = dto.HireDate,
                CreationDateTime = DateTime.Now
            };
            Context.Teachers.Add(record);
            Context.SaveChanges();
            return record.Id;
        }

        public override void Delete(int id)
        {
            Teacher? record = Context.Teachers
                .FirstOrDefault(p => p.Id == id);
            if (record is not null)
            {
                record.DeleteDateTime = DateTime.Now;
                Context.SaveChanges();
            }
        }

        public override ICollection<TeacherDto> GetAll()
        {
            return Context.Teachers.Where(p => p.DeleteDateTime == null)
                .Select(p => new TeacherDto
                {
                    Id = p.Id,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    HireDate = p.HireDate
                }).ToList();
        }

        public override TeacherCreateDto InitializeModel()
        {
            return new TeacherCreateDto
            {
                FirstName = default,
                LastName = default,
                HireDate = DateOnly.FromDateTime(DateTime.Now)
            };
        }

        public override void Update(TeacherEditDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
