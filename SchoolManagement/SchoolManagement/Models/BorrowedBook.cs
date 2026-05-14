using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagement.Models;

public partial class BorrowedBook
{
    [Key]
    public int Id { get; set; }

    [Column("BookID")]
    public int BookId { get; set; }

    [Column("StudentID")]
    public int StudentId { get; set; }

    public DateOnly BorrowDate { get; set; }

    public DateOnly? ReturnDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreationDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditDateTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeleteDateTime { get; set; }

    [ForeignKey("BookId")]
    [InverseProperty("BorrowedBooks")]
    public virtual LibraryBook Book { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("BorrowedBooks")]
    public virtual Student Student { get; set; } = null!;
}
