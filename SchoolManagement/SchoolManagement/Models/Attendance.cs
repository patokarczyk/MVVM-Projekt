using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagement.Models;

[Table("Attendance")]
public partial class Attendance
{
    [Key]
    public int Id { get; set; }

    [Column("StudentID")]
    public int StudentId { get; set; }

    [Column("ClassID")]
    public int ClassId { get; set; }

    public bool Present { get; set; }

    public DateOnly AttendanceDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreationDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeleteDateTime { get; set; }

    [ForeignKey("ClassId")]
    [InverseProperty("Attendances")]
    public virtual Class Class { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("Attendances")]
    public virtual Student Student { get; set; } = null!;
}
