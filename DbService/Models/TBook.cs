using System;
using System.Collections.Generic;

namespace DbService.Models;

public partial class TBook
{
    public int BookId { get; set; }

    public string? Title { get; set; }

    public int? Pages { get; set; }

    public int? AuthorId { get; set; }

    public DateTime? IssueDate { get; set; }

    public virtual TAuthor? Author { get; set; }
}
