using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.LibraryBooks;
using SchoolManagement.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.ViewModels.Single
{
    public class LibraryBookAddViewModel :
        BaseAddViewModel<LibraryBookDto, LibraryBookCreateDto, LibraryBookEditDto>
    {
        public string Title
        {
            get => Model.Title;
            set
            {
                if (Model.Title != value)
                {
                    Model.Title = value;
                    OnPropertyChanged(() => Title);
                }
            }
        }
        public string Author
        {
            get => Model.Author;
            set
            {
                if (Model.Author != value)
                {
                    Model.Author = value;
                    OnPropertyChanged(() => Author);
                }
            }
        }
        public int Year
        {
            get => Model.Year;
            set
            {
                if (Model.Year != value)
                {
                    Model.Year = value;
                    OnPropertyChanged(() => Year);
                }
            }
        }

        public override string ValidateProperty(string propertyName)
        {
            throw new NotImplementedException();
        }

        protected override BaseService<LibraryBookDto, LibraryBookCreateDto, LibraryBookEditDto> GetService()
        {
            return new LibraryBookService();
        }
    }
}
