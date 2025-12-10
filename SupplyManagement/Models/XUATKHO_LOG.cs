using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SupplyManagement.Models;

[Table("XUATKHO_LOG")]
public partial class XUATKHO_LOG
{
    [Key]
    public int ID { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string MAHD { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string MASP { get; set; } = null!;

    public int? SOLUONGBAN { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NGAYBAN { get; set; }

    [StringLength(50)]
    public string? NGUOILAP { get; set; }

    [StringLength(50)]
    public string? NGUOIMUA { get; set; }
}
