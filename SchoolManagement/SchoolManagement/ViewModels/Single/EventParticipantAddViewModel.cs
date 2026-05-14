using CommunityToolkit.Mvvm.Messaging;
using SchoolManagement.DTO;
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
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SchoolManagement.ViewModels.Single
{
    public class EventParticipantAddViewModel :
        BaseAddViewModel<EventParticipantDto, EventParticipantCreateDto, EventParticipantEditDto>
    {
        public ICommand SelectStudentCommand { get; set; }
        public EventParticipantAddViewModel() 
        {
            SchoolEventService schoolEventService = new SchoolEventService();
            _SchoolEvents = new ObservableCollection<KeyValueDto>(schoolEventService.GetSchoolEvents());
            //StudentService StudentService = new StudentService();
            //_Students = new ObservableCollection<KeyValueDto>(StudentService.GetStudents());

            _SelectedStudentName = "Select Student";
            SelectStudentCommand = new BaseCommand(() => SelectStudent());
            WeakReferenceMessenger.Default
                .Register<SelectedMessage<StudentDto>>(this, (sender, e) => ReceiveStudent(e));
        }
        private void SelectStudent()
        {
            WeakReferenceMessenger.Default.Send(new OpenViewMessage() { WorkspaceToBeOpened = new SelectableStudentsViewModel() { WhoRequestedToSelect = this } });
        }

        private void ReceiveStudent(SelectedMessage<StudentDto> message)
        {
            if (message.WhoRequestedToSelect == this)
            {
                StudentId = message.SelectedObject.Id;
                SelectedStudentName = message.SelectedObject.FirstName + " " + message.SelectedObject.LastName;
            }
        }

        private string _SelectedStudentName;
        public string SelectedStudentName
        {
            get => _SelectedStudentName;
            set
            {
                if (value != _SelectedStudentName)
                {
                    _SelectedStudentName = value;
                    OnPropertyChanged(() => SelectedStudentName);
                }
            }
        }


        public int EventId
        {
            get => Model.EventId;
            set
            {
                if (Model.EventId != value)
                {
                    Model.EventId = value;
                    OnPropertyChanged(() => EventId);
                }
            }
        }

        public int StudentId
        {
            get => Model.StudentId;
            set
            {
                if (Model.StudentId != value)
                {
                    Model.StudentId = value;
                    OnPropertyChanged(() => StudentId);
                }
            }
        }

        private ObservableCollection<KeyValueDto> _SchoolEvents;
        public ObservableCollection<KeyValueDto> SchoolEvents
        {
            get => _SchoolEvents;
            set
            {
                if (value != _SchoolEvents)
                {
                    _SchoolEvents = value;
                    OnPropertyChanged(() => SchoolEvents);
                }
            }
        }

        private KeyValueDto _SelectedSchoolEvents;
        public KeyValueDto SelectedSchoolEvents
        {
            get => _SelectedSchoolEvents;
            set
            {
                if (value != _SelectedSchoolEvents)
                {
                    _SelectedSchoolEvents = value;
                    EventId = value.Key;
                    OnPropertyChanged(() => SelectedSchoolEvents);
                }
            }
        }
        private ObservableCollection<KeyValueDto> _Students;
        public ObservableCollection<KeyValueDto> Students
        {
            get => _Students;
            set
            {
                if (value != _Students)
                {
                    _Students = value;
                    OnPropertyChanged(() => Students);
                }
            }
        }

       
        protected override BaseService<EventParticipantDto, EventParticipantCreateDto, EventParticipantEditDto> GetService()
        {
            return new EventParticipantService();
        }

        public override string ValidateProperty(string propertyName)
        {
            if (propertyName == nameof(EventId))
            {
                if (EventId <= 0)
                {
                    return "Please chose Event";
                }
            }
            else if (propertyName == nameof(StudentId))
            {
                if (StudentId <= 0)
                {
                    return "Please chose Student";
                }
            }
            return string.Empty;
        }
    }
}
