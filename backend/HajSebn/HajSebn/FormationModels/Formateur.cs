using System;
using System.Collections.Generic;

namespace HajSebn.FormationModels;

public partial class Formateur
{
    public int Matricule { get; set; }

    public string Role { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string Motdepasse { get; set; } = null!;

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public int Idshift { get; set; }

    public virtual Shift IdshiftNavigation { get; set; } = null!;

    public virtual ICollection<Preuveformation> Preuveformations { get; set; } = new List<Preuveformation>();
}
