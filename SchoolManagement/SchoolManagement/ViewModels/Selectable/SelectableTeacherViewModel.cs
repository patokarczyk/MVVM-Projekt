using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using SchoolManagement.Helpers.Messages;
using SchoolManagement.ViewModels.All;
using SchoolManagement.DTO.Teachers;

namespace SchoolManagement.ViewModels.Selectable
{
    internal class SelectableTeachersViewModel : TeachersViewModel
    {
        public required object WhoRequestedToSelect { get; set; }

        protected override void HandleClick()
        {
            WeakReferenceMessenger.Default.Send(new SelectedMessage<TeacherDto>() { SelectedObject = SelectedModel, WhoRequestedToSelect = WhoRequestedToSelect });
            OnRequestClose();
        }
    }
}
