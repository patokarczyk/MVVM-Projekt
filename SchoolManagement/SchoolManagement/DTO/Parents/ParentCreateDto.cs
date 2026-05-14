using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.DTO.Parents
{
    public class ParentCreateDto
    {
        required public string FirstName { get; set; }
        required public string LastName { get; set; }
        required public string Phone { get; set; }
        required public string Email { get; set; }

    }
}
