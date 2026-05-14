using CommunityToolkit.Mvvm.Messaging;
using SchoolManagement.DTO.Classes;
using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.Students;
using SchoolManagement.Helpers.Messages;
using SchoolManagement.Models;
using SchoolManagement.Services;
using SchoolManagement.ViewModels.Single;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.ViewModels.All
{
    class ClassesViewModel : BaseAllViewModel<ClassDto, ClassCreateDto, ClassEditDto>
    {
        protected override BaseService<ClassDto, ClassCreateDto, ClassEditDto> GetService()
        {
            return new ClassService();
        }

        protected override void HandleAdd()
        {
            OpenViewMessage message = new OpenViewMessage()
            {
                WorkspaceToBeOpened = new ClassAddViewModel()
            };
            WeakReferenceMessenger.Default.Send(message);
        }

        protected override void HandleClick()
        {
            
        }

        protected override void HandleRefresh()
        {
            Models.Clear();
            foreach (var Classe in _service.GetAll())
            {
                Models.Add(Classe);
            }
        }
    }
}
