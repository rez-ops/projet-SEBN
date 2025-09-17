using System;
using System.Collections.Generic;

namespace HajSebn.FormationModels;

public partial class Operateur
{
    public int Matricule { get; set; }

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public int Idshift { get; set; }

    public virtual Shift IdshiftNavigation { get; set; } = null!;

    public virtual ICollection<Preuveoperateur> Preuveoperateurs { get; set; } = new List<Preuveoperateur>();
}
