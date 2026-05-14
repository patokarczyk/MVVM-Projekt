using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.Grades;
using SchoolManagement.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.ViewModels.Single
{
    public class GradeAddViewModel :
        BaseAddViewModel<GradeDto, GradeCreateDto, GradeEditDto>
    {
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
        public int SubjectId
        {
            get => Model.SubjectId;
            set
            {
                if (Model.SubjectId != value)
                {
                    Model.SubjectId = value;
                    OnPropertyChanged(() => SubjectId);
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
        public decimal GradeValue
        {
            get => Model.GradeValue;
            set
            {
                if (Model.GradeValue != value)
                {
                    Model.GradeValue = value;
                    OnPropertyChanged(() => GradeValue);
                }
            }
        }
        public DateTime GradeDate
        {
            get => Model.GradeDate.ToDateTime(TimeOnly.FromTimeSpan(TimeSpan.Zero));
            set
            {
                if (Model.GradeDate.ToDateTime(TimeOnly.FromTimeSpan(TimeSpan.Zero)) != value)
                {
                    Model.GradeDate = DateOnly.FromDateTime(value);
                    OnPropertyChanged(() => GradeDate);
                }
            }
        }

        public override string ValidateProperty(string propertyName)
        {
            throw new NotImplementedException();
        }

        protected override BaseService<GradeDto, GradeCreateDto, GradeEditDto> GetService()
        {
            return new GradeService();
        }
    }
}
