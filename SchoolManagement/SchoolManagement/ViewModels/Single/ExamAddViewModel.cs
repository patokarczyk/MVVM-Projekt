using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.Exams;
using SchoolManagement.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.ViewModels.Single
{
    public class ExamAddViewModel :
        BaseAddViewModel<ExamDto, ExamCreateDto, ExamEditDto>
    {
        public int ClassId
        {
            get => Model.ClassId;
            set
            {
                if (Model.ClassId != value)
                {
                    Model.ClassId = value;
                    OnPropertyChanged(() => ClassId);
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
        public DateTime ExamDate
        {
            get => Model.ExamDate.ToDateTime(TimeOnly.FromTimeSpan(TimeSpan.Zero));
            set
            {
                if (Model.ExamDate.ToDateTime(TimeOnly.FromTimeSpan(TimeSpan.Zero)) != value)
                {
                    Model.ExamDate = DateOnly.FromDateTime(value);
                    OnPropertyChanged(() => ExamDate);
                }
            }
        }

        public override string ValidateProperty(string propertyName)
        {
            throw new NotImplementedException();
        }

        protected override BaseService<ExamDto, ExamCreateDto, ExamEditDto> GetService()
        {
            return new ExamService();
        }
    }
}
