using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.SchoolEvents;
using SchoolManagement.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.ViewModels.Single
{
    public class SchoolEventAddViewModel :
        BaseAddViewModel<SchoolEventDto, SchoolEventCreateDto, SchoolEventEditDto>
    {
        public string EventName
        {
            get => Model.EventName;
            set
            {
                if (Model.EventName != value)
                {
                    Model.EventName = value;
                    OnPropertyChanged(() => EventName);
                }
            }
        }
        public DateTime EventDate
        {
            get => Model.EventDate.ToDateTime(TimeOnly.FromTimeSpan(TimeSpan.Zero));
            set
            {
                if (Model.EventDate.ToDateTime(TimeOnly.FromTimeSpan(TimeSpan.Zero)) != value)
                {
                    Model.EventDate = DateOnly.FromDateTime(value);
                    OnPropertyChanged(() => EventDate);
                }
            }
        }

        public override string ValidateProperty(string propertyName)
        {
            throw new NotImplementedException();
        }

        protected override BaseService<SchoolEventDto, SchoolEventCreateDto, SchoolEventEditDto> GetService()
        {
            return new SchoolEventService();
        }
    }
}
