using SchoolManagement.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.Helpers.Messages
{
    public class OpenViewMessage
    {
        required public WorkspaceViewModel WorkspaceToBeOpened { get; set; }
    }
}
