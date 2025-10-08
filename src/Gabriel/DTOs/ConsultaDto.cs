using System;

namespace Gabriel.DTOs
{
    public record ConsultaDto(string CpfPaciente, string CrmMedico, DateTime Data, decimal Valor);
}
