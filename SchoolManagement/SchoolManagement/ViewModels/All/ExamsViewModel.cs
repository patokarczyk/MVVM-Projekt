using CommunityToolkit.Mvvm.Messaging;
using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.Exams;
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
    class ExamsViewModel : BaseAllViewModel<ExamDto, ExamCreateDto, ExamEditDto>
    {
        protected override BaseService<ExamDto, ExamCreateDto, ExamEditDto> GetService()
        {
            return new ExamService();
        }

        protected override void HandleAdd()
        {
            OpenViewMessage message = new OpenViewMessage()
            {
                WorkspaceToBeOpened = new ExamAddViewModel()
            };
            WeakReferenceMessenger.Default.Send(message);
        }

        protected override void HandleClick()
        {
         
        }

        protected override void HandleRefresh()
        {
            Models.Clear();
            foreach (var Exam in _service.GetAll())
            {
                Models.Add(Exam);
            }
        }
    }
}
