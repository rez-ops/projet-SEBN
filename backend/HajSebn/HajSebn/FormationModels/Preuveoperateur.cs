using System;
using System.Collections.Generic;

namespace HajSebn.FormationModels;

public partial class Preuveoperateur
{
    public int Matriculeoperateur { get; set; }

    public int Idpreuve { get; set; }

    public int Idniveau { get; set; }

    public DateTime Datepassage { get; set; }

    public bool? Valide { get; set; }

    public virtual Niveau IdniveauNavigation { get; set; } = null!;

    public virtual Preuveformation IdpreuveNavigation { get; set; } = null!;

    public virtual Operateur MatriculeoperateurNavigation { get; set; } = null!;
}
