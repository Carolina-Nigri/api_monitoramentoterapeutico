using AutoMapper;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application
{
    public class CategoriaAppService(
        ICategoriaService categoriaService,
        IMapper mapper) : ICategoriaAppService
    {
        private readonly ICategoriaService _categoriaService = categoriaService;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> CriarCategoriaAsync(CategoriaDto categoriaDto)
        {
            var categoria = _mapper.Map<Categoria>(categoriaDto);
            categoria.Id = Guid.NewGuid().ToString();
            categoria.DataCriacao = DateTime.UtcNow;
            return await _categoriaService.CriarCategoriaAsync(categoria);
        }

        public async Task<bool> AtualizarCategoriaAsync(CategoriaDto categoriaDto)
        {
            var categoria = _mapper.Map<Categoria>(categoriaDto);
            return await _categoriaService.AtualizarCategoriaAsync(categoria);
        }

        public async Task<bool> DeletarCategoriaAsync(string id)
        {
            return await _categoriaService.DeletarCategoriaAsync(id);
        }

        public async Task<CategoriaDto> ObterCategoriaPorIdAsync(string id)
        {
            var categoria = await _categoriaService.ObterCategoriaPorIdAsync(id);
            return _mapper.Map<CategoriaDto>(categoria);
        }

        public async Task<List<CategoriaDto>> ListarCategoriasAsync()
        {
            var categorias = await _categoriaService.ListarCategoriasAsync();
            return _mapper.Map<List<CategoriaDto>>(categorias);
        }

        public async Task<List<CategoriaDto>> ListarCategoriasPorProtocoloAsync(string protocoloId)
        {
            var categorias = await _categoriaService.ListarCategoriasPorProtocoloAsync(protocoloId);
            return _mapper.Map<List<CategoriaDto>>(categorias);
        }

        public async Task<bool> VerificarNomeJaExisteNoProtocoloAsync(string nome, string protocoloId, string categoriaIdAIgnorar = null)
        {
            var categorias = await _categoriaService.ListarCategoriasPorProtocoloAsync(protocoloId);
            return categorias.Any(c =>
                c.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase) &&
                c.Id != categoriaIdAIgnorar);
        }
    }
}
