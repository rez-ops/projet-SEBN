using System;
using System.Collections.Generic;

namespace HajSebn.FormationModels;

public partial class Zone
{
    public int Idzone { get; set; }

    public string Nomzone { get; set; } = null!;

    public virtual ICollection<Preuveformation> Preuveformations { get; set; } = new List<Preuveformation>();
}
