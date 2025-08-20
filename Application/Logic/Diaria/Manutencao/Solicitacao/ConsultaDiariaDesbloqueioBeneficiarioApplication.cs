namespace Application.Logic.Diaria.Manutencao.Solicitacao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.Solicitacao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using ViewModel.Diaria.BloqueioBeneficiario;
    using static System.DateTime;

    public class ConsultaDiariaDesbloqueioBeneficiarioApplication : BasePaginacaoPredicadoApplication<ConsultaDiariaBloqueioBeneficiarioViewModel, DiariaSolicitacao>, IConsultaDiariaDesbloqueioBeneficiarioApplication
    {
        private readonly IDiariaSolicitacaoRepository _repository;

        public ConsultaDiariaDesbloqueioBeneficiarioApplication(IDiariaSolicitacaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDiariaBloqueioBeneficiarioViewModel ConsultarPaginacao(ConsultaDiariaBloqueioBeneficiarioViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Solicitacoes = Mapper.Map<List<ResultadoConsultaDiariaBloqueioBeneficiarioViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, s => s.DevolucaoValorValida.DataCadastro, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDiariaBloqueioBeneficiarioViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => x.Bloqueios.Any(b => b.SituacaoValorID == ESituacaoDiariaSolicitacaoBloqueio.ATIVO && b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores));

            if (viewModel == null) return;

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
                Predicado = Predicado.And(ds => ds.Protocolo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo));

            viewModel.CPFBeneficiario = viewModel.CPFBeneficiario.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CPFBeneficiario))
                Predicado = Predicado.And(ds => ds.PessoaFisica.CpfCnpj.Equals(viewModel.CPFBeneficiario));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeBeneficiario))
                Predicado = Predicado.And(ds => ds.PessoaFisica.Nome.Contains(viewModel.NomeBeneficiario) || ds.Nome.Contains(viewModel.NomeBeneficiario));

            if (viewModel.TipoBeneficiarioValorID.HasValue)
                Predicado = Predicado.And(ds => ds.TipoBeneficiarioValorID == viewModel.TipoBeneficiarioValorID);

            if (viewModel.TipoParticipacaoValorID.HasValue)
                Predicado = Predicado.And(ds => ds.TipoParticipacaoValorID == viewModel.TipoParticipacaoValorID);

            if (viewModel.PrazoTranscorridoDevolucaoValor.HasValue)
                Predicado = Predicado.And(ds => DbFunctions.DiffDays(ds.DevolucaoValorValida.DataCadastro, Now) == viewModel.PrazoTranscorridoDevolucaoValor);

            //if (viewModel.PrazoTranscorridoPrestacao.HasValue)
            //    Predicado = Predicado.And(ds => DbFunctions.DiffDays(ds.PrestacaoContaValida.DataCadastro, Now) == viewModel.PrazoTranscorridoPrestacao);
        }
    }
}