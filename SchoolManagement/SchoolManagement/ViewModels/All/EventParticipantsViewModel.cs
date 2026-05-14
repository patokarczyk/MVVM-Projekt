using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;
using SchoolManagement.DTO;
using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.Students;
using SchoolManagement.Helpers;
using SchoolManagement.Helpers.Messages;
using SchoolManagement.Models;
using SchoolManagement.Services;
using SchoolManagement.ViewModels.Selectable;
using SchoolManagement.ViewModels.Single;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SchoolManagement.ViewModels.All
{
    class EventParticipantsViewModel : BaseAllViewModel<EventParticipantDto, EventParticipantCreateDto, EventParticipantEditDto>
    {
        public ICommand SelectStudentCommand { get; set; }
        protected override BaseService<EventParticipantDto, EventParticipantCreateDto, EventParticipantEditDto> GetService()
        {
            return new EventParticipantService();
        }

        public EventParticipantsViewModel()
        {
            SchoolEventService schoolEventService = new SchoolEventService();
            var events = schoolEventService.GetSchoolEvents().ToList();
            events.Insert(0, new KeyValueDto { Key = 0, Value = "All" });
            _SchoolEvents = new ObservableCollection<KeyValueDto>(events);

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

        protected override void HandleAdd()
        {
            OpenViewMessage message = new OpenViewMessage()
            {
                WorkspaceToBeOpened = new EventParticipantAddViewModel()
            };
            WeakReferenceMessenger.Default.Send(message);
        }

        protected override void HandleClick()
        {
            
        }

        protected override void HandleRefresh()
        {
            Models.Clear();
            var filtered = ((EventParticipantService)_service).GetSorted(SearchText, SelectedSchoolEvents?.Key, StudentId);
            foreach (var item in filtered)
            {
                Models.Add(item);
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
                    OnPropertyChanged(() => SelectedSchoolEvents);
                    HandleRefresh();
                }
            }
        }

        private KeyValueDto? _selectedEvent;
        public KeyValueDto? SelectedEvent
        {
            get => _selectedEvent;
            set
            {
                if (_selectedEvent != value)
                {
                    _selectedEvent = value;
                    OnPropertyChanged(() => SelectedEvent);
                    HandleRefresh();
                }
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
        private int _studentId;
        public int StudentId
        {
            get => _studentId;
            set
            {
                if (_studentId != value)
                {
                    _studentId = value;
                    OnPropertyChanged(() => StudentId);
                    HandleRefresh() ;
                }
            }
        }
    }
}