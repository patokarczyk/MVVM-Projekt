using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.EventParticipants
{
    public class EventParticipantDto : BaseListDto
    {
        required public int EventId { get; set; }
        required public int StudentId { get; set; }
        required public string StudentName { get; set; }
        required public string EventName { get; set; }
    }
}
