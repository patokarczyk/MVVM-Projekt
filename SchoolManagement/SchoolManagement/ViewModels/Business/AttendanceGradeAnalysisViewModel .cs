using SchoolManagement.DTO.AttendanceGradeAnalysis;
using SchoolManagement.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.ViewModels.Business
{
    class AttendanceGradeAnalysisViewModel : BaseAllViewModel<AttendanceGradeAnalysisDto, object, object>
    {
        protected override void HandleClick() { }
        protected override void HandleAdd() { }

        protected override void HandleRefresh()
        {
            Models.Clear();
            var items = ((AttendanceGradeAnalysisService)_service).GetAll();
            foreach (var item in items)
                Models.Add(item);
        }

        protected override BaseService<AttendanceGradeAnalysisDto, object, object> GetService()
        {
            return new AttendanceGradeAnalysisService();
        }
    }
}

