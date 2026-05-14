using CommunityToolkit.Mvvm.Messaging;
using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.LibraryBooks;
using SchoolManagement.Helpers.Messages;
using SchoolManagement.Services;
using SchoolManagement.ViewModels.Single;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.ViewModels.All
{
    class LibraryBooksViewModel : BaseAllViewModel<LibraryBookDto, LibraryBookCreateDto, LibraryBookEditDto>
    {
        protected override BaseService<LibraryBookDto, LibraryBookCreateDto, LibraryBookEditDto> GetService()
        {
            return new LibraryBookService();
        }

        protected override void HandleAdd()
        {
            OpenViewMessage message = new OpenViewMessage()
            {
                WorkspaceToBeOpened = new LibraryBookAddViewModel()
            };
            WeakReferenceMessenger.Default.Send(message);
        }

        protected override void HandleClick()
        {
            
        }

        protected override void HandleRefresh()
        {
            Models.Clear();
            foreach (var LibraryBook in _service.GetAll())
            {
                Models.Add(LibraryBook);
            }
        }
    }
}
