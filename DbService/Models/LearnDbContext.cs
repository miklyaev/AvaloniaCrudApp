using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DbService.Models;

public partial class LearnDbContext : DbContext
{
    public LearnDbContext()
    {
    }

    public LearnDbContext(DbContextOptions<LearnDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TAuthor> TAuthors { get; set; }

    public virtual DbSet<TBook> TBooks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("history", "postgres_fdw");

        modelBuilder.Entity<TAuthor>(entity =>
        {
            entity.HasKey(e => e.AuthorId);

            entity.ToTable("t_author");

            entity.Property(e => e.AuthorId).HasColumnName("author_id");
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<TBook>(entity =>
        {
            entity.HasKey(e => e.BookId);

            entity.ToTable("t_book");

            entity.HasIndex(e => e.AuthorId, "IX_t_book_author_id");

            entity.Property(e => e.BookId).HasColumnName("book_id");
            entity.Property(e => e.AuthorId).HasColumnName("author_id");
            entity.Property(e => e.IssueDate).HasColumnName("issue_date");
            entity.Property(e => e.Pages).HasColumnName("pages");
            entity.Property(e => e.Title).HasColumnName("title");

            entity.HasOne(d => d.Author).WithMany(p => p.TBooks).HasForeignKey(d => d.AuthorId);
        });
        modelBuilder.HasSequence("tep_report_columns_id_seq", "history");
        modelBuilder.HasSequence("tep_report_rows_id_seq", "history");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
