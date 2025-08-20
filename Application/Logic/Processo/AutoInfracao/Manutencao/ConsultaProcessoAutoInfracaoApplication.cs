namespace Application.Logic.Processo.AutoInfracao.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.AutoInfracao.Manutencao;
    using LinqKit;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.AutoInfracao.Manutencao;
    using static System.DateTime;

    public partial class ConsultaProcessoAutoInfracaoApplication : BasePaginacaoPredicadoApplication<ConsultaProcessoAutoInfracaoViewModel, ProcessoAutoInfracao>, IConsultaProcessoAutoInfracaoApplication
    {
        private readonly IProcessoAutoInfracaoRepository _repository;

        public ConsultaProcessoAutoInfracaoApplication(IProcessoAutoInfracaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaProcessoAutoInfracaoViewModel ConsultarPaginacao(ConsultaProcessoAutoInfracaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.ProcessosAutoInfracao = Mapper.Map<List<ResultadoConsultaProcessoAutoInfracaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DataAtualizacao ?? r.DataCadastro, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaProcessoAutoInfracaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            if (viewModel == null) return;

            if (viewModel.SituacaoProcesso.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoProcesso);

            if (viewModel.SituacaoProcessoAdm.HasValue)
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.SituacaoValorID == viewModel.SituacaoProcessoAdm);
            
            if(viewModel.ProcessoMotivoID.HasValue)
                Predicado = Predicado.And(x=>x.ProcessoAdministrativo.ProcessoMotivoID == viewModel.ProcessoMotivoID);

            if (viewModel.SituacaoPostagem.HasValue)
                Predicado = Predicado.And(x => x.ProcessoAIJulgamentoValido.Postagem.SituacaoPostagemValorID == viewModel.SituacaoPostagem);

            if (viewModel.RelatorPessoaID.HasValue)
                Predicado = Predicado.And(x => x.Julgamentos.Any(j => j.RelatorProcessoID == viewModel.RelatorPessoaID && j.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO));

            if (viewModel.DistribuidoParaPessoaID.HasValue)
            {
                Predicado = viewModel.SituacaoProcesso == ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO ?
                    Predicado.And(x => x.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.RelatorPessoaID == viewModel.DistribuidoParaPessoaID) :
                    Predicado.And(x => x.ProcessoAIJulgamentoValido.InstrucaoTecnica.AnalistaTecnicoPessoaID == viewModel.DistribuidoParaPessoaID);
            }

            if (viewModel.AnalistaRelatorDiligenciaImpedimentoPessoaID.HasValue)
                Predicado = Predicado.And(x => x.AnalistaRelatorDiligenciaImpedimentoPessoaID == viewModel.AnalistaRelatorDiligenciaImpedimentoPessoaID);

            if (viewModel.TipoDiligenciaImpedimentoValorID.HasValue)
                Predicado = Predicado.And(x => x.TipoDiligenciaImpedimentoValorID == viewModel.TipoDiligenciaImpedimentoValorID);

            if (viewModel.DataInicial.HasValue)
                Predicado = Predicado.And(x => x.DataRecebimentoProcesso >= viewModel.DataInicial);

            if (viewModel.DataFinal.HasValue)
            {
                var data = viewModel.DataFinal.Value.AddDays(1);
                Predicado = Predicado.And(x => x.DataRecebimentoProcesso < data);
            }

            if (viewModel.PossuiVinculoDePostagem.HasValue)
            {
                if (viewModel.PossuiVinculoDePostagem.Value == EBoleano.SIM)
                    Predicado = Predicado.And(x => x.ProcessoAIJulgamentoValido.ProcessoAdmPostagemID.HasValue);
                else
                    Predicado = Predicado.And(x => x.ProcessoAIJulgamentoValido.ProcessoAdmPostagemID == null);
            }

            switch (viewModel.AcaoValorID)
            {
                case EFiltroAcaoProcessoAutoInfracao.Tramitar_para_Dívida_Ativa:

                    Predicado = Predicado.And(p => p.ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                                                   && (p.SituacaoValorID == ESituacaoProcessoAutoInfracao.EM_PAGAMENTO
                                                       && p.ConfissoesDeDivida.Any(c => c.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO
                                                                                        && c.Parcelas.Any(par => par.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO && !par.DataPagamento.HasValue && par.DataVencimento < Today))
                                                       ||
                                                       new[] { ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO, ESituacaoProcessoAutoInfracao.JULGADO }.Contains(p.SituacaoValorID)
                                                       && p.ProcessoAIJulgamentoValido.DataPrevisaoTermoInicial <= Today
                                                   ));
                    break;
                case EFiltroAcaoProcessoAutoInfracao.Tramitar_para_próxima_instância:
                    Predicado = Predicado.And(x => x.SituacaoValorID == ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO);
                    break;
            }

            if (viewModel.UsuarioDeveAssinarID.HasValue)
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.Documentos.Any(d => d.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO && d.Assinaturas.Any(a => a.SituacaoValorID == ESituacao.ATIVO && a.DataAssinatura == null && a.UsuarioDeveAssinarID == viewModel.UsuarioDeveAssinarID)));

            if (viewModel.BloquearEmissaoDeCertidao.HasValue)
            {
                var valor = Convert.ToBoolean(viewModel.BloquearEmissaoDeCertidao);
                Predicado = Predicado.And(x => x.BloquearEmissaoDeCertidao == valor);
            }

            if (viewModel.PossuiInstrucaoTecnica.HasValue)
            {
                Predicado = viewModel.PossuiInstrucaoTecnica == EBoleano.SIM ?
                    Predicado.And(x => x.ProcessoAIJulgamentoValido.InstrucaoTecnica.SituacaoValorID == ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA) :
                    Predicado.And(x => x.ProcessoAIJulgamentoValido.InstrucaoTecnica == null || x.ProcessoAIJulgamentoValido.InstrucaoTecnica.SituacaoValorID != ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA);
            }

            PrepararParametrosDaConsultaOuConsultaAguardandoRelatoOuConsultaAguardandoInstrucaoTecnica(viewModel);

            if (!viewModel.TipoDocumentoProcessoAutoInfracao.HasValue) return;

            var assinou = viewModel.AssinouDocumento == EBoleano.SIM;
            switch (viewModel.TipoDocumentoProcessoAutoInfracao)
            {
                case ETipoDocumentoProcessoAutoInfracao.Decisão:
                    Predicado = Predicado.And(x => x.Julgamentos.Any(j => j.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO && j.ProcessoAdmDocumentoID.HasValue && j.ProcessoAdmDocumento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO && j.ProcessoAdmDocumento.Assinaturas.Any(a => a.SituacaoValorID == ESituacao.ATIVO && a.UsuarioDeveAssinarID == viewModel.AssinadorDocumentoID && (assinou ? a.DataAssinatura.HasValue : !a.DataAssinatura.HasValue))));
                    break;
                case ETipoDocumentoProcessoAutoInfracao.Ofício:
                    Predicado = Predicado.And(x => x.Julgamentos.Any(j => j.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO && j.Oficios.Any(o => o.ProcessoAdmDocumento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO && o.ProcessoAdmDocumento.Assinaturas.Any(a => a.SituacaoValorID == ESituacao.ATIVO && a.UsuarioDeveAssinarID == viewModel.AssinadorDocumentoID && (assinou ? a.DataAssinatura.HasValue : !a.DataAssinatura.HasValue)))));
                    break;
                case ETipoDocumentoProcessoAutoInfracao.Instrução_Técnica:
                    Predicado = Predicado.And(x => x.Julgamentos.Any(j => j.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO && j.HistoricoInstrucaoTecnicas.Any(i => i.Documento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO && i.Documento.Assinaturas.Any(a => a.SituacaoValorID == ESituacao.ATIVO && a.UsuarioDeveAssinarID == viewModel.AssinadorDocumentoID && (assinou ? a.DataAssinatura.HasValue : !a.DataAssinatura.HasValue)))));
                    break;
            }
        }

        private void PrepararParametrosDaConsultaOuConsultaAguardandoRelatoOuConsultaAguardandoInstrucaoTecnica(ConsultaProcessoAutoInfracaoViewModel viewModel)
        {
            if (viewModel == null) return;

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || x.ProcessoAdministrativo.NumeroProtocolo.Equals(soNumeros));
            }

            viewModel.CpfCnpjAutuado = viewModel.CpfCnpjAutuado.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjAutuado))
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.Interessados.Any(i => i.CpfCnpj.Equals(viewModel.CpfCnpjAutuado)));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeAutuado))
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.Interessados.Any(i => i.Nome.ToLower().Contains(viewModel.NomeAutuado.ToLower())));

            if (viewModel.IrregularidadeFiscalizadaID.HasValue)
                Predicado = Predicado.And(x => x.IrregularidadeFiscalizadaID == viewModel.IrregularidadeFiscalizadaID);

            if (viewModel.TipoProcessoValorID.HasValue)
                Predicado = Predicado.And(x => x.TipoProcessoValorID == viewModel.TipoProcessoValorID);

            if (viewModel.NivelInstancia.HasValue && !viewModel.ProcessoInstanciaID.HasValue)
                Predicado = Predicado.And(x => x.ProcessoAIJulgamentoValido.NivelInstanciaValorID == viewModel.NivelInstancia);

            if (viewModel.ProcessoInstanciaID.HasValue)
                Predicado = Predicado.And(x => x.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadoraID == viewModel.ProcessoInstanciaID && x.ProcessoAIJulgamentoValido.NivelInstanciaValorID == viewModel.NivelInstancia);
        }
    }
}