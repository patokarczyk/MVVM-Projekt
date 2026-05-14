using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.Helpers.Messages
{
    internal class SelectedMessage<SelectedObjectType>
    {
        public required SelectedObjectType SelectedObject { get; set; }
        public required object WhoRequestedToSelect { get; set; }
    }
}
