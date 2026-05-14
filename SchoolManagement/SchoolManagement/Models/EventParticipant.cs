using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagement.Models;

public partial class EventParticipant
{
    [Key]
    public int Id { get; set; }

    [Column("EventID")]
    public int EventId { get; set; }

    [Column("StudentID")]
    public int StudentId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreationDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeleteDateTime { get; set; }

    [ForeignKey("EventId")]
    [InverseProperty("EventParticipants")]
    public virtual SchoolEvent Event { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("EventParticipants")]
    public virtual Student Student { get; set; } = null!;
}
