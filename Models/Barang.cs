using System;
using System.Collections.Generic;

namespace FoodXyz_LKSPROV23JABAR.Models;

public partial class Barang
{
    public int IdBarang { get; set; }

    public string KodeBarang { get; set; } = null!;

    public string NamaBarang { get; set; } = null!;

    public DateOnly ExpiredDate { get; set; }

    public long JumlahBarang { get; set; }

    public string Satuan { get; set; } = null!;

    public long HargaSatuan { get; set; }

    public virtual ICollection<Transaksi> Transaksis { get; set; } = new List<Transaksi>();
}
