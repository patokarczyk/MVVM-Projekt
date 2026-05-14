using CommunityToolkit.Mvvm.Messaging;
using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.SchoolEvents;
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
    class SchoolEventsViewModel : BaseAllViewModel<SchoolEventDto, SchoolEventCreateDto, SchoolEventEditDto>
    {
        protected override BaseService<SchoolEventDto, SchoolEventCreateDto, SchoolEventEditDto> GetService()
        {
            return new SchoolEventService();
        }

        protected override void HandleAdd()
        {
            OpenViewMessage message = new OpenViewMessage()
            {
                WorkspaceToBeOpened = new SchoolEventAddViewModel()
            };
            WeakReferenceMessenger.Default.Send(message);
        }

        protected override void HandleClick()
        {
            
        }

        protected override void HandleRefresh()
        {
            Models.Clear();
            foreach (var SchoolEvent in _service.GetAll())
            {
                Models.Add(SchoolEvent);
            }
        }
    }
}
