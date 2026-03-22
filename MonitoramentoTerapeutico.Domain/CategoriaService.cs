using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class CategoriaService(ICategoriaRepository categoriaRepository) : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository = categoriaRepository;

        public async Task<bool> CriarCategoriaAsync(Categoria categoria)
        {
            if (!await ValidarCategoriaAsync(categoria))
                return false;

            return await _categoriaRepository.CriarCategoriaAsync(categoria);
        }

        public async Task<bool> AtualizarCategoriaAsync(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Id))
                return false;

            if (!await ValidarCategoriaAsync(categoria))
                return false;

            var categoriaExistente = await _categoriaRepository.ObterCategoriaPorIdAsync(categoria.Id);
            if (categoriaExistente == null)
                return false;

            return await _categoriaRepository.AtualizarCategoriaAsync(categoria);
        }

        public async Task<bool> DeletarCategoriaAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return false;

            var categoriaExistente = await _categoriaRepository.ObterCategoriaPorIdAsync(id);
            if (categoriaExistente == null)
                return false;

            return await _categoriaRepository.DeletarCategoriaAsync(id);
        }

        public async Task<Categoria> ObterCategoriaPorIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

            return await _categoriaRepository.ObterCategoriaPorIdAsync(id);
        }

        public async Task<List<Categoria>> ListarCategoriasAsync()
        {
            return await _categoriaRepository.ListarCategoriasAsync();
        }

        public async Task<List<Categoria>> ListarCategoriasPorProtocoloAsync(string protocoloId)
        {
            if (string.IsNullOrWhiteSpace(protocoloId))
                return new List<Categoria>();

            return await _categoriaRepository.ListarCategoriasPorProtocoloAsync(protocoloId);
        }

        public async Task<bool> ValidarCategoriaAsync(Categoria categoria)
        {
            if (categoria == null)
                return false;

            if (string.IsNullOrWhiteSpace(categoria.Nome))
                return false;

            if (string.IsNullOrWhiteSpace(categoria.ProtocoloId))
                return false;

            var categoriasExistentes = await _categoriaRepository.ListarCategoriasPorProtocoloAsync(categoria.ProtocoloId);
            if (categoriasExistentes != null && categoriasExistentes.Count > 0)
            {
                var nomeJaExiste = categoriasExistentes.Any(c => 
                    c.Nome.Equals(categoria.Nome, System.StringComparison.OrdinalIgnoreCase) &&
                    c.Id != categoria.Id);
                
                if (nomeJaExiste)
                    return false;
            }

            return await Task.FromResult(true);
        }
    }
}
