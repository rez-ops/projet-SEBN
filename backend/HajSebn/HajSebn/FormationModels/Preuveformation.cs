using System;
using System.Collections.Generic;

namespace HajSebn.FormationModels;

public partial class Preuveformation
{
    public int Idpreuve { get; set; }

    public string Nompreuve { get; set; } = null!;

    public int Idtheme { get; set; }

    public int Createur { get; set; }

    public int Idzone { get; set; }

    public DateTime Datecreation { get; set; }

    public virtual Formateur CreateurNavigation { get; set; } = null!;

    public virtual Themeformation IdthemeNavigation { get; set; } = null!;

    public virtual Zone IdzoneNavigation { get; set; } = null!;

    public virtual ICollection<Preuveoperateur> Preuveoperateurs { get; set; } = new List<Preuveoperateur>();
}
