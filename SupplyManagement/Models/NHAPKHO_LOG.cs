using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SupplyManagement.Models;

[Table("NHAPKHO_LOG")]
public partial class NHAPKHO_LOG
{
    [Key]
    public int ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? MAHDNHAP { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? MASP { get; set; }

    public int? SOLUONGNHAP { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NGAYNHAP { get; set; }

    [StringLength(50)]
    public string? NGUOINHAP { get; set; }
}
