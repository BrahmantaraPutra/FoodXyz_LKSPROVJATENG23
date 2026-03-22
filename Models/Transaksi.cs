using System;
using System.Collections.Generic;

namespace FoodXyz_LKSPROV23JABAR.Models;

public partial class Transaksi
{
    public int IdTransaksi { get; set; }

    public string NoTransaksi { get; set; } = null!;

    public DateTime? TglTransaksi { get; set; }

    public long TotalBayar { get; set; }

    public int IdUser { get; set; }

    public int IdBarang { get; set; }

    public virtual Barang IdBarangNavigation { get; set; } = null!;

    public virtual User IdUserNavigation { get; set; } = null!;
}
