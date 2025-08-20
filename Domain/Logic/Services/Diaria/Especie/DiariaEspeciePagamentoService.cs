namespace Domain.Logic.Services.Diaria.Especie
{
    using Architecture;
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Diaria.EspeciePagamento;
    using Interfaces.Repository.Modules.Cadastro.Municipio;
    using Interfaces.Repository.Modules.Diaria;
    using Interfaces.Service.Modules.Diaria;
    using System.Collections.Generic;
    using System.Linq;

    public partial class DiariaEspeciePagamentoService : BaseService<DiariaEspeciePagamento>, IDiariaEspeciePagamentoService
    {
        private new readonly IDiariaEspeciePagamentoRepository _repository;
        private readonly IUnidadeFederativaRepository _ufRepository;

        public DiariaEspeciePagamentoService(IDiariaEspeciePagamentoRepository repository, IUnidadeFederativaRepository ufRepository) : base(repository)
        {
            _repository = repository;
            _ufRepository = ufRepository;
        }

        public DiariaEspeciePagamento Inserir(DiariaEspeciePagamento especiePagamento, List<int> ufs, UsuarioLogado usuarioLogado)
        {
            especiePagamento.InformarSituacaoUsuarioDataCadastro(usuarioLogado.UsuarioID);
            ConfiguraEValidarUnidadesFederativas(especiePagamento,ufs);

            if (!especiePagamento.EstadoValido()) return especiePagamento;

            if (!especiePagamento.EhValido) return especiePagamento;

            if (_repository.Inserir(especiePagamento))
                especiePagamento.AdicionarMensagemDeSucesso($"Espécie {especiePagamento.EspecieValorID.Descricao()} cadastrada com sucesso!");
            else
                especiePagamento.AdicionarQuebraDeRegra($"Não foi possível cadastrar a espécie {especiePagamento.EspecieValorID.Descricao()}!");

            return especiePagamento;
        }

        private void ConfiguraEValidarUnidadesFederativas(DiariaEspeciePagamento especiePagamento, List<int> ufs)
        {
            if (ufs == null || !ufs.Any()) return;

            especiePagamento.UFs = _ufRepository.ObterPorIDs(ufs).ToList();
            if (especiePagamento.UFs.Any()) return;

            especiePagamento.AdicionarQuebraDeRegra("Não foi possível obter a(s) Unidade(s) Federativa(s)!");
        }
    }
}