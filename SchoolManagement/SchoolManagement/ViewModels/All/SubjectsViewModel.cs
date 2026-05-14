using CommunityToolkit.Mvvm.Messaging;
using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.Subjects;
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
    class SubjectsViewModel : BaseAllViewModel<SubjectDto, SubjectCreateDto, SubjectEditDto>
    {
        protected override BaseService<SubjectDto, SubjectCreateDto, SubjectEditDto> GetService()
        {
            return new SubjectService();
        }

        protected override void HandleAdd()
        {
            OpenViewMessage message = new OpenViewMessage()
            {
                WorkspaceToBeOpened = new SubjectAddViewModel()
            };
            WeakReferenceMessenger.Default.Send(message);
        }

        protected override void HandleClick()
        {
            
        }

        protected override void HandleRefresh()
        {
            Models.Clear();
            foreach (var Subject in _service.GetAll())
            {
                Models.Add(Subject);
            }
        }
    }
}
