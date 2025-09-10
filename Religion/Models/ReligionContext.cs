using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace Religion.Models;

public partial class ReligionContext : DbContext
{
    public ReligionContext()
    {
    }

    public ReligionContext(DbContextOptions<ReligionContext> options, IConfiguration configuration)
        : base(options)
    {
        Configuration = configuration;

    }

    public IConfiguration Configuration { get; }
    public virtual DbSet<Belief> Beliefs { get; set; }

    public virtual DbSet<HolyText> HolyTexts { get; set; }

    public virtual DbSet<Leader> Leaders { get; set; }

    public virtual DbSet<Practice> Practices { get; set; }

    public virtual DbSet<ReligousGroup> ReligousGroups { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
        {
            var connString = Configuration.GetConnectionString("ReligionConnection");

            optionsBuilder.UseSqlServer(connString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Belief>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.BeliefStatement).HasColumnName("Belief_Statement");
            entity.Property(e => e.DateCreated).HasColumnType("datetime");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ReligiousGroupId).HasColumnName("Religious_Group_ID");
        });

        modelBuilder.Entity<HolyText>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__HolyText__3214EC2721B41556");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DateCreated).HasColumnType("datetime");
            entity.Property(e => e.KeyVerses).HasColumnName("Key_Verses");
            entity.Property(e => e.Language).HasMaxLength(1000);
            entity.Property(e => e.TextTitle)
                .HasMaxLength(2000)
                .HasColumnName("Text_Title");
        });

        modelBuilder.Entity<Leader>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Leaders__3214EC2789092AE4");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DateCreated).HasColumnType("datetime");
            entity.Property(e => e.Location).HasMaxLength(2000);
            entity.Property(e => e.PlacesOfWorship).HasColumnName("Places_of_Worship");
        });

        modelBuilder.Entity<Practice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Practice__3214EC2779DFC96A");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DateCreated).HasColumnType("datetime");
            entity.Property(e => e.PracticeName)
                .HasMaxLength(2000)
                .HasColumnName("Practice_Name");
        });

        modelBuilder.Entity<ReligousGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Religous__3214EC271FE7D401");

            entity.ToTable("ReligousGroup");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DateCreated).HasColumnType("datetime");
            entity.Property(e => e.FounderId).HasColumnName("FounderID");
            entity.Property(e => e.Name).HasMaxLength(2000);
            entity.Property(e => e.Origin).HasMaxLength(2000);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
