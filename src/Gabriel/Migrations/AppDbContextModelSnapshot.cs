using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Gabriel.Models;

#nullable disable

namespace Gabriel.Migrations
{
    [DbContext(typeof(AppDbContext))]
    partial class AppDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.0");

            modelBuilder.Entity("Gabriel.Models.Medico", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<string>("Crm")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("Especialidade")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("Nome")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.HasKey("Id");

                b.HasIndex("Crm")
                    .IsUnique();

                b.ToTable("Medicos");
            });

            modelBuilder.Entity("Gabriel.Models.Paciente", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<string>("Cpf")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("Nome")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("Telefone")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<DateTime>("DataNascimento")
                    .HasColumnType("TEXT");

                b.HasKey("Id");

                b.HasIndex("Cpf")
                    .IsUnique();

                b.ToTable("Pacientes");
            });

            modelBuilder.Entity("Gabriel.Models.Consulta", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<int>("MedicoId")
                    .HasColumnType("INTEGER");

                b.Property<int>("PacienteId")
                    .HasColumnType("INTEGER");

                b.Property<DateTime>("Data")
                    .HasColumnType("TEXT");

                b.Property<decimal>("Valor")
                    .HasColumnType("TEXT");

                b.Property<bool>("Pago")
                    .HasColumnType("INTEGER");

                b.HasKey("Id");

                b.HasIndex("MedicoId");

                b.HasIndex("PacienteId");

                b.ToTable("Consultas");
            });

            modelBuilder.Entity("Gabriel.Models.Consulta", b =>
            {
                b.HasOne("Gabriel.Models.Medico")
                    .WithMany()
                    .HasForeignKey("MedicoId")
                    .OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity("Gabriel.Models.Consulta", b =>
                {
                    b.HasOne("Gabriel.Models.Paciente")
                        .WithMany()
                        .HasForeignKey("PacienteId")
                        .OnDelete(DeleteBehavior.Cascade);
                });
            });
        }
    }
}
