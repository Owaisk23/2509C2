using System;
using System.Collections.Generic;

namespace CRUD.Models;

public partial class Clothe
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Brand { get; set; } = null!;

    public int Price { get; set; }
}
