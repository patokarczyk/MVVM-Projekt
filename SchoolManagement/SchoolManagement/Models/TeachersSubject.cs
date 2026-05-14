using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagement.Models;

public partial class TeachersSubject
{
    [Key]
    public int Id { get; set; }

    [Column("TeacherID")]
    public int TeacherId { get; set; }

    [Column("SubjectID")]
    public int SubjectId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreationDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeleteDateTime { get; set; }

    [ForeignKey("SubjectId")]
    [InverseProperty("TeachersSubjects")]
    public virtual Subject Subject { get; set; } = null!;

    [ForeignKey("TeacherId")]
    [InverseProperty("TeachersSubjects")]
    public virtual Teacher Teacher { get; set; } = null!;
}
