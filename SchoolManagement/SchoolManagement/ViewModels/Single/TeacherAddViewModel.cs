using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.Teachers;
using SchoolManagement.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.ViewModels.Single
{
    public class TeacherAddViewModel :
        BaseAddViewModel<TeacherDto, TeacherCreateDto, TeacherEditDto>
    {
        public string FirstName
        {
            get => Model.FirstName;
            set
            {
                if (Model.FirstName != value)
                {
                    Model.FirstName = value;
                    OnPropertyChanged(() => FirstName);
                }
            }
        }
        public string LastName
        {
            get => Model.LastName;
            set
            {
                if (Model.LastName != value)
                {
                    Model.LastName = value;
                    OnPropertyChanged(() => LastName);
                }
            }
        }
        public DateTime HireDate
        {
            get => Model.HireDate.ToDateTime(TimeOnly.FromTimeSpan(TimeSpan.Zero));
            set
            {
                if (Model.HireDate.ToDateTime(TimeOnly.FromTimeSpan(TimeSpan.Zero)) != value)
                {
                    Model.HireDate = DateOnly.FromDateTime(value);
                    OnPropertyChanged(() => HireDate);
                }
            }
        }

        public override string ValidateProperty(string propertyName)
        {
            throw new NotImplementedException();
        }

        protected override BaseService<TeacherDto, TeacherCreateDto, TeacherEditDto> GetService()
        {
            return new TeacherService();
        }
    }
}
