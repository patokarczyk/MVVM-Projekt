using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using SchoolManagement.DTO;
using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.Students;
using SchoolManagement.Models;
using SchoolManagement.Models.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 


namespace SchoolManagement.Services
{
    internal class EventParticipantService : BaseService<EventParticipantDto, EventParticipantCreateDto, EventParticipantEditDto>
    {

        public ICollection<EventParticipantDto> GetSorted(string? searchText, int? eventId, int? studentId)
        {
            IQueryable<Models.EventParticipant> items = Context.EventParticipants
                .Where(item => item.DeleteDateTime == null)
                .Include(item=> item.Student)
                .Include(item => item.Event);
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                items = items.Where(item => item.Id.ToString().Contains(searchText)
                                            || item.StudentId.ToString().Contains(searchText)
                                            || item.EventId.ToString().Contains(searchText)
                                            || (item.Student.FirstName + " " + item.Student.LastName).Contains(searchText)
                                            || item.Event.EventName.ToString().Contains(searchText));
            }
            if (eventId.HasValue && eventId.Value != 0)
                items = items.Where(item => item.EventId == eventId.Value);

            if (studentId.HasValue && studentId != 0)
                items = items.Where(item => item.StudentId == studentId.Value);


            IQueryable<EventParticipantDto> itemDtos = items.Select(item => new EventParticipantDto()
            {
                Id = item.Id,
                StudentId = item.StudentId,
                EventId = item.EventId,
                StudentName = item.Student.FirstName + " " + item.Student.LastName,
                EventName = item.Event.EventName
            });
            return itemDtos.ToList();
        }
        public override int Add(EventParticipantCreateDto dto)
        {
            EventParticipant record = new()
            {
                StudentId = dto.StudentId,
                EventId = dto.EventId,
                CreationDateTime = DateTime.Now
            };
            Context.EventParticipants.Add(record);
            Context.SaveChanges();
            return record.Id;
        }

        public override void Delete(int id)
        {
            EventParticipant? record = Context.EventParticipants
                .FirstOrDefault(p => p.Id == id);
            if (record is not null)
            {
                record.DeleteDateTime = DateTime.Now;
                Context.SaveChanges();
            }
        }

        public override ICollection<EventParticipantDto> GetAll()
        {
            return Context.EventParticipants
                .Where(p => p.DeleteDateTime == null)
                .Select(p => new EventParticipantDto
                {
                    Id = p.Id,
                    StudentId = p.StudentId,
                    EventId = p.EventId,
                    StudentName = p.Student.FirstName + " " + p.Student.LastName,
                    EventName = p.Event.EventName
                })
                .ToList();
        }

        public override EventParticipantCreateDto InitializeModel()
        {
            return new EventParticipantCreateDto
            {
                StudentId = default,
                EventId = default
            };
        }

        public override void Update(EventParticipantEditDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
