namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Administrativo;
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.PF;
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;
    using Commons.Util;
    using Confissao;
    using ConstantTypes;
    using ConstantTypes.Processo;
    using ConstantTypes.Processo.AutoInfracao;
    using Distribuicao;
    using DividaAtiva;
    using Fiscalizacao;
    using Fiscalizacao.Auto;
    using Julgamento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class ProcessoAutoInfracao : BaseEntity
    {
        public ProcessoAutoInfracao() { }

        public ProcessoAutoInfracao(ProcessoAutoInfracao processo, ProcessoAdministrativo processoAdministrativo, int usuarioID)
        {
            DataAutuacao = processo.DataAutuacao;
            DataRecebimentoProcesso = processo.DataRecebimentoProcesso;
            FiscalAutuacaoID = processo.FiscalAutuacaoID;
            TipoProcessoValorID = processo.TipoProcessoValorID;
            IrregularidadeFiscalizadaID = processo.IrregularidadeFiscalizadaID;
            Endereco = processo.Endereco;
            EnderecoAutuadoID = processo.EnderecoAutuadoID;
            ProcessoAdministrativo = processoAdministrativo;
            ProcessoAdministrativoID = processoAdministrativo?.ProcessoAdministrativoID ?? 0;
            ConfigurarCamposParaNovoProcesso(usuarioID);
        }

        public int ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int? AutoInfracaoID { get; set; }
        public int EnderecoAutuadoID { get; set; }
        public DateTime DataAutuacao { get; set; }
        public DateTime? DataRecebimentoProcesso { get; set; }
        public int IrregularidadeFiscalizadaID { get; set; }
        public int FiscalAutuacaoID { get; set; }
        public ETipoProcessoAutoInfracao TipoProcessoValorID { get; set; }
        public ESituacaoProcessoAutoInfracao SituacaoValorID { get; set; }
        public ESituacaoProcessoAutoInfracao? SituacaoAnteriorValorID { get; set; }
        public EAcaoProcessoAutoInfracao UltimaAcaoValorID { get; set; }
        public string Justificativa { get; set; }
        public string JustificativaAnterior { get; set; }
        public int? ProcessoMotivoAnteriorID { get; set; }


        public int? ProcessoAIJulgamentoValidoID { get; set; }
        public int? ProcessoAIInstanciaJulgadoraID { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public bool BloquearEmissaoDeCertidao { get; set; }
        public int? UsuarioBloqueioDistribuicaoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public EModalidadeCurso? ModalidadeValorID { get; set; }
        public int? ProcessoMotivoModalidadeID { get; set; }
        public string JustificativaModalidade { get; set; }
        public int? AnalistaRelatorDiligenciaImpedimentoPessoaID { get; set; }
        public ETipoDiligenciaImpedimentoProcessoAutoInfracao? TipoDiligenciaImpedimentoValorID { get; set; }

        public virtual Pessoa AnalistaRelatorDiligenciaImpedimento { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual AutoInfracao AutoInfracao { get; set; }
        public virtual EnderecoFiscalizacao Endereco { get; set; }
        public virtual IrregularidadeFiscalizada IrregularidadeFiscalizada { get; set; }
        public virtual PessoaFisica Fiscal { get; set; }
        public virtual ProcessoMotivo ProcessoMotivo { get; set; }
        public virtual ProcessoMotivo ProcessoMotivoAnterior { get; set; }
        public virtual ProcessoMotivo ProcessoMotivoModalidade { get; set; }
        public virtual ProcessoAIJulgamento ProcessoAIJulgamentoValido { get; set; }
        public virtual ProcessoAIInstanciaJulgadora ProcessoAIInstanciaJulgadora { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ProcessoAIJulgamento> Julgamentos { get; set; } = new List<ProcessoAIJulgamento>();
        public virtual ICollection<ProcessoAIHistorico> Historicos { get; set; } = new List<ProcessoAIHistorico>();
        public virtual ICollection<ProcessoAIConfissaoDivida> ConfissoesDeDivida { get; set; } = new List<ProcessoAIConfissaoDivida>();
        public virtual ICollection<ProcessoAIProcessoAdmDocumento> Documentos { get; set; } = new List<ProcessoAIProcessoAdmDocumento>();
        public virtual ICollection<DividaAtiva> DividasAtiva { get; set; } = new List<DividaAtiva>();
        public virtual ICollection<ProcessoAIRecurso> Recursos { get; set; } = new List<ProcessoAIRecurso>();
        public virtual ICollection<ProcessoAIDistribuicaoLoteProcesso> DistribuicoesEmLote { get; set; } = new List<ProcessoAIDistribuicaoLoteProcesso>();

        public List<ProcessoAIRecurso> RecursosComSituacao(ESituacaoProcessoAIRecurso situacaoValorID) => Recursos.Where(r => r.SituacaoValorID == situacaoValorID).OrderBy(r => r.DataCadastro).ToList();
        public List<ProcessoAIJulgamento> JulgamentosComSituacao(ESituacaoProcessoAIJulgamento situacao) => Julgamentos.Where(x => x.SituacaoValorID == situacao).OrderBy(r => r.DataCadastro).ToList();
        public List<ProcessoAIConfissaoDivida> ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida situacao) => ConfissoesDeDivida.Where(x => x.SituacaoValorID == situacao).OrderBy(r => r.DataCadastro).ToList();
        public List<ProcessoAIProcessoAdmDocumento> DocumentosComSituacao(ESituacaoProcessoAdmDocumento situacao) => Documentos.Where(x => x.SituacaoValorID == situacao).OrderBy(r => r.DataCadastro).ToList();
        public bool AutuadoEhDoSistema => AutoInfracao != null && AutoInfracao.EhDoSistema || ObterAutuado() != null && (ObterAutuado().Pessoa is ProfissionalSistema || ObterAutuado().Pessoa is EmpresaSistema);


        public string ObterNumeroProtocoloFormatado()
        {
            return ProcessoAdministrativo?.NumeroProtocoloFormatado;
        }

        public EFiltroAcaoProcessoAutoInfracao NovaAcao()
        {
            if (SituacaoValorID == ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO) return EFiltroAcaoProcessoAutoInfracao.Tramitar_para_próxima_instância;

            if (new[] { ESituacaoProcessoAutoInfracao.JULGADO, ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO }.Contains(SituacaoValorID)
                && ProcessoAIJulgamentoValido != null
                && !ObterRecursoAtivosPorInstanciaJulgadora(ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora?.TipoInstanciaJulgadoraValorID ?? 0).Any()
                && ProcessoAIJulgamentoValido.DataPrevisaoTermoInicial <= Today
                && ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO)
                return EFiltroAcaoProcessoAutoInfracao.Tramitar_para_Dívida_Ativa;

            //Se a situação do processo é igual a em pagamento e existem boletos vencidos e não pagos, prazo 1 dia
            if (SituacaoValorID == ESituacaoProcessoAutoInfracao.EM_PAGAMENTO
                && ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Any(c => c.ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada && p.DataEncaminharParaDividaAtiva < Today))
                && ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO)
                return EFiltroAcaoProcessoAutoInfracao.Tramitar_para_Dívida_Ativa;

            return 0;
        }

        internal void InformarDataPrevisaoTermoInicial(DateTime data, int usuarioID)
        {

            VerificaSeEstaComSituacao(new []{ESituacaoProcessoAutoInfracao.JULGADO,ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO});

            if (!EhValido) return;

            ProcessoAIJulgamentoValido.InformarDataPrevisaoTermoInicial(data,usuarioID);

            if (EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAIJulgamentoValido.ObterMensagens());
        }

        internal void AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAutoInfracao acaoProcessoAutoInfracaoValorID, int usuarioID)
        {
            var historico = new ProcessoAIHistorico(acaoProcessoAutoInfracaoValorID, usuarioID);
            historico.CriarHistorico(this);
            if (historico.EstadoValido())
            {
                UltimaAcaoValorID = acaoProcessoAutoInfracaoValorID;
                Historicos.Add(historico);
                return;
            }

            AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }

        public ProcessoAdmInteressado ObterAutuado()
        {
            return ProcessoAdministrativo.InteressadosAtivos.First();
        }

        internal ProcessoAIConfissaoDivida ObterUltimaConfissaoDeDividaAtiva()
        {
            return ConfissoesDeDivida.LastOrDefault(x => x.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO);
        }

        public ProcessoAIConfissaoDivida ObterUltimaConfissaoDeDividaAtivaValidaComPagamentoEComParcelasEmAberto()
        {
            var confissaoDivida = ObterUltimaConfissaoDeDividaAtiva();
            if (confissaoDivida != null && confissaoDivida.ParcelasAtivas.Any(p => p.ParcelaEstaPaga) && confissaoDivida.ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada && p.DataEncaminharParaDividaAtiva < Today)) return confissaoDivida;

            return null;
        }

        public override bool EstadoValido()
        {
            if (ProcessoAdministrativoID <= 0)
            {
                AdicionarQuebraDeRegra("Processo administrativo não informado!");
                return false;
            }

            if (DataAutuacao == MinValue)
            {
                AdicionarQuebraDeRegra("Data da autuação não informada!");
                return false;
            }

            if (DataAutuacao > Now)
            {
                AdicionarQuebraDeRegra("A data da autuação não pode ser uma data futura!");
                return false;
            }

            if (IrregularidadeFiscalizadaID <= 0)
            {
                AdicionarQuebraDeRegra("Infração/Penalidade não informada!");
                return false;
            }

            if (FiscalAutuacaoID <= 0)
            {
                AdicionarQuebraDeRegra("Fiscal não informado!");
                return false;
            }

            if (SituacaoValorID <= 0)
            {
                AdicionarQuebraDeRegra("Situação não informada!");
                return false;
            }

            if (UsuarioCadastroID <= 0)
            {
                AdicionarQuebraDeRegra("Usuário de cadastro não informado!");
                return false;
            }

            if (DataCadastro == MinValue)
            {
                AdicionarQuebraDeRegra("Data de cadastro não informada!");
                return false;
            }

            if (!DataRecebimentoProcesso.HasValue || DataRecebimentoProcesso == MinValue)
            {
                AdicionarQuebraDeRegra("Informe a data de recebimento do Processo!");
                return false;
            }

            if (DataRecebimentoProcesso > Now)
            {
                AdicionarQuebraDeRegra("A data de recebimento do processo não pode ser uma data futura!");
                return false;
            }

            if (DataRecebimentoProcesso.Value.Date < DataAutuacao.Date)
            {
                AdicionarQuebraDeRegra("A data de recebimento do processo não pode ser menor que a data de autuação!");
                return false;
            }

            if (TipoProcessoValorID <= 0)
            {
                AdicionarQuebraDeRegra("Informe o tipo do processo!");
                return false;
            }

            if (Endereco == null)
            {
                AdicionarQuebraDeRegra("Endereço não informado!");
                return false;
            }

            if (Endereco.EstadoValido()) return true;

            AdicionarQuebrasDeRegra(Endereco.ObterMensagens());
            return false;
        }

        internal void AtribuirSituacao(ESituacaoProcessoAutoInfracao situacaoProcessoAutoInfracao, int usuarioID)
        {
            SituacaoValorID = situacaoProcessoAutoInfracao;
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void AtribuirSituacaoAdicionandoHistorico(ESituacaoProcessoAutoInfracao situacaoProcessoAutoInfracao, EAcaoProcessoAutoInfracao acaoProcessoAutoInfracao, int usuarioID)
        {
            AtribuirSituacao(situacaoProcessoAutoInfracao, usuarioID);
            AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(acaoProcessoAutoInfracao, usuarioID);
        }

        internal void VerificaSeEstaComSituacao(ESituacaoProcessoAutoInfracao situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O processo não está com a situação {situacaoValorID.Descricao()}!");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoProcessoAutoInfracao[] situacoes)
        {
            if (situacoes.Contains(SituacaoValorID)) return;

            AdicionarQuebraDeRegra($"O processo não está com a situação {string.Join(" ou ", situacoes.Select(s => s.Descricao()))}!");
        }

        internal void VerificaSePodeInterromper()
        {
            if(SituacaoValorID == ESituacaoProcessoAutoInfracao.INTERROMPIDO)
                AdicionarQuebraDeRegra("O Processo já encontra-se interrompido");

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.INTERROMPIDO);
            if(ProcessoAdministrativo.EhValido) return;

            AdicionarQuebraDeRegra("Para interromper o processo AI é necessário que o Processo Administrativo esteja interrompido!");

        }

        internal void Interromper(int usuarioID)
        {
            VerificaSePodeInterromper();
            
            if(!EhValido) return;

            SituacaoAnteriorValorID = SituacaoValorID;
            ProcessoMotivoAnteriorID = ProcessoMotivoID;
            JustificativaAnterior = Justificativa;
            ProcessoMotivoID = null;
            Justificativa = null;

            AtribuirSituacaoAdicionandoHistorico(ESituacaoProcessoAutoInfracao.INTERROMPIDO,EAcaoProcessoAutoInfracao.Atualizar_Situação,usuarioID);

        }

        internal void RemoverImpedimento(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAutoInfracao.INTERROMPIDO);

            if (!EhValido) return;

            SituacaoValorID = SituacaoAnteriorValorID ?? 0;
            ProcessoMotivoID = ProcessoMotivoAnteriorID;
            Justificativa = JustificativaAnterior;
            ProcessoMotivo = ProcessoMotivoAnterior;

            SituacaoAnteriorValorID = null;
            ProcessoMotivoAnteriorID = null;
            JustificativaAnterior = null;

            AtribuirSituacaoAdicionandoHistorico(SituacaoValorID, EAcaoProcessoAutoInfracao.Atualizar_Situação, usuarioID);

        }

        internal void VerificaSePodeBloquearOuDesbloquearEmissaoDeCertidao()
        {
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdministrativo.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            if (!BloquearEmissaoDeCertidao)
            {
                var situacoesPermitidasParaBloqueio = new[] { ESituacaoProcessoAutoInfracao.JULGADO, ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO };
                if (!situacoesPermitidasParaBloqueio.Contains(SituacaoValorID))
                    AdicionarQuebraDeRegra($"Só é permitido bloquear a emissão de certidão quando o processo estiver {string.Join(" ou ", situacoesPermitidasParaBloqueio.Select(x => x.Descricao()))}!");

                return;
            }

            var situacoesPermitidasParaDesbloqueio = new[]
            {
                ESituacaoProcessoAutoInfracao.PRESCRITO,
                ESituacaoProcessoAutoInfracao.ARQUIVADO,
                ESituacaoProcessoAutoInfracao.EM_PAGAMENTO,
                ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO,
                ESituacaoProcessoAutoInfracao.REANÁLISE,
                ESituacaoProcessoAutoInfracao.NULIDADE
            };
            if (!situacoesPermitidasParaDesbloqueio.Contains(SituacaoValorID))
            {
                AdicionarQuebraDeRegra($"Só é permitido desbloquear a emissão de certidão quando o processo estiver {string.Join(" ou ", situacoesPermitidasParaDesbloqueio.Select(x => x.Descricao()))}!");
                return;
            }

            if (SituacaoValorID != ESituacaoProcessoAutoInfracao.EM_PAGAMENTO) return;

            var confissaoDeDivida = ObterUltimaConfissaoDeDividaAtiva();
            if (confissaoDeDivida == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter a confissão de dívida!");
                return;
            }

            if (confissaoDeDivida.ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada))
                AdicionarQuebraDeRegra("Só é permitido desbloquear a emissão de certidão de processo em pagamento quando não houver parcelas vencidas em aberto!");
        }

        internal void BloquearDesbloquearEmissaoDeCertidao(int usuarioID)
        {
            if (!BloquearEmissaoDeCertidao)
            {
                BloquearEmissaoDeCertidao = true;
                AtribuirSituacaoAdicionandoHistorico(SituacaoValorID, EAcaoProcessoAutoInfracao.Bloquear_Emissão_de_Certidão, usuarioID);
                return;
            }

            BloquearEmissaoDeCertidao = false;
            AtribuirSituacaoAdicionandoHistorico(SituacaoValorID, EAcaoProcessoAutoInfracao.Desbloquear_Emissão_de_Certidão, usuarioID);
        }

        internal void VerificaSeFoiAtribuidoAoUsuarioLogado(UsuarioLogado usuarioLogado)
        {
            if (ProcessoAdministrativo.UsuarioAtribuicaoID == usuarioLogado.UsuarioID) return;

            AdicionarQuebraDeRegra($"O processo administrativo não foi atribuído para {usuarioLogado.Nome}!");
        }

        internal void VerificaSePodeGerarOficio(UsuarioLogado usuarioLogado)
        {
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdministrativo.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            ProcessoAdministrativo.VerificaSeFoiRecebido();
            if (!ProcessoAdministrativo.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            var situacoesPermitidas = new[]
            {
                ESituacaoProcessoAutoInfracao.JULGADO,
                ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO,
                ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO,
                ESituacaoProcessoAutoInfracao.ARQUIVADO,
                ESituacaoProcessoAutoInfracao.NULIDADE
            };
            if (!situacoesPermitidas.Contains(SituacaoValorID))
            {
                AdicionarQuebraDeRegra($"Só é permitido bloquear gerar ofício quando o processo estiver {string.Join(" ou ", situacoesPermitidas.Select(x => x.Descricao()))}!");
                return;
            }

            VerificaSeExisteUltimoJulgamentoAtivo();
            if (!EhValido) return;

            ObterAutuado().Pessoa.VerificaSePossuiEnderecoDeCorrespondencia();
            if (!ObterAutuado().Pessoa.EhValido)
            {
                AdicionarQuebrasDeRegra(ObterAutuado().Pessoa.ObterMensagens());
                return;
            }

            if (new[] { ESituacaoPenalidade.Arquivamento, ESituacaoPenalidade.Nulidade }.Contains(ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID ?? 0)) return;

            if (!ProcessoAIJulgamentoValido.TituloID.HasValue)
            {
                AdicionarQuebraDeRegra("Não é possível gerar ofício para julgamento sem título financeiro!");
                return;
            }

            if (ProcessoAIJulgamentoValido.Titulo.Valor <= 0)
                AdicionarQuebraDeRegra("O valor do Título financeiro não pode ser menor ou igual à zero!");
        }

        internal void VerificaSePodeGerarTituloFinanceiro()
        {
            VerificaSePodeGerarTituloFinanceiroOu2ViaBoleto();
            if (!EhValido) return;

            ProcessoAIJulgamentoValido.VerificaSePodeGerarTituloFinanceiro();
            if (ProcessoAIJulgamentoValido.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAIJulgamentoValido.ObterMensagens());
        }

        internal void VerificaSePodeGerar2ViaBoleto()
        {
            VerificaSePodeGerarTituloFinanceiroOu2ViaBoleto();
            if (!EhValido) return;

            ProcessoAIJulgamentoValido.VerificaSePodeGerar2ViaBoleto();
            if (ProcessoAIJulgamentoValido.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAIJulgamentoValido.ObterMensagens());
        }

        internal void VerificaSePodeAlterarSituacaoParaRegularizado()
        {
            if (PossuiConfissaDeDividaAtiva())
                VerificaSeEstaComSituacao(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO);

            VerificaSePossuiMaisDeUmaConfissaDeDividaAtiva();

            if (ProcessoAIJulgamentoValido?.Titulo != null && !ProcessoAIJulgamentoValido.Titulo.TituloEstaQuitado || !QuitouParcelamentoConfissaoDivida())
                AdicionarQuebraDeRegra("O Processo não está pago!");
        }

        internal void VerificaSePodeAlterarSituacaoParaJulgado()
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA);
            VerificaSeExisteUltimoJulgamentoAtivo();
            if (!EhValido) return;

            ProcessoAIJulgamentoValido.VerificaSeDecisaoFoiAssinada();
            if (ProcessoAIJulgamentoValido.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAIJulgamentoValido.ObterMensagens());
        }

        public bool PossuiVinculoControlePostagemAtivo(string cpfCnpj)
        {
            return ProcessoAdministrativo.ControleDePostagensAtivos.Any(cp => cp.Pessoa.CpfCnpj == cpfCnpj && cp.ProcessoAIJulgamentos.Any(j => j.ProcessoAIJulgamentoID == ProcessoAIJulgamentoValidoID));
        }

        public bool PodeDistribuir()
        {
            return ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO && new[]
            {
                ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO,
                ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO,
                ESituacaoProcessoAutoInfracao.DILIGÊNCIA_RESPONDIDA,
                ESituacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO
            }.Contains(SituacaoValorID);
        }

        public bool PodeDistribuirAnalistaTecnico()
        {
            return SituacoesPermitemDistribuicaoAnaliseTecnica().Contains(SituacaoValorID);
        }

        public bool PodeInformarDecisaoInstancia()
        {
            return SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO && ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO;
        }

        public bool PodeInformarConfissaoDivida()
        {
            return ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && new[] { ESituacaoProcessoAutoInfracao.JULGADO, ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO }.Contains(SituacaoValorID)
                && !ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Any();
        }

        public bool PodeSolicitarAssinaturaConfissao()
        {
            return ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_SOLICITAR_ASSINATURA_DO_TERMO_DE_CONFISSÃO_DE_DÍVIDA
                && ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Any();
        }

        public bool PodeApresentarRecurso()
        {
            return ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && SituacaoValorID == ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO
                && ProcessoAIJulgamentoValidoID.HasValue;
        }

        public bool PossuiRecursoAtivoParaUltimoJulgamento()
        {
            return ProcessoAIJulgamentoValidoID.HasValue && ObterRecursoAtivosPorInstanciaJulgadora(ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora?.TipoInstanciaJulgadoraValorID ?? 0).Any();
        }

        public bool PodeEnviarParaJulgamento()
        {
            return ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO && PodeInformarJulgamento();
        }

        public bool PodeGerarOficio()
        {
            return ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && ProcessoAdministrativo.UsuarioRecebimentoAtualID.HasValue
                && new[]
                {
                    ESituacaoProcessoAutoInfracao.JULGADO,
                    ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO,
                    ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO,
                    ESituacaoProcessoAutoInfracao.NULIDADE,
                    ESituacaoProcessoAutoInfracao.ARQUIVADO
                }.Contains(SituacaoValorID)
                && ProcessoAIJulgamentoValidoID.HasValue
                && (ProcessoAIJulgamentoValido.TituloID.HasValue || new[] { ESituacaoPenalidade.Arquivamento, ESituacaoPenalidade.Nulidade }.Contains(ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID ?? 0));
        }

        public bool PodeGerarTituloFinanceiro()
        {
            return ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && !ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Any()
                && new[] { ESituacaoProcessoAutoInfracao.JULGADO, ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO }.Contains(SituacaoValorID)
                && ProcessoAIJulgamentoValidoID.HasValue
                && !ProcessoAIJulgamentoValido.TituloID.HasValue
                && ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID.HasValue
                && new[]
                {
                    ESituacaoPenalidade.Grau_máximo,
                    ESituacaoPenalidade.Manter_em_grau_mínimo
                }.Contains(ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID.Value);
        }

        public bool PodeCancelarConfissaoDeDivida()
        {
            return ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Any()
                && !ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Any(p => p.ParcelaEstaPaga);
        }

        public bool PodeBloquearEmissaoDeCertidao()
        {
            return !BloquearEmissaoDeCertidao
                && (ObterAutuado().EhEmpresaSistema || ObterAutuado().EhProfissionalSistema)
                && ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && new[] { ESituacaoProcessoAutoInfracao.JULGADO, ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO }.Contains(SituacaoValorID);
        }

        public bool PodeDesbloquearEmissaoDeCertidao()
        {
            return BloquearEmissaoDeCertidao
                && ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && (new[]
                {
                    ESituacaoProcessoAutoInfracao.PRESCRITO,
                    ESituacaoProcessoAutoInfracao.ARQUIVADO,
                    ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO,
                    ESituacaoProcessoAutoInfracao.REANÁLISE,
                    ESituacaoProcessoAutoInfracao.NULIDADE
                }.Contains(SituacaoValorID) || SituacaoValorID == ESituacaoProcessoAutoInfracao.EM_PAGAMENTO
                && ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Any()
                && ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.All(p => !p.ParcelaEstaAtrasada));
        }

        public bool EstaBloqueadoParaDistribuicao()
        {
            return UsuarioBloqueioDistribuicaoID.HasValue;
        }

        internal void VerificaSeEstaBloqueadoParaDistribuicao()
        {
            if (!EstaBloqueadoParaDistribuicao()) return;

            AdicionarQuebraDeRegra("O processo está bloqueado para distribuição!");
        }

        internal void VerificaSeEstaBloqueadoParaDistribuicaoPorOutroUsuario(int usuarioID)
        {
            if (!UsuarioBloqueioDistribuicaoID.HasValue || UsuarioBloqueioDistribuicaoID == usuarioID) return;

            AdicionarQuebraDeRegra("O processo está bloqueado para distribuição por outro usuário!");
        }

        internal void InformarUsuarioBloqueioDistribuicao(int usuarioID)
        {
            if (EstaBloqueadoParaDistribuicao()) return;

            UsuarioBloqueioDistribuicaoID = usuarioID;
        }

        public List<ProcessoAIRecurso> ObterRecursoAtivosPorInstanciaJulgadora(ETipoInstanciaJulgadora tipoInstanciaJulgadora)
        {
            return RecursosComSituacao(ESituacaoProcessoAIRecurso.ATIVO).Where(r => r.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == tipoInstanciaJulgadora).ToList();
        }

        internal void AtualizarProcessoRegularizado(int usuarioID)
        {
            VerificaSePodeAlterarSituacaoParaRegularizado();
            if (!EhValido) return;

            LimparMotivoEJustificativa();
            AtribuirSituacaoAdicionandoHistorico(ESituacaoProcessoAutoInfracao.MULTA_QUITADA, EAcaoProcessoAutoInfracao.Atualizar_Situação, usuarioID);
        }

        private void LimparMotivoEJustificativa()
        {
            ProcessoMotivoID = null;
            Justificativa = null;
        }

        private void AdicionarRecurso(ProcessoAIRecurso processoAIRecurso, int usuarioID)
        {
            processoAIRecurso.ConfigurarCamposParaInsercao(usuarioID);
            processoAIRecurso.EstadoValido();
            if (processoAIRecurso.EhValido)
            {
                Recursos.Add(processoAIRecurso);
                return;
            }

            AdicionarQuebrasDeRegra(processoAIRecurso.ObterMensagens());
        }
        private void VerificaSePodeGerarTituloFinanceiroOu2ViaBoleto()
        {
            var situacoesPermitidas = new[] { ESituacaoProcessoAutoInfracao.JULGADO, ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO };
            if (!situacoesPermitidas.Contains(SituacaoValorID))
            {
                AdicionarQuebraDeRegra($"O processo não está com a situação {string.Join(" ou ", situacoesPermitidas.Select(x => x.Descricao()))}!");
                return;
            }

            VerificaSeExisteUltimoJulgamentoAtivo();
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }
        private void LimparCamposProcessoMotivoEJustificativa()
        {
            ProcessoMotivoID = null;
            ProcessoMotivo = null;
            Justificativa = null;
        }
        private void AtualizarUsuarioEDataDeAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}