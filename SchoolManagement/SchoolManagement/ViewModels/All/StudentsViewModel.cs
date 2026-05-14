using CommunityToolkit.Mvvm.Messaging;
using SchoolManagement.DTO.Students;
using SchoolManagement.Helpers;
using SchoolManagement.Helpers.Messages;
using SchoolManagement.Services;
using SchoolManagement.ViewModels.Single;
using SchoolManagement.ViewModels.Single;
using SchoolManagement.Views.All;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.ViewModels.All
{
    class StudentsViewModel : BaseAllViewModel<StudentDto, StudentCreateDto, StudentEditDto>
    {

        protected override BaseService<StudentDto, StudentCreateDto, StudentEditDto> GetService()
        {
            return new StudentService();
        }

        protected override void HandleAdd()
        {
            OpenViewMessage message = new OpenViewMessage()
            {
                WorkspaceToBeOpened = new StudentAddViewModel()
            };
            WeakReferenceMessenger.Default.Send(message);
        }

        protected override void HandleClick()
        {
            
        }

        protected override void HandleRefresh()
        {
            Models.Clear();
            var filtered = ((StudentService)_service).GetSorted(SearchText, GenderFilter, BirthDateFrom, BirthDateTo);
            foreach (var item in filtered)
            {
                Models.Add(item);
            }
        }

        private bool? _GenderFilter = null;
        public bool? GenderFilter
        {
            get => _GenderFilter;
            set
            {
                if (_GenderFilter != value)
                {
                    _GenderFilter = value;
                    OnPropertyChanged(() => GenderFilter);
                    HandleRefresh();
                }
            }
        }
        public List<GenderFilterOption> GenderFilterOptions { get; } = new List<GenderFilterOption>
        {
            new GenderFilterOption { Value = null, DisplayName = "All" },
            new GenderFilterOption { Value = true, DisplayName = "Male" },
            new GenderFilterOption { Value = false, DisplayName = "Female" },
        };

        private DateTime? _BirthDateFrom;
        public DateTime? BirthDateFrom
        {
            get => _BirthDateFrom;
            set
            {
                if (_BirthDateFrom != value)
                {
                    _BirthDateFrom = value;
                    OnPropertyChanged(() => BirthDateFrom);
                    HandleRefresh();
                }
            }
        }

        private DateTime? _BirthDateTo;
        public DateTime? BirthDateTo
        {
            get => _BirthDateTo;
            set
            {
                if (_BirthDateTo != value)
                {
                    _BirthDateTo = value;
                    OnPropertyChanged(() => BirthDateTo);
                    HandleRefresh();
                }
            }
        }
    }
}
