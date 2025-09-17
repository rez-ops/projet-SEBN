using System;
using System.Collections.Generic;

namespace HajSebn.FormationModels;

public partial class Niveau
{
    public int Idniveau { get; set; }

    public string Nomniveau { get; set; } = null!;

    public virtual ICollection<Preuveoperateur> Preuveoperateurs { get; set; } = new List<Preuveoperateur>();
}
