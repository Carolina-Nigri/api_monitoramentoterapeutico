using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class ProtocoloIntervencaoService(IProtocoloIntervencaoRepository protocoloRepository) : IProtocoloIntervencaoService
    {
        private readonly IProtocoloIntervencaoRepository _protocoloRepository = protocoloRepository;

        public async Task<bool> CriarProtocoloAsync(ProtocoloIntervencao protocolo)
        {
            if (!await ValidarProtocoloAsync(protocolo))
                return false;

            return await _protocoloRepository.CriarProtocoloAsync(protocolo);
        }

        public async Task<bool> AtualizarProtocoloAsync(ProtocoloIntervencao protocolo)
        {
            if (string.IsNullOrWhiteSpace(protocolo.Id))
                return false;

            if (!await ValidarProtocoloAsync(protocolo))
                return false;

            var protocoloExistente = await _protocoloRepository.ObterProtocoloPorIdAsync(protocolo.Id);
            if (protocoloExistente == null)
                return false;

            return await _protocoloRepository.AtualizarProtocoloAsync(protocolo);
        }

        public async Task<bool> DeletarProtocoloAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return false;

            var protocoloExistente = await _protocoloRepository.ObterProtocoloPorIdAsync(id);
            if (protocoloExistente == null)
                return false;

            return await _protocoloRepository.DeletarProtocoloAsync(id);
        }

        public async Task<ProtocoloIntervencao> ObterProtocoloPorIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

            return await _protocoloRepository.ObterProtocoloPorIdAsync(id);
        }

        public async Task<List<ProtocoloIntervencao>> ListarProtocolosAsync()
        {
            return await _protocoloRepository.ListarProtocolosAsync();
        }

        public async Task<bool> ValidarProtocoloAsync(ProtocoloIntervencao protocolo)
        {
            if (protocolo == null)
                return false;

            if (string.IsNullOrWhiteSpace(protocolo.Nome))
                return false;

            var protocolosExistentes = await _protocoloRepository.ListarProtocolosAsync();
            if (protocolosExistentes != null && protocolosExistentes.Count > 0)
            {
                var nomeJaExiste = protocolosExistentes.Any(p => 
                    p.Nome.Equals(protocolo.Nome, System.StringComparison.OrdinalIgnoreCase) &&
                    p.Id != protocolo.Id);
                
                if (nomeJaExiste)
                    return false;
            }

            return await Task.FromResult(true);
        }
    }
}
