using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.SchoolEvents
{
    public class SchoolEventDto : BaseListDto
    {
        required public string EventName { get; set; }
        required public DateOnly EventDate { get; set; }
    }
}
