using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LinqApp.Models;

[Table("category_logs")]
public partial class CategoryLog
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("message")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Message { get; set; }

    [Column("date")]
    public DateTime? Date { get; set; }
}
