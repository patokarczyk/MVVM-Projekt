using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagement.Models;

public partial class ClassSchedule
{
    [Key]
    public int Id { get; set; }

    [Column("ClassID")]
    public int ClassId { get; set; }

    [Column("SubjectID")]
    public int SubjectId { get; set; }

    [Column("TeacherID")]
    public int TeacherId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string LessonDay { get; set; } = null!;

    public TimeOnly LessonTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreationDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeleteDateTime { get; set; }

    [ForeignKey("ClassId")]
    [InverseProperty("ClassSchedules")]
    public virtual Class Class { get; set; } = null!;

    [ForeignKey("SubjectId")]
    [InverseProperty("ClassSchedules")]
    public virtual Subject Subject { get; set; } = null!;

    [ForeignKey("TeacherId")]
    [InverseProperty("ClassSchedules")]
    public virtual Teacher Teacher { get; set; } = null!;
}
