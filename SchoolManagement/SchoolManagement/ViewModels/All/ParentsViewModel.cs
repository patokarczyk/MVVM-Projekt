using CommunityToolkit.Mvvm.Messaging;
using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.Parents;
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
    class ParentsViewModel : BaseAllViewModel<ParentDto, ParentCreateDto, ParentEditDto>
    {
        protected override BaseService<ParentDto, ParentCreateDto, ParentEditDto> GetService()
        {
            return new ParentService();
        }

        protected override void HandleAdd()
        {
            OpenViewMessage message = new OpenViewMessage()
            {
                WorkspaceToBeOpened = new ParentAddViewModel()
            };
            WeakReferenceMessenger.Default.Send(message);
        }

        protected override void HandleClick()
        {
            
        }

        protected override void HandleRefresh()
        {
            Models.Clear();
            foreach (var Parent in _service.GetAll())
            {
                Models.Add(Parent);
            }
        }
    }
}
