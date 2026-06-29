using eTicaret.Models.Enums;
using System;
using System.Collections.Generic;

namespace eTicaret.Models;

public partial class Kategori
{
    public int Id { get; set; }

    public string KategoriAdi { get; set; } = null!;

    public KategoriTuru KategoriTuru { get; set; }

    public virtual ICollection<Urunler> Urunlers { get; set; } = new List<Urunler>();
}
