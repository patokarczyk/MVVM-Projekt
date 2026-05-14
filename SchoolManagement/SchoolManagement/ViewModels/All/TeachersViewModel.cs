using CommunityToolkit.Mvvm.Messaging;
using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.Teachers;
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
    class TeachersViewModel : BaseAllViewModel<TeacherDto, TeacherCreateDto, TeacherEditDto>
    {
        protected override BaseService<TeacherDto, TeacherCreateDto, TeacherEditDto> GetService()
        {
            return new TeacherService();
        }

        protected override void HandleAdd()
        {
            OpenViewMessage message = new OpenViewMessage()
            {
                WorkspaceToBeOpened = new TeacherAddViewModel()
            };
            WeakReferenceMessenger.Default.Send(message);
        }

        protected override void HandleClick()
        {
            
        }

        protected override void HandleRefresh()
        {
            Models.Clear();
            foreach (var Teacher in _service.GetAll())
            {
                Models.Add(Teacher);
            }
        }
    }
}
