using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SchoolManagement.DTO.AttendanceGradeAnalysis;
using SchoolManagement.DTO.LibraryBookUsage;
using SchoolManagement.Models.Contexts;

namespace SchoolManagement.Services
{
    public class LibraryBookUsageService : BaseService<LibraryBookUsageDto, object, object>
    {
        public override int Add(object dto)
        {
            throw new NotImplementedException();
        }

        public override void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public override ICollection<LibraryBookUsageDto> GetAll()
        {
            var books = Context.LibraryBooks.Where(b => b.DeleteDateTime == null).ToList();
            var borrowed = Context.BorrowedBooks.Where(b => b.DeleteDateTime == null).ToList();

            return books.Select(book =>
            {
                var borrows = borrowed.Where(b => b.BookId == book.Id).ToList();
                int total = borrows.Count;
                int uniqueReaders = borrows.Select(b => b.StudentId).Distinct().Count();

                decimal avgDays = 0;
                var returnedBorrows = borrows.Where(b => b.ReturnDate.HasValue)
                                             .Select(b => (b.ReturnDate.Value.ToDateTime(TimeOnly.MinValue) - b.BorrowDate.ToDateTime(TimeOnly.MinValue)).TotalDays)
                                             .ToList();

                if (returnedBorrows.Any())
                    avgDays = (decimal)returnedBorrows.Average();


                string status = total >= 4 ? "Bestseller"
                              : total >= 2 ? "Popularna"
                              : "Rzadko wypożyczana";

                return new LibraryBookUsageDto
                {
                    BookId = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    TotalBorrowed = total,
                    UniqueReaders = uniqueReaders,
                    AvgBorrowDays = Math.Round(avgDays, 1),
                    Status = status
                };
            }).ToList();
        }

        public override object InitializeModel()
        {
            throw new NotImplementedException();
        }

        public override void Update(object dto)
        {
            throw new NotImplementedException();
        }
    }
}
