using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagement.Models;

public partial class ExamResult
{
    [Key]
    public int Id { get; set; }

    [Column("ExamID")]
    public int ExamId { get; set; }

    [Column("StudentID")]
    public int StudentId { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal Score { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreationDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeleteDateTime { get; set; }

    [ForeignKey("ExamId")]
    [InverseProperty("ExamResults")]
    public virtual Exam Exam { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("ExamResults")]
    public virtual Student Student { get; set; } = null!;
}
