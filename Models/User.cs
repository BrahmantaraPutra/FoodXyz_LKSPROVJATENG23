using System;
using System.Collections.Generic;

namespace FoodXyz_LKSPROV23JABAR.Models;

public partial class User
{
    public int IdUser { get; set; }

    public string Role { get; set; } = null!;

    public string Fullname { get; set; } = null!;

    public string Alamat { get; set; } = null!;

    public string Telpon { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual ICollection<Log> Logs { get; set; } = new List<Log>();

    public virtual ICollection<Transaksi> Transaksis { get; set; } = new List<Transaksi>();
}
