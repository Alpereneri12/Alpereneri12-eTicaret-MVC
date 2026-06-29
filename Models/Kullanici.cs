using System;
using System.Collections.Generic;

namespace eTicaret.Models;

public partial class Kullanici
{
    public int Id { get; set; }

    public int? KullaniciTuru { get; set; }

    public string? KullaniciAdi { get; set; }

    public string? Sifre { get; set; }
}
