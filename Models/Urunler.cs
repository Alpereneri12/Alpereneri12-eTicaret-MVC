using System;
using System.Collections.Generic;

namespace eTicaret.Models;

public partial class Urunler
{
    public int Id { get; set; }

    public string UrunAdi { get; set; } = null!;

    public decimal Fiyat { get; set; }

    public int? KategoriId { get; set; } //? null olabilir anlamına geliyor

    public virtual Kategori? Kategori { get; set; }
}
