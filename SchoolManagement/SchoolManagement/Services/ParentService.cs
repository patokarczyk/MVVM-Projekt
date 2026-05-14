using SchoolManagement.DTO.Parents;
using SchoolManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.Services
{
    class ParentService : BaseService<ParentDto, ParentCreateDto, ParentEditDto>
    {
        public override int Add(ParentCreateDto dto)
        {
            Parent record = new()
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Phone = dto.Phone,
                Email = dto.Email,
                CreationDateTime = DateTime.Now
            };
            Context.Parents.Add(record);
            Context.SaveChanges();
            return record.Id;
        }

        public override void Delete(int id)
        {
            Parent? record = Context.Parents
                .FirstOrDefault(p => p.Id == id);
            if (record is not null)
            {
                record.DeleteDateTime = DateTime.Now;
                Context.SaveChanges();
            }
        }

        public override ICollection<ParentDto> GetAll()
        {
            return Context.Parents.Where(p => p.DeleteDateTime == null)
                .Select(p => new ParentDto
                {
                    Id = p.Id,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    Phone = p.Phone,
                    Email = p.Email
                }).ToList();
        }

        public override ParentCreateDto InitializeModel()
        {
            return new ParentCreateDto
            {
                FirstName = default,
                LastName = default,
                Phone = default,
                Email = default
            };
        }

        public override void Update(ParentEditDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
