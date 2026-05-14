using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SchoolManagement.DTO.LibraryBookUsage;
using SchoolManagement.Services;

namespace SchoolManagement.ViewModels.Business
{
    internal class LibraryBookUsageViewModel : BaseAllViewModel<LibraryBookUsageDto, object, object>
    {
        protected override BaseService<LibraryBookUsageDto, object, object> GetService() => null!;

        protected override void HandleAdd() { }
        protected override void HandleClick() { }

        protected override void HandleRefresh()
        {
            Models.Clear();
            var items = new LibraryBookUsageService().GetAll();
            foreach (var item in items)
                Models.Add(item);
        }
    }
}
