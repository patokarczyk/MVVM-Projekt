using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.SchoolEvents
{
    public class SchoolEventCreateDto
    {
        required public string EventName { get; set; }
        required public DateOnly EventDate { get; set; }
    }
}
