using SchoolManagement.DTO.LibraryBooks;
using SchoolManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.Services
{
    class LibraryBookService : BaseService<LibraryBookDto, LibraryBookCreateDto, LibraryBookEditDto>
    {
        public override int Add(LibraryBookCreateDto dto)
        {
            LibraryBook record = new()
            {
                Title = dto.Title,
                Author = dto.Author,
                Year = dto.Year,
                CreationDateTime = DateTime.Now
            };
            Context.LibraryBooks.Add(record);
            Context.SaveChanges();
            return record.Id;
        }

        public override void Delete(int id)
        {
            LibraryBook? record = Context.LibraryBooks
                .FirstOrDefault(p => p.Id == id);
            if (record is not null)
            {
                record.DeleteDateTime = DateTime.Now;
                Context.SaveChanges();
            }
        }

        public override ICollection<LibraryBookDto> GetAll()
        {
            return Context.LibraryBooks.Where(p => p.DeleteDateTime == null)
                .Select(p => new LibraryBookDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Author = p.Author,
                    Year = p.Year
                }).ToList();
        }

        public override LibraryBookCreateDto InitializeModel()
        {
            return new LibraryBookCreateDto
            {
                Title = default,
                Author = default,
                Year = default
            };
        }

        public override void Update(LibraryBookEditDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
