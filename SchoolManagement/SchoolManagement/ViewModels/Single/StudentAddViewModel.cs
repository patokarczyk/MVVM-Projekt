using SchoolManagement.DTO.Students;
using SchoolManagement.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.ViewModels.Single
{
    public class StudentAddViewModel :
        BaseAddViewModel<StudentDto, StudentCreateDto, StudentEditDto>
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
        public bool Gender
        {
            get => Model.Gender;
            set
            {
                if (Model.Gender != value)
                {
                    Model.Gender = value;
                    OnPropertyChanged(() => Gender);
                }
            }
        }
        public DateTime BirthDate
        {
            get => Model.BirthDate.ToDateTime(TimeOnly.FromTimeSpan(TimeSpan.Zero));
            set
            {
                if (Model.BirthDate.ToDateTime(TimeOnly.FromTimeSpan(TimeSpan.Zero)) != value)
                {
                    Model.BirthDate = DateOnly.FromDateTime(value);
                    OnPropertyChanged(() => BirthDate);
                }
            }
        }

        protected override BaseService<StudentDto, StudentCreateDto, StudentEditDto> GetService()
        {
            return new StudentService();
        }

        public override string ValidateProperty(string propertyName)
        {
            if (propertyName == nameof(FirstName))
            {
                if (string.IsNullOrWhiteSpace(FirstName))
                {
                    return "This field is required";
                }
            }
            else if (propertyName == nameof(LastName))
            {
                if (string.IsNullOrWhiteSpace(LastName))
                {
                    return "This field is required";
                }
            }
            else if (propertyName == nameof(Gender))
            {
            }
            else if (propertyName == nameof(BirthDate))
            {
                if (BirthDate > DateTime.Now)
                    return "Birth Date cannot be in the future";
            }
            return string.Empty;
        }
    }
}
