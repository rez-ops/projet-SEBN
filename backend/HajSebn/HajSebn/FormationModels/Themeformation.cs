using System;
using System.Collections.Generic;

namespace HajSebn.FormationModels;

public partial class Themeformation
{
    public int Idtheme { get; set; }

    public string Nomtheme { get; set; } = null!;

    public virtual ICollection<Preuveformation> Preuveformations { get; set; } = new List<Preuveformation>();
}
