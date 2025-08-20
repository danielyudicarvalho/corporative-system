namespace Application.Logic.Diaria.Manutencao.Cotacao
{
    using Application.ViewModel.Diaria.Solicitacao.Autorizacao;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.Cotacao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Diaria.Manutencao.Cotacao.AguardandoAutorizacao;

    public class ConsultaCotacaoAguardandoAutorizacaoApplication : BasePaginacaoPredicadoApplication<ConsultaCotacaoAguardandoAutorizacaoViewModel, DiariaSolicitacao>, IConsultaCotacaoAguardandoAutorizacaoApplication
    {
        private readonly IDiariaSolicitacaoRepository _repository;
        private readonly IDiariaAutorizadorRepository _autorizadorRepository;

        public ConsultaCotacaoAguardandoAutorizacaoApplication(IDiariaSolicitacaoRepository repository, IDiariaAutorizadorRepository autorizadorRepository)
        {
            _repository = repository;
            _autorizadorRepository = autorizadorRepository;
        }

        public new ConsultaCotacaoAguardandoAutorizacaoViewModel ConsultarPaginacao(ConsultaCotacaoAguardandoAutorizacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Solicitacoes = Mapper.Map<List<ResultadoConsultaAutorizacaoDiariaSolicitacaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, s => s.DiariaCotacaoValida.DataCadastro, viewModel.InicioPesquisa, viewModel.QtdItens));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaCotacaoAguardandoAutorizacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var autorizador = _autorizadorRepository.ObterUltimoAtivo();
            if (autorizador == null || usuarioLogado.PessoaAreas.All(pa => pa.CargoID != autorizador.CargoID)) return;

            Predicado = c => true;
            Predicado = Predicado.And(x => x.DiariaCotacaoValida.SituacaoValorID == ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO);

            if (viewModel == null) return;

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
                Predicado = Predicado.And(ds => ds.Protocolo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo));

            viewModel.CPFBeneficiario = viewModel.CPFBeneficiario.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CPFBeneficiario))
                Predicado = Predicado.And(ds => ds.PessoaFisica.CpfCnpj.Equals(viewModel.CPFBeneficiario));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeBeneficiario))
                Predicado = Predicado.And(ds => ds.PessoaFisica.Nome.Contains(viewModel.NomeBeneficiario) || ds.Nome.Contains(viewModel.NomeBeneficiario));
        }
    }
}