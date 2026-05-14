using Microsoft.EntityFrameworkCore;
using SchoolManagement.DTO.Classes;
using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.Services
{
    class ClassService : BaseService<ClassDto, ClassCreateDto, ClassEditDto>
    {
        public override int Add(ClassCreateDto dto)
        {
            Class record = new()
            {
                ClassName = dto.ClassName,
                TeacherId = dto.TeacherId,
                CreationDateTime = DateTime.Now
            };
            Context.Classes.Add(record);
            Context.SaveChanges();
            return record.Id;
        }

        public override void Delete(int id)
        {
            Class? record = Context.Classes
                .FirstOrDefault(p => p.Id == id);
            if (record is not null)
            {
                record.DeleteDateTime = DateTime.Now;
                Context.SaveChanges();
            }
        }

        public override ICollection<ClassDto> GetAll()
        {
            IQueryable<Models.Class> items = Context.Classes
                                                               .Where(item => item.DeleteDateTime == null)
                                                               .Include(item => item.Teacher);
            IQueryable<ClassDto> itemDtos = items.Select(item => new ClassDto()
            {
                Id = item.Id,
                ClassName = item.ClassName,
                TeacherId = item.TeacherId,
                TeacherName = item.Teacher.FirstName + " " + item.Teacher.LastName,

            });
            return itemDtos.ToList();
        }

        public override ClassCreateDto InitializeModel()
        {
            return new ClassCreateDto
            {
                ClassName = default,
                TeacherId = default
            };
        }

        public override void Update(ClassEditDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
