using SchoolManagement.DTO.EventParticipants;
using SchoolManagement.DTO.Subjects;
using SchoolManagement.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.ViewModels.Single
{
    public class SubjectAddViewModel :
        BaseAddViewModel<SubjectDto, SubjectCreateDto, SubjectEditDto>
    {
        public string SubjectName
        {
            get => Model.SubjectName;
            set
            {
                if (Model.SubjectName != value)
                {
                    Model.SubjectName = value;
                    OnPropertyChanged(() => SubjectName);
                }
            }
        }

        public override string ValidateProperty(string propertyName)
        {
            throw new NotImplementedException();
        }

        protected override BaseService<SubjectDto, SubjectCreateDto, SubjectEditDto> GetService()
        {
            return new SubjectService();
        }
    }
}
