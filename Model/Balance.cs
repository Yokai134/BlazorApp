using BlazorApp.Model;
using System;
using System.Collections.Generic;

namespace BlazorApp.Model;

public partial class Balance
{
    public int Id { get; set; }

    public int Resourcesid { get; set; }

    public int Measureid { get; set; }

    public int Countresources { get; set; }

    public virtual Measure? Measure { get; set; }

    public virtual Resource? Resources { get; set; }
}
