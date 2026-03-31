using System;
using System.Collections.Generic;

namespace DbService.Models;

public partial class TAuthor
{
    public int AuthorId { get; set; }

    public string? Name { get; set; }

    public int? Age { get; set; }

    public virtual ICollection<TBook> TBooks { get; set; } = new List<TBook>();
}
