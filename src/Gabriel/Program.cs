using Microsoft.EntityFrameworkCore;
using Gabriel.Models;
using Gabriel.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=Enzo_Gabriel.db"));

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    ctx.Database.Migrate();
    // optional seed
    if (!ctx.Medicos.Any() && !ctx.Pacientes.Any())
    {
        var m1 = new Medico { Nome = "Dra. Carla", Crm = "CRM12345", Especialidade = "Psicologia" };
        var m2 = new Medico { Nome = "Dr. Rafael", Crm = "CRM67890", Especialidade = "Clinico Geral" };
        ctx.Medicos.AddRange(m1, m2);
        var p1 = new Paciente { Nome = "João", Cpf = "11122233344", Telefone = "11999990000", DataNascimento = DateTime.Parse("1990-01-01") };
        ctx.Pacientes.Add(p1);
        ctx.SaveChanges();
    }
}

// Pacientes
app.MapPost("/api/paciente/cadastrar", async (PacienteDto dto, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(dto.Nome) || string.IsNullOrWhiteSpace(dto.Cpf)) return Results.BadRequest(new { message = "Nome e CPF são obrigatórios." });
    var exists = await db.Pacientes.AnyAsync(p => p.Cpf == dto.Cpf);
    if (exists) return Results.Conflict(new { message = "Paciente com esse CPF já existe." });
    var paciente = new Paciente { Nome = dto.Nome.Trim(), Cpf = dto.Cpf.Trim(), Telefone = dto.Telefone.Trim(), DataNascimento = dto.DataNascimento };
    db.Pacientes.Add(paciente);
    await db.SaveChangesAsync();
    return Results.Created($"/api/paciente/{paciente.Id}", paciente);
});

app.MapGet("/api/paciente/listar", async (AppDbContext db) => await db.Pacientes.ToListAsync());

// Medicos
app.MapPost("/api/medico/cadastrar", async (MedicoDto dto, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(dto.Nome) || string.IsNullOrWhiteSpace(dto.Crm)) return Results.BadRequest(new { message = "Nome e CRM são obrigatórios." });
    var exists = await db.Medicos.AnyAsync(m => m.Crm == dto.Crm);
    if (exists) return Results.Conflict(new { message = "Médico com esse CRM já existe." });
    var medico = new Medico { Nome = dto.Nome.Trim(), Crm = dto.Crm.Trim(), Especialidade = dto.Especialidade.Trim() };
    db.Medicos.Add(medico);
    await db.SaveChangesAsync();
    return Results.Created($"/api/medico/{medico.Id}", medico);
});

app.MapGet("/api/medico/listar", async (AppDbContext db) => await db.Medicos.ToListAsync());

// Consultas
app.MapPost("/api/consulta/cadastrar", async (ConsultaDto dto, AppDbContext db) =>
{
    // find paciente by cpf and medico by crm
    var paciente = await db.Pacientes.FirstOrDefaultAsync(p => p.Cpf == dto.CpfPaciente);
    if (paciente is null) return Results.NotFound(new { message = "Paciente não encontrado." });
    var medico = await db.Medicos.FirstOrDefaultAsync(m => m.Crm == dto.CrmMedico);
    if (medico is null) return Results.NotFound(new { message = "Médico não encontrado." });

    var consulta = new Consulta { PacienteId = paciente.Id, MedicoId = medico.Id, Data = dto.Data, Valor = dto.Valor, Pago = false };
    db.Consultas.Add(consulta);
    await db.SaveChangesAsync();
    return Results.Created($"/api/consulta/{consulta.Id}", consulta);
});

app.MapGet("/api/consulta/listar", async (AppDbContext db) => await db.Consultas.Include(c => c.Paciente).Include(c => c.Medico).ToListAsync());

app.MapGet("/api/consulta/buscar/{cpf}", async (string cpf, AppDbContext db) =>
{
    var paciente = await db.Pacientes.FirstOrDefaultAsync(p => p.Cpf == cpf);
    if (paciente is null) return Results.NotFound(new { message = "Paciente não encontrado." });
    var consultas = await db.Consultas.Where(c => c.PacienteId == paciente.Id).Include(c => c.Medico).ToListAsync();
    return Results.Ok(consultas);
});

app.MapPut("/api/consulta/pagar/{id:int}", async (int id, AppDbContext db) =>
{
    var consulta = await db.Consultas.FindAsync(id);
    if (consulta is null) return Results.NotFound();
    if (consulta.Pago) return Results.BadRequest(new { message = "Consulta já está paga." });
    consulta.Pago = true;
    await db.SaveChangesAsync();
    return Results.Ok(consulta);
});

app.MapGet("/health", () => Results.Ok(new { status = "ok", ts = DateTime.UtcNow }));

app.Run();
