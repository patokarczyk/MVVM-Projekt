using CommunityToolkit.Mvvm.Messaging;
using SchoolManagement.DTO;
using SchoolManagement.DTO.Classes;
using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.Students;
using SchoolManagement.Helpers.Messages;
using SchoolManagement.Helpers;
using SchoolManagement.Models;
using SchoolManagement.Services;
using SchoolManagement.ViewModels.Selectable;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using SchoolManagement.DTO.Teachers;

namespace SchoolManagement.ViewModels.Single
{
    public class ClassAddViewModel :
        BaseAddViewModel<ClassDto, ClassCreateDto, ClassEditDto>
    {
        public ICommand SelectTeacherCommand { get; set; }
        public ClassAddViewModel()
        {
            _SelectedTeacherName = "Select Teacher";
            SelectTeacherCommand = new BaseCommand(() => SelectTeacher());
            WeakReferenceMessenger.Default
                .Register<SelectedMessage<TeacherDto>>(this, (sender, e) => ReceiveTeacher(e));
        }
        private void SelectTeacher()
        {
            WeakReferenceMessenger.Default.Send(new OpenViewMessage() { WorkspaceToBeOpened = new SelectableTeachersViewModel() { WhoRequestedToSelect = this } });
        }

        private void ReceiveTeacher(SelectedMessage<TeacherDto> message)
        {
            if (message.WhoRequestedToSelect == this)
            {
                TeacherId = message.SelectedObject.Id;
                SelectedTeacherName = message.SelectedObject.FirstName + " " + message.SelectedObject.LastName;
            }
        }

        private string _SelectedTeacherName;
        public string SelectedTeacherName
        {
            get => _SelectedTeacherName;
            set
            {
                if (value != _SelectedTeacherName)
                {
                    _SelectedTeacherName = value;
                    OnPropertyChanged(() => SelectedTeacherName);
                }
            }
        }
        public string ClassName
        {
            get => Model.ClassName;
            set
            {
                if (Model.ClassName != value)
                {
                    Model.ClassName = value;
                    OnPropertyChanged(() => ClassName);

                }
            }
        }
        public int TeacherId
        {
            get => Model.TeacherId;
            set
            {
                if (Model.TeacherId != value)
                {
                    Model.TeacherId = value;
                    OnPropertyChanged(() => TeacherId);

                }
            }
        }

        public override string ValidateProperty(string propertyName)
        {
            throw new NotImplementedException();
        }

        protected override BaseService<ClassDto, ClassCreateDto, ClassEditDto> GetService()
        {
            return new ClassService();
        }
    }
}
