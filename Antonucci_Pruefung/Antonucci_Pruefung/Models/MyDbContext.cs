using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Antonucci_Pruefung.Models;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Klassen> Klassens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=Klassen;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Klassen>(entity =>
        {
            entity.HasKey(e => e.StundenplanId).HasName("PK__Klassen__121670BCF6E45BD0");

            entity.ToTable("Klassen");

            entity.Property(e => e.StundenplanId).HasColumnName("StundenplanID");
            entity.Property(e => e.Klasse).HasMaxLength(5);
            entity.Property(e => e.Lehrer).HasMaxLength(100);
            entity.Property(e => e.Schulzimmer).HasMaxLength(20);
            entity.Property(e => e.Uhrzeit).HasPrecision(0);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
