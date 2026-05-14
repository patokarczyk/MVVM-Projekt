using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using SchoolManagement.DTO.Students;
using SchoolManagement.Helpers.Messages;
using SchoolManagement.ViewModels.All;

namespace SchoolManagement.ViewModels.Selectable
{
    internal class SelectableStudentsViewModel : StudentsViewModel
    {
        public required object WhoRequestedToSelect { get; set; }

        protected override void HandleClick()
        {
            WeakReferenceMessenger.Default.Send(new SelectedMessage<StudentDto>() { SelectedObject = SelectedModel, WhoRequestedToSelect = WhoRequestedToSelect });
            OnRequestClose();
        }
    }
}
