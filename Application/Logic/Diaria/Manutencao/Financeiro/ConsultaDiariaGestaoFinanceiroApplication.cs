namespace Application.Logic.Diaria.Manutencao.Financeiro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.Manutencao.Financeiro;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Diaria.Manutencao;
    using ViewModel.Diaria.Manutencao.Financeiro;
    public class ConsultaDiariaGestaoFinanceiroApplication : BasePaginacaoPredicadoApplication<ConsultaDiariaGestaoFinanceiroViewModel, DiariaSolicitacao>, IConsultaDiariaGestaoFinanceiroApplication
    {
        private readonly IDiariaSolicitacaoRepository _repository;

        public ConsultaDiariaGestaoFinanceiroApplication(IDiariaSolicitacaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDiariaGestaoFinanceiroViewModel ConsultarPaginacao(ConsultaDiariaGestaoFinanceiroViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Solicitacoes = Mapper.Map<List<ResultadoConsultaDiariaSolicitacaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DiariaSolicitacaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDiariaGestaoFinanceiroViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(d => d.SituacaoValorID == (ESituacaoDiariaSolicitacao)viewModel.SituacaoValorID);
            else
                Predicado = Predicado.And(d => new[]
                {
                    ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO,
                    ESituacaoDiariaSolicitacao.AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA,
                    ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO,
                    ESituacaoDiariaSolicitacao.AUTORIZADA,
                    ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO,
                    ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA,
                    ESituacaoDiariaSolicitacao.AGUARDANDO_ASSINATURA,
                    ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS,
                    ESituacaoDiariaSolicitacao.AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS,
                    ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES,
                    ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA,
                    ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES
                }.Contains(d.SituacaoValorID));

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
                Predicado = Predicado.And(ds => ds.Protocolo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo));

            viewModel.CPFBeneficiario = viewModel.CPFBeneficiario.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CPFBeneficiario))
                Predicado = Predicado.And(ds => ds.PessoaFisica.CpfCnpj.Equals(viewModel.CPFBeneficiario));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeBeneficiario))
                Predicado = Predicado.And(ds => ds.PessoaFisica.Nome.Contains(viewModel.NomeBeneficiario) || ds.Nome.Contains(viewModel.NomeBeneficiario));

            if (viewModel.TipoParticipacaoValorID.HasValue)
                Predicado = Predicado.And(ds => ds.TipoParticipacaoValorID == viewModel.TipoParticipacaoValorID);

            if (viewModel.MotivoBloqueioValorID.HasValue)
                Predicado = Predicado.And(x => x.Bloqueios.Any(b => b.MotivoBloqueioValorID == viewModel.MotivoBloqueioValorID));


            switch (viewModel.SituacaoDevolucaoValorDocumentoDiariaValorID)
            {
                case ESituacaoDevolucaoValorAssinaturaDocDiaria.Aguardando_análise_de_devolução_de_valores:
                    Predicado = Predicado.And(d => d.DevolucaoValorValida.SituacaoValorID == ESituacaoDiariaDevolucaoValor.AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES);
                    break;
                case ESituacaoDevolucaoValorAssinaturaDocDiaria.Existem_documentos_ainda_não_assinados:
                    Predicado = Predicado.And(x => x.ProcessoAdministrativo.Documentos.Where(d => d.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO).Any(c => c.Assinaturas.Any(a => a.SituacaoValorID == ESituacao.ATIVO && !a.DataAssinatura.HasValue)));
                    break;
                case ESituacaoDevolucaoValorAssinaturaDocDiaria.Todos_os_documentos_já_foram_assinados:
                    Predicado = Predicado.And(x => x.ProcessoAdministrativo.Documentos.Any(d => d.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO && d.Assinaturas.Any(a => a.SituacaoValorID == ESituacao.ATIVO))
                        && x.ProcessoAdministrativo.Documentos.Where(d => d.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO).All(c => c.Assinaturas.Where(a => a.SituacaoValorID == ESituacao.ATIVO).All(ass => ass.DataAssinatura.HasValue)));
                    break;
            }
        }
    }
}