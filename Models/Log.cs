using System;
using System.Collections.Generic;

namespace FoodXyz_LKSPROV23JABAR.Models;

public partial class Log
{
    public int IdLog { get; set; }

    public DateTime? Waktu { get; set; }

    public string Aktivitas { get; set; } = null!;

    public int IdUser { get; set; }

    public virtual User IdUserNavigation { get; set; } = null!;
}
