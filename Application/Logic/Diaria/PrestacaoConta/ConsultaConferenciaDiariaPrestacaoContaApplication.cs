namespace Application.Logic.Diaria.PrestacaoConta
{
    using System.Collections.Generic;
    using global::AutoMapper;
    using System.Linq;
    using Architecture;
    using Application.Interfaces.Modules.Diaria.PrestacaoConta;
    using Application.ViewModel.Diaria.PrestacaoConta.Conferencia;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using LinqKit;
    public class ConsultaConferenciaDiariaPrestacaoContaApplication : BasePaginacaoPredicadoApplication<ConferirPrestacaoContaDiariaViewModel,DiariaSolicitacao>, IConsultaConferenciaDiariaPrestacaoContaApplication
    {
        private readonly IDiariaSolicitacaoRepository repository;
        public ConsultaConferenciaDiariaPrestacaoContaApplication(IDiariaSolicitacaoRepository repository)
        {
            this.repository = repository;
        }
        public new ConferirPrestacaoContaDiariaViewModel ConsultarPaginacao(ConferirPrestacaoContaDiariaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);
            QuantidadePorPagina = 50;

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.DiariasPrestacoesConta = Mapper.Map<List<ResultadoConsultaConferirPrestacaoContaDiariaViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.DiariaSolicitacaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConferirPrestacaoContaDiariaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            Predicado = Predicado.And(x => x.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_CONFIRMAÇÃO &&

                                           x.Aprovacoes.Any(a=> a.Aprovador.Ordem == 1 
                                                                && a.Aprovador.Area.PessoasAreas.Any( pa=>pa.CargoID == a.Aprovador.CargoID 
                                                                                                          && pa.DataFinal == null && pa.PessoaID == usuarioLogado.PessoaID)));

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
