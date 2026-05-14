using SchoolManagement.DTO;
using SchoolManagement.DTO. SchoolEvents;
using SchoolManagement.Models;
using SchoolManagement.Models.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.Services
{
    class SchoolEventService : BaseService<SchoolEventDto,  SchoolEventCreateDto,  SchoolEventEditDto>
    {

        public List<KeyValueDto> GetSchoolEvents()
        {
            return Context.SchoolEvents
                .Where(item => item.DeleteDateTime == null)
                .Select(item => new KeyValueDto()
                {
                    Key = item.Id,
                    Value = item.EventName
                })
                .ToList();
        }
        public override int Add( SchoolEventCreateDto dto)
        {
             SchoolEvent record = new()
            {
                EventName = dto.EventName,
                EventDate = dto.EventDate,
                CreationDateTime = DateTime.Now
             };
            Context. SchoolEvents.Add(record);
            Context.SaveChanges();
            return record.Id;
        }

        public override void Delete(int id)
        {
             SchoolEvent? record = Context. SchoolEvents
                .FirstOrDefault(p => p.Id == id);
            if (record is not null)
            {
                record.DeleteDateTime = DateTime.Now;
                Context.SaveChanges();
            }
        }

        public override ICollection<SchoolEventDto> GetAll()
        {
            return Context. SchoolEvents.Where(p => p.DeleteDateTime == null)
                .Select(p => new  SchoolEventDto
                {
                    Id = p.Id,
                    EventName = p.EventName,
                    EventDate = p.EventDate
                }).ToList();
        }

        public override  SchoolEventCreateDto InitializeModel()
        {
            return new  SchoolEventCreateDto
            {
                EventName = default,
                EventDate = DateOnly.FromDateTime(DateTime.Now)
            };
        }

        public override void Update( SchoolEventEditDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
