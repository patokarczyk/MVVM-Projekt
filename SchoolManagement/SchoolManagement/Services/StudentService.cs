using SchoolManagement.DTO;
using SchoolManagement.DTO.Students;
using SchoolManagement.Models;

namespace SchoolManagement.Services
{
    class StudentService : BaseService<StudentDto, StudentCreateDto, StudentEditDto>
    {
        public ICollection<StudentDto> GetSorted(string? searchText, bool? genderFilter, DateTime? birthDateFrom, DateTime? birthDateTo)
        {
            IQueryable<Models.Student> items = Context.Students.Where(item => item.DeleteDateTime == null);
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                items = items.Where(item => item.Id.ToString().Contains(searchText)
                                            || item.FirstName.Contains(searchText)
                                            || item.LastName.Contains(searchText));
            }
            if (genderFilter.HasValue)
            {
                items = items.Where(item => item.Gender == genderFilter.Value);
            }
            if (birthDateFrom.HasValue)
            {
                var from = DateOnly.FromDateTime(birthDateFrom.Value);
                items = items.Where(i => i.BirthDate >= from);
            }
            if (birthDateTo.HasValue)
            {
                var to = DateOnly.FromDateTime(birthDateTo.Value);
                items = items.Where(i => i.BirthDate <= to);
            }



            IQueryable<StudentDto> itemDtos = items.Select(item => new StudentDto()
            {
                Id = item.Id,
                FirstName = item.FirstName,
                LastName = item.LastName,
                Gender = item.Gender,
                BirthDate = item.BirthDate
            });
            return itemDtos.ToList();
        }
        public override ICollection<StudentDto> GetAll()
        {
            return Context.Students.Where(p => p.DeleteDateTime == null)
                .Select(p => new StudentDto
                {
                    Id = p.Id,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    Gender = p.Gender,
                    BirthDate = p.BirthDate
                }).ToList();
        }

        public List<KeyValueDto> GetStudents()
        {
            return Context.Students
                .Where(item => item.DeleteDateTime == null)
                .Select(item => new KeyValueDto()
                {
                    Key = item.Id,
                    Value = item.FirstName + " " + item.LastName
                })
                .ToList();
        }
        public override int Add(StudentCreateDto dto)
        {
            Student record = new()
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Gender = dto.Gender,
                BirthDate = dto.BirthDate,
                CreationDateTime = DateTime.Now,
            };
            Context.Students.Add(record);
            Context.SaveChanges();
            return record.Id;
        }

        public override void Delete(int id)
        {
            Student? record = Context.Students
                .FirstOrDefault(p => p.Id == id);
            if (record is not null) 
            {
                record.DeleteDateTime = DateTime.Now;
                Context.SaveChanges();
            }
        }

        public override void Update(StudentEditDto dto)
        {
            throw new NotImplementedException();
        }

        public override StudentCreateDto InitializeModel()
        {
            return new StudentCreateDto()
            {
                FirstName = default!,
                LastName = default!,
                Gender = default,
                BirthDate = DateOnly.FromDateTime(DateTime.Now)
            };
        }
    }
}
