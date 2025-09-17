using System;
using System.Collections.Generic;

namespace HajSebn.FormationModels;

public partial class Shift
{
    public int Idshift { get; set; }

    public string Nomshift { get; set; } = null!;

    public virtual ICollection<Formateur> Formateurs { get; set; } = new List<Formateur>();

    public virtual ICollection<Operateur> Operateurs { get; set; } = new List<Operateur>();
}
