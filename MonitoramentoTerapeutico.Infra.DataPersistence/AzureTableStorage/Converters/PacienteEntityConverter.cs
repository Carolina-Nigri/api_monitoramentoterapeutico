using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters
{
    public class PacienteEntityConverter : ITwoWayConverter<PacienteEntity, Paciente>
    {
        public Paciente Convert(PacienteEntity source)
        {
            return new Paciente
            {
                Id = source.PartitionKey,
                TerapeutaId = source.RowKey,
                Nome = source.Nome,
                DataNascimento = source.DataNascimento,
                Diagnostico = source.Diagnostico,
                Observacoes = source.Observacoes,
                NomeUsuario = source.NomeUsuario,
                SenhaJogo = source.SenhaJogo,
                DataCadastro = source.DataCadastro,
                Ativo = source.Ativo,
                UsarJogosDigitais = source.UsarJogosDigitais
            };
        }

        public PacienteEntity Convert(Paciente source)
        {
            return new PacienteEntity
            {
                PartitionKey = source.Id,
                RowKey = source.TerapeutaId,
                Nome = source.Nome,
                DataNascimento = source.DataNascimento,
                Diagnostico = source.Diagnostico,
                Observacoes = source.Observacoes,
                NomeUsuario = source.NomeUsuario,
                SenhaJogo = source.SenhaJogo,
                DataCadastro = source.DataCadastro,
                Ativo = source.Ativo,
                UsarJogosDigitais = source.UsarJogosDigitais
            };
        }
    }
}
