namespace Application.Logic.Diaria.Autorizacao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using global::AutoMapper;
    using global::Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using Interfaces.Modules.Diaria.Autorizacao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Diaria.Solicitacao.Autorizacao;

    public class ConsultaDiariaAutorizacaoApplication : BasePaginacaoPredicadoApplication<AutorizacaoDiariaSolicitacaoViewModel, DiariaSolicitacao>, IConsultaDiariaAutorizacaoApplication
    {
        private readonly IDiariaSolicitacaoRepository _repository;

        public ConsultaDiariaAutorizacaoApplication(IDiariaSolicitacaoRepository repository)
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

            viewModel.Solicitacoes = Mapper.Map<List<ResultadoConsultaAutorizacaoDiariaSolicitacaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.DataConclusao.Value, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(AutorizacaoDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => new[] { ESituacaoDiariaSolicitacao.BLOQUEADA, ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO }.Contains(x.SituacaoValorID));

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
                Predicado = Predicado.And(x => x.Protocolo.NumeroProtocolo == viewModel.NumeroProtocolo);

            viewModel.CPFBeneficiario = viewModel.CPFBeneficiario.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CPFBeneficiario))
                Predicado = Predicado.And(x => x.PessoaFisica.CpfCnpj == viewModel.CPFBeneficiario);

            if (!string.IsNullOrWhiteSpace(viewModel.NomeBeneficiario))
                Predicado = Predicado.And(x => x.PessoaFisica.Nome.Contains(viewModel.NomeBeneficiario) || x.Nome.Contains(viewModel.NomeBeneficiario));

            if (viewModel.TipoBeneficiarioValorID.HasValue)
                Predicado = Predicado.And(x => x.TipoBeneficiarioValorID == viewModel.TipoBeneficiarioValorID);

            if (viewModel.TipoParticipacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.TipoParticipacaoValorID == viewModel.TipoParticipacaoValorID);
        }
    }
}