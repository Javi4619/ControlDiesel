using System;
using System.Collections.Generic;
using ControlDiesel.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ControlDiesel.API.Data;

public partial class ControlDieselContext : DbContext
{
    public ControlDieselContext()
    {
    }

    public ControlDieselContext(DbContextOptions<ControlDieselContext> options)
        : base(options)
    {
    }

    public virtual DbSet<MdMachine> MdMachines { get; set; }

    public virtual DbSet<MdMachineControlType> MdMachineControlTypes { get; set; }

    public virtual DbSet<MdMachineType> MdMachineTypes { get; set; }

    public virtual DbSet<MdOperator> MdOperators { get; set; }

    public virtual DbSet<OpRecordsOfLoad> OpRecordsOfLoads { get; set; }

    public virtual DbSet<OpTankInformation> OpTankInformations { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MdMachine>(entity =>
        {
            entity.Property(e => e.Machid)
                .ValueGeneratedNever()
                .HasComment("Machine ID");
            entity.Property(e => e.Contid).HasComment("Control type ID");
            entity.Property(e => e.Counter).HasComment("Counter value");
            entity.Property(e => e.Counterx).IsFixedLength();
            entity.Property(e => e.Lastoper).HasComment("Las operator to use the machine");
            entity.Property(e => e.Machname)
                .IsFixedLength()
                .HasComment("Machine name");
            entity.Property(e => e.Typeid).HasComment("Machine type ID");
        });

        modelBuilder.Entity<MdMachineControlType>(entity =>
        {
            entity.Property(e => e.Contid)
                .ValueGeneratedNever()
                .HasComment("Machine Control ID");
            entity.Property(e => e.Conname)
                .IsFixedLength()
                .HasComment("Machine Control Name");
        });

        modelBuilder.Entity<MdMachineType>(entity =>
        {
            entity.Property(e => e.Typeid)
                .ValueGeneratedNever()
                .HasComment("Machine Type ID");
            entity.Property(e => e.Typename)
                .IsFixedLength()
                .HasComment("Machine Type Name");
        });

        modelBuilder.Entity<MdOperator>(entity =>
        {
            entity.Property(e => e.Operid)
                .ValueGeneratedNever()
                .HasComment("Operator ID");
            entity.Property(e => e.Opername)
                .IsFixedLength()
                .HasComment("Operator Name");
            entity.Property(e => e.Oplastna)
                .IsFixedLength()
                .HasComment("Operator Last Name");
            entity.Property(e => e.Opselast)
                .IsFixedLength()
                .HasComment("Operator Second Last Name");
        });

        modelBuilder.Entity<OpRecordsOfLoad>(entity =>
        {
           
            entity.HasKey(e => e.Recid);
            entity.Property(e => e.Recid)
                .UseIdentityColumn()
                .ValueGeneratedOnAdd()
                .HasComment("Record ID");

            entity.Property(e => e.IsMainTank)
                .HasColumnName("ISMAINTANK")
                .HasColumnType("bit")
                .HasDefaultValueSql("((1))")
                .ValueGeneratedOnAdd();

        
            entity.Property(e => e.Machid).HasComment("Machine ID");
            entity.Property(e => e.Machname).IsFixedLength().HasComment("Machine Name");
            entity.Property(e => e.Operid).HasComment("Operator ID");
            entity.Property(e => e.Opername).IsFixedLength().HasComment("Operator Name");
            entity.Property(e => e.Reccheck).HasComment("Record check or validation");
            entity.Property(e => e.Reccolit).HasComment("Record counter of liters");
            entity.Property(e => e.Reccolol).HasComment("Record old counter of liters");
            entity.Property(e => e.Reccoold).HasComment("Record old counter");
            entity.Property(e => e.Reccount).HasComment("Record counter");
            entity.Property(e => e.Recdate).HasComment("Record date time");
            entity.Property(e => e.Recdiffe).HasComment("Record difference");
            entity.Property(e => e.Recload).HasComment("Record Load Quantity");
            entity.Property(e => e.Recperf).HasComment("Record performance");
            entity.Property(e => e.Recuom).IsFixedLength().HasComment("Record unit of measure");
            entity.Property(e => e.Tankstat).HasComment("Tank status");
            entity.Property(e => e.Tankstol).HasComment("Tank status");
            entity.Property(e => e.Typeid).HasComment("Machine Type ID");
            entity.Property(e => e.Typename).IsFixedLength().HasComment("Machine Type Name");
        });

        modelBuilder.Entity<OpTankInformation>(entity =>
        {
            entity.Property(e => e.Tankid)
                .ValueGeneratedNever()
                .HasComment("Tank record ID");
            entity.Property(e => e.Tankcomm).HasComment("Tank load comment");
            entity.Property(e => e.Tankcoun).HasComment("Tank counter");
            entity.Property(e => e.Tankdate).HasComment("Tank load date");
            entity.Property(e => e.Tankload).HasComment("Tank loaded quantity");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
