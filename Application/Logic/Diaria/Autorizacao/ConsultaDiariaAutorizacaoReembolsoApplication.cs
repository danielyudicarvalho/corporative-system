namespace Application.Logic.Diaria.Autorizacao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Reembolso;
    using global::AutoMapper;
    using global::Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using Interfaces.Modules.Diaria.Autorizacao;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Diaria.Solicitacao.Autorizacao;

    public class ConsultaDiariaAutorizacaoReembolsoApplication : BasePaginacaoPredicadoApplication<AutorizacaoDiariaSolicitacaoViewModel, DiariaReembolso>, IConsultaDiariaAutorizacaoReembolsoApplication
    {
        private readonly IDiariaReembolsoRepository _repository;

        public ConsultaDiariaAutorizacaoReembolsoApplication(IDiariaReembolsoRepository repository)
        {
            _repository = repository;
        }

        public new AutorizacaoDiariaSolicitacaoViewModel ConsultarPaginacao(AutorizacaoDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);
            QuantidadePorPagina = 50;

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Reembolsos = Mapper.Map<List<ResultadoConsultaAutorizacaoDiariaReembolsoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.DataAnalise.Value, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(AutorizacaoDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => x.SituacaoValorID == ESituacaoDiariaReembolso.AGUARDANDO_AUTORIZAÇÃO);

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
                Predicado = Predicado.And(x => x.Protocolo.NumeroProtocolo == viewModel.NumeroProtocolo);

            viewModel.CPFBeneficiario = viewModel.CPFBeneficiario.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CPFBeneficiario))
                Predicado = Predicado.And(x => x.Solicitacao.PessoaFisica.CpfCnpj == viewModel.CPFBeneficiario);

            if (!string.IsNullOrWhiteSpace(viewModel.NomeBeneficiario))
                Predicado = Predicado.And(x => x.Solicitacao.PessoaFisica.Nome.Contains(viewModel.NomeBeneficiario) || x.Solicitacao.Nome.Contains(viewModel.NomeBeneficiario));

            if (viewModel.TipoBeneficiarioValorID.HasValue)
                Predicado = Predicado.And(x => x.Solicitacao.TipoBeneficiarioValorID == viewModel.TipoBeneficiarioValorID);

            if (viewModel.TipoParticipacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.Solicitacao.TipoParticipacaoValorID == viewModel.TipoParticipacaoValorID);
        }
    }
}