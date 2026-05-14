using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.EventParticipants
{
    public class EventParticipantEditDto
    {
        required public int EventId { get; set; }
        required public int StudentId { get; set; }
    }
}
