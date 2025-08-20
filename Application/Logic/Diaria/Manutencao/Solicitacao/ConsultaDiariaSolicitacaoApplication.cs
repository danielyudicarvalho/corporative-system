namespace Application.Logic.Diaria.Manutencao.Solicitacao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.Manutencao.Solicitacao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using ViewModel.Diaria.Manutencao;
    using ViewModel.Diaria.Manutencao.Solicitacao;

    public class ConsultaDiariaSolicitacaoApplication : BasePaginacaoPredicadoApplication<ConsultaDiariaSolicitacaoViewModel, DiariaSolicitacao>, IConsultaDiariaSolicitacaoApplication
    {
        private readonly IDiariaSolicitacaoRepository _repository;

        public ConsultaDiariaSolicitacaoApplication(IDiariaSolicitacaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDiariaSolicitacaoViewModel ConsultarPaginacao(ConsultaDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);
            return ConsultarPaginacaoOuConsultarPaginacaoPorBeneficiario(viewModel);
        }

        public ConsultaDiariaSolicitacaoViewModel ConsultarPaginacaoPorBeneficiario(ConsultaDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsultaPorBeneficiario(viewModel, usuarioLogado);
            return ConsultarPaginacaoOuConsultarPaginacaoPorBeneficiario(viewModel);
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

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

            if (viewModel.AgendaReuniaoID.HasValue)
                Predicado = Predicado.And(ds => ds.AgendaReuniaoID == viewModel.AgendaReuniaoID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(ds => ds.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.DataConclusaoInicial.HasValue)
                Predicado = Predicado.And(ds => ds.DataConclusao.HasValue && DbFunctions.TruncateTime(ds.DataConclusao).Value >= viewModel.DataConclusaoInicial);

            if (viewModel.DataConclusaoFinal.HasValue)
                Predicado = Predicado.And(ds => ds.DataConclusao.HasValue && DbFunctions.TruncateTime(ds.DataConclusao).Value <= viewModel.DataConclusaoFinal);

            if (viewModel.TodosDocumentosForamAssinados && !viewModel.PossuiDocumentoPendenteDeAssinatura)
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.Documentos.Any(d => d.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO)
                    && x.ProcessoAdministrativo.Documentos.Where(d => d.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO).All(c => c.Assinaturas.Where(a => a.SituacaoValorID == ESituacao.ATIVO).All(ass => ass.DataAssinatura.HasValue)));

            if (viewModel.PossuiDocumentoPendenteDeAssinatura && !viewModel.TodosDocumentosForamAssinados)
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.Documentos.Any(d => d.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO)
                    && x.ProcessoAdministrativo.Documentos.Where(d => d.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO).Any(c => c.Assinaturas.Any(a => a.SituacaoValorID == ESituacao.ATIVO && !a.DataAssinatura.HasValue)));

            if (viewModel.PossuiBloqueioAtivo)
            {
                Predicado = Predicado.And(x => x.Bloqueios.Any(b => b.SituacaoValorID == ESituacaoDiariaSolicitacaoBloqueio.ATIVO));

                if(!viewModel.SituacaoValorID.HasValue)
                    Predicado = Predicado.And(ds => ds.SituacaoValorID != ESituacaoDiariaSolicitacao.CANCELADA);
            }

            if (viewModel.MotivoBloqueioValorID.HasValue)
                Predicado = Predicado.And(x => x.Bloqueios.Any(b => b.MotivoBloqueioValorID == viewModel.MotivoBloqueioValorID));
            
        }

        private ConsultaDiariaSolicitacaoViewModel ConsultarPaginacaoOuConsultarPaginacaoPorBeneficiario(ConsultaDiariaSolicitacaoViewModel viewModel)
        {
            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Solicitacoes = Mapper.Map<List<ResultadoConsultaDiariaSolicitacaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DiariaSolicitacaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }
        private void PrepararParametrosDaConsultaPorBeneficiario(ConsultaDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            PrepararParametrosDaConsulta(viewModel, usuarioLogado);
            Predicado = Predicado.And(ds => ds.PessoaFisicaID == usuarioLogado.PessoaID);
        }
    }
}