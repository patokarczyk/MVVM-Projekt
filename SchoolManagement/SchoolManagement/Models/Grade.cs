using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagement.Models;

public partial class Grade
{
    [Key]
    public int Id { get; set; }

    [Column("StudentID")]
    public int StudentId { get; set; }

    [Column("SubjectID")]
    public int SubjectId { get; set; }

    [Column("TeacherID")]
    public int TeacherId { get; set; }

    [Column(TypeName = "decimal(3, 1)")]
    public decimal GradeValue { get; set; }

    public DateOnly GradeDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreationDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeleteDateTime { get; set; }

    [ForeignKey("StudentId")]
    [InverseProperty("Grades")]
    public virtual Student Student { get; set; } = null!;

    [ForeignKey("SubjectId")]
    [InverseProperty("Grades")]
    public virtual Subject Subject { get; set; } = null!;

    [ForeignKey("TeacherId")]
    [InverseProperty("Grades")]
    public virtual Teacher Teacher { get; set; } = null!;
}
