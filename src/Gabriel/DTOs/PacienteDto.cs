using System;

namespace Gabriel.DTOs
{
    public record PacienteDto(string Nome, string Cpf, string Telefone, DateTime DataNascimento);
}
