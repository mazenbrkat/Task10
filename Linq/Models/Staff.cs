using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Linq.Models;

[Table("staffs")]
public partial class Staff
{
    [Key]
    [Column("staff_id")]
    public int StaffId { get; set; }

    [Column("first_name")]
    [StringLength(50)]
    public string? FirstName { get; set; }

    [Column("last_name")]
    [StringLength(50)]
    public string? LastName { get; set; }

    [Column("email")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Email { get; set; }

    [Column("phone")]
    [StringLength(25)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [Column("active")]
    public bool? Active { get; set; }

    [Column("store_id")]
    public int? StoreId { get; set; }

    [Column("manager_id")]
    public int? ManagerId { get; set; }

    [InverseProperty("Manager")]
    public virtual ICollection<Staff> InverseManager { get; set; } = new List<Staff>();

    [ForeignKey("ManagerId")]
    [InverseProperty("InverseManager")]
    public virtual Staff? Manager { get; set; }

    [InverseProperty("Staff")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    [ForeignKey("StoreId")]
    [InverseProperty("Staff")]
    public virtual Store? Store { get; set; }
}
