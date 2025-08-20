namespace Domain.Logic.Entities.DividaAtiva
{
    using Anuidade.Cobranca;
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Financeiro;
    using Processo;
    using Processo.Administrativo;
    using Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using TermoConfissao;
    using static System.DateTime;

    public partial class DividaAtiva : BaseEntity
    {
        public DividaAtiva() { }

        public DividaAtiva(DividaAtiva divida, int usuarioID)
        {
            ProcessoAdministrativoID = divida.ProcessoAdministrativoID;
            TipoProcessoValorID = divida.TipoProcessoValorID;
            DataRecebimento = divida.DataRecebimento;
            ConfigurarCamposInsercao(usuarioID);
            FaseValorID = EFaseDividaAtiva.Administrativa;
            SituacaoValorID = ESituacaoDividaAtiva.PRÉ_CADASTRO;
            Passos.Add(new DividaAtivaAtualizacaoPasso(usuarioID, EPassoDividaAtiva.Passo_1________Dados_Cadastrais));
        }

        public DividaAtiva(ProcessoAutoInfracao processoAutoInfracao, DateTime dataTermoInicial, decimal valorOriginal, decimal valorAtualizadoMulta, int usuarioID)
        {
            ProcessoAdministrativo = processoAutoInfracao.ProcessoAdministrativo;
            ProcessoAdministrativoID = processoAutoInfracao.ProcessoAdministrativoID;
            ProcessoAutoInfracao = processoAutoInfracao;
            ProcessoAutoInfracaoID = processoAutoInfracao.ProcessoAutoInfracaoID;
            DataRecebimento = Now;
            SituacaoValorID = ESituacaoDividaAtiva.GERADO;
            FaseValorID = EFaseDividaAtiva.Administrativa;
            TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            ConfigurarCamposInsercao(usuarioID);
            DividaAtivaAI = new DividaAtivaAI(processoAutoInfracao, dataTermoInicial, valorOriginal, valorAtualizadoMulta, usuarioID);
            AdicionarHistorico(EAcaoDividaAtiva.Gerado, usuarioID);
        }

        public int DividaAtivaID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public ETipoProcessoDividaAtiva TipoProcessoValorID { get; set; }
        public DateTime DataRecebimento { get; set; }
        public int? DividaAtivaCobrancaValidaID { get; set; }
        public int? UltimaDividaAtivaAtualizacaoPassoID { get; set; }
        public int? AnuidadeCobrancaID { get; set; }
        public int? ProcessoAutoInfracaoID { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public EFaseDividaAtiva FaseValorID { get; set; }
        public ESituacaoDividaAtiva SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DividaAtivaAI DividaAtivaAI { get; set; }
        public virtual DividaAtivaTCRescindido TermoConfissaoRescindido { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual DividaAtivaCobranca DividaAtivaCobrancaValida { get; set; }
        public virtual AnuidadeCobranca AnuidadeCobranca { get; set; }
        public virtual ProcessoAutoInfracao ProcessoAutoInfracao { get; set; }
        public virtual ProcessoMotivo ProcessoMotivo { get; set; }
        public virtual DividaAtivaAtualizacaoPasso UltimoPasso { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<DividaAtivaAnuidade> Anuidades { get; set; } = new List<DividaAtivaAnuidade>();
        public virtual ICollection<DividaAtivaAtualizacaoPasso> Passos { get; set; } = new List<DividaAtivaAtualizacaoPasso>();
        public virtual ICollection<DividaAtivaCobranca> Cobrancas { get; set; } = new List<DividaAtivaCobranca>();
        public virtual ICollection<DividaAtivaHistorico> Historicos { get; set; } = new List<DividaAtivaHistorico>();

        public IEnumerable<DividaAtivaAnuidade> AnuidadesAtivas => Anuidades.Where(a => a.SituacaoValorID == ESituacaoDividaAtivaAnuidade.ATIVA);
        public IEnumerable<DividaAtivaCobranca> CobrancasAtivas => Cobrancas.Where(a => a.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA);
        public IEnumerable<DividaAtivaCobranca> CobrancasCanceladas => Cobrancas.Where(a => a.SituacaoValorID == ESituacaoDividaAtivaCobranca.CANCELADA);

        //Campo não mapeado
        public string Descricao { get; set; }

        internal bool CobrancaValidaPossuiCDAGerada()
        {
            return DividaAtivaCobrancaValida != null && DividaAtivaCobrancaValida.PossuiCDAGerada();
        }

        public ProcessoAdmInteressado ObterInteressado()
        {
            return ProcessoAdministrativo?.InteressadosAtivos.FirstOrDefault();
        }

        public string ObterTipoProcesso()
        {
            return TipoProcessoValorID == ETipoProcessoDividaAtiva.Termo_de_Confissão
                ? $"{TipoProcessoValorID.Descricao()} - {TermoConfissaoRescindido?.NaturezaTermoRescindidoValorID.Descricao()}"
                : TipoProcessoValorID.Descricao();
        }

        public DateTime? ObterDataPrescricao()
        {
            switch (TipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Anuidade:
                    return AnuidadesAtivas.FirstOrDefault()?.DataPrescricao;
                case ETipoProcessoDividaAtiva.Auto_de_infração:
                    return DividaAtivaAI?.DataPrescricao;
                case ETipoProcessoDividaAtiva.Termo_de_Confissão:
                    return TermoConfissaoRescindido?.DataPrescricao;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public DateTime ObterDataTermoInicial()
        {
            switch (TipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Anuidade:
                    return AnuidadesAtivas.Any() ? AnuidadesAtivas.Max(a=>a.DataTermoInicial) : MinValue;
                case ETipoProcessoDividaAtiva.Auto_de_infração:
                    return DividaAtivaAI?.DataTermoInicial ?? MinValue;
                case ETipoProcessoDividaAtiva.Termo_de_Confissão:
                    return TermoConfissaoRescindido?.DataTermoInicial ?? MinValue;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        public ETipoProcessoDividaAtiva ObterTipoProcessoParaCalculoTermoConfissao()
        {
            return TipoProcessoValorID != ETipoProcessoDividaAtiva.Termo_de_Confissão
                ? TipoProcessoValorID
                : TermoConfissaoRescindido?.NaturezaTermoRescindidoValorID == ENaturezaTermoRescindido.Anuidade
                    ? ETipoProcessoDividaAtiva.Anuidade
                    : ETipoProcessoDividaAtiva.Auto_de_infração;
        }

        public string ObterExercicios() 
        {
            if (TipoProcessoValorID != ETipoProcessoDividaAtiva.Anuidade) return null;

            return string.Join(",", AnuidadesAtivas.Select(x => x.Exercicio));
        }

        internal void ValidarInteressado()
        {
            if (ProcessoAdministrativo.InteressadosAtivos.Count() != 1)
                AdicionarQuebraDeRegra("O Processo Administrativo deve possuir apenas um interessado!");
        }

        internal void AtualizarAndamento(string descricao, int usuarioID)
        {
            Descricao = descricao;
            AdicionarHistorico(EAcaoDividaAtiva.Atualizar_o_Andamento, usuarioID);

            if (!EhValido) return;

            AtribuirUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void AtualizarUltimoPasso(EPassoDividaAtiva passo, int usuarioID)
        {
            UltimoPasso = new DividaAtivaAtualizacaoPasso(usuarioID, passo) { DividaAtivaID = DividaAtivaID };

            if (UltimoPasso.EstadoValido())
            {
                Passos.Add(UltimoPasso);
                return;
            }

            AdicionarQuebrasDeRegra(UltimoPasso.ObterMensagens());
        }

        internal void AtribuirUsuarioEDataDeAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        internal void AdicionarHistorico(EAcaoDividaAtiva acaoValorID, int usuarioID)
        {
            var historico = new DividaAtivaHistorico(usuarioID, acaoValorID);
            historico.CriarHistorico(this);

            if (historico.EstadoValido())
            {
                Historicos.Add(historico);
                return;
            }

            AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }

        internal bool EstadoValidoDividaFisica()
        {
            EstadoValido();

            if (Passos == null || !Passos.Any())
                AdicionarQuebraDeRegra("Informe o passo!");
            else if (!Passos.Last().EstadoValido())
                AdicionarQuebrasDeRegra(UltimoPasso.ObterMensagens());

            return EhValido;
        }

        public override bool EstadoValido()
        {
            if (ProcessoAdministrativoID == 0)
                AdicionarQuebraDeRegra("Informe o processo!");

            if (TipoProcessoValorID == 0)
                AdicionarQuebraDeRegra("Informe o tipo do processo!");

            if (DataRecebimento == MinValue)
                AdicionarQuebraDeRegra("Informe a data de recebimento!");

            if (DataRecebimento > DataCadastro)
                AdicionarQuebraDeRegra("A data de recebimento não pode ser maior que a data de cadastro!");

            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            if (UsuarioCadastroID == 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }


        internal void VerificaSeEstaNaFase(EFaseDividaAtiva fase)
        {
            if (FaseValorID == fase) return;

            AdicionarQuebraDeRegra($"A processo não está na fase {fase.Descricao()}!");
        }


        internal void VerificaSeEhDoTipo(ETipoProcessoDividaAtiva tipoValorID)
        {
            if (TipoProcessoValorID == tipoValorID) return;

            AdicionarQuebraDeRegra($"A dívida não é {tipoValorID.Descricao()}!");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoDividaAtiva situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A dívida não está com a situação {situacaoValorID.Descricao()}!");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoDividaAtiva[] situacoes)
        {
            if (situacoes.Contains(SituacaoValorID)) return;

            AdicionarQuebraDeRegra($"A dívida não está com a situação {string.Join(" ou ", situacoes.Select(s => s.Descricao()))}!");
        }

        internal void VerificaSePodeConcluir()
        {
            EstadoValidoDividaFisica();
            ValidarInteressado();

            if (TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade)
                EstadoValidoInformacaoProcessoAnuidade(ObterInteressado().Pessoa as ProfissionalSistema, ObterInteressado().Pessoa as EmpresaSistema);

            if (TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração)
                EstadoValidoInformacaoProcessoAutoInfracao(DataRecebimento);

            foreach (var cobranca in CobrancasAtivas)
            {
                if (cobranca.EstadoValidoCobrancaFisica(DataRecebimento)) continue;

                AdicionarQuebrasDeRegra(cobranca.ObterMensagens());
            }
        }

        public bool PossuiCobrancaValidaComMemoriaDeCalculo()
        {
            return DividaAtivaCobrancaValida != null && DividaAtivaCobrancaValida.MemoriasDeCalculos.Any();
        }

        public bool SituacaoPagamentoPermiteGerarNovaCobranca()
        {
            return DividaAtivaCobrancaValida?.SituacaoPagamentoValorID == null
                   || ((DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO
                        || DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE)
                   && DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.PossuiGuiasAtivasVencidasSemPagamentoComBoletoVencido());
        }

        public bool PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva tipoCobrancaValorID)
        {
            return CobrancasAtivas.Any(x => x.TipoCobrancaValorID == tipoCobrancaValorID);
        }

        internal bool PossuiCobrancaAtivaPorTipoComInformacoesDeAR(ETipoCobrancaDividaAtiva tipoCobrancaValorID)
        {
            return CobrancasAtivas.Any(x => x.TipoCobrancaValorID == tipoCobrancaValorID && (x.CADIN?.NumeroAR != null || x.CartaCobranca?.NumeroAR != null));
        }

        public DividaAtivaCobranca ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva tipoCobrancaValorID)
        {
            return CobrancasAtivas.LastOrDefault(x => x.TipoCobrancaValorID == tipoCobrancaValorID);
        }

        public DividaAtivaCobranca ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva tipoCobrancaValorID)
        {
            return Cobrancas.LastOrDefault(x => x.TipoCobrancaValorID == tipoCobrancaValorID);
        }

        public ESituacaoDividaAtiva[] ObterSituacoesPermitidasParaGerarTermoConfissao()
        {
            return new[] { ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ESituacaoDividaAtiva.CDA_GERADA, ESituacaoDividaAtiva.EM_PROTESTO, ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA, ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA, ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO, ESituacaoDividaAtiva.CADIN };
        }

        internal void VerificaSePossuiTermoConfissaoAtivoOuAguardandoSolicitarAssinaturaOuAguardandoAssinatura()
        {
            var pagamento = ObterUltimoPagamentoAtivo();

            if (pagamento?.Pagamento?.DividaAtivaTermoConfissaoID == null || pagamento.Pagamento.DividaAtivaTermoConfissao.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.CANCELADO) return;

            AdicionarQuebraDeRegra($"A dívida {ProcessoAdministrativo.NumeroProtocoloFormatado} já possui Termo de Confissão!");
        }

        internal void VerificaSePossuiMemoriaDeCalculoParaPagamentoDaDataAtualParaFaseExecutiva()
        {
            if (FaseValorID != EFaseDividaAtiva.Executiva) return;

            if (DividaAtivaCobrancaValida?.ExecucaoFiscal?.UltimaMemoriaCalculoPagamento == null || DividaAtivaCobrancaValida.ExecucaoFiscal.UltimaMemoriaCalculoPagamento.DataCadastro.Date != Today)
                AdicionarQuebraDeRegra($"Não foi encontrado memória de cálculo para a data {Today.ToShortDateString()}!");
        }

        internal void AtribuirSituacaoPagamentoGerandoHistorico(ESituacaoPagamentoDividaAtivaCobranca situacaoPagamentoValorID, int usuarioID)
        {
            DividaAtivaCobrancaValida.AtribuirSituacaoPagamento(situacaoPagamentoValorID, usuarioID);
            AdicionarHistorico(EAcaoDividaAtiva.Atualizar_Situação_Pagamento, usuarioID);
            AtribuirUsuarioEDataDeAtualizacao(usuarioID);
        }

        public Endereco ObterEnderecoParaVincularPostagem()
        {
            if (DividaAtivaAI?.EnderecoAutuado != null) return new Endereco(DividaAtivaAI.EnderecoAutuado) { Municipio = DividaAtivaAI.EnderecoAutuado.Municipio };

            return ObterInteressado()?.Pessoa?.ObterEnderecoCorrespondencia();
        }

        internal void RemoverUltimaCobrancaValida()
        {
            DividaAtivaCobrancaValida = null;
            DividaAtivaCobrancaValidaID = null;
        }

        internal void AtribuirUltimaCobrancaValida(DividaAtivaCobranca dividaAtivaCobranca)
        {
            DividaAtivaCobrancaValida = dividaAtivaCobranca;
            DividaAtivaCobrancaValidaID = dividaAtivaCobranca?.DividaAtivaCobrancaID;
        }

        public ETipoCriterioCobranca ObterTipoCriterioCobranca()
        {
            if (ObterInteressado()?.TipoPessoa == null) return 0;

            return FaseValorID == EFaseDividaAtiva.Administrativa ? ObterTipoCriterioCobrancaAdministrativo() : ObterTipoCriterioCobrancaExecutivo();
        }

        public ETipoCriterioCobranca ObterTipoCriterioCobrancaEmolumentoCartorio()
        {
            if (ObterInteressado()?.TipoPessoa == null) return 0;

            return ObterInteressado().TipoPessoa == ETipoPessoa.FÍSICA ?
                ETipoCriterioCobranca.Dívida_Ativa_Emolumento_Cartório_Pessoa_Física :
                ETipoCriterioCobranca.Dívida_Ativa_Emolumento_Cartório_Pessoa_Jurídica;
        }

        public int ObterProximaOrdemParaGerarCobranca()
        {
            if (!CobrancasAtivas.Any()) return DividaAtivaCobranca.NumeroOrdemInicial;

            return CobrancasAtivas.Max(c => c.Ordem) + 1;
        }

        private void AdicionarCobrancaAtribuindoUltimaCobrancaValida(DividaAtivaCobranca dividaAtivaCobranca)
        {
            AdicionarCobranca(dividaAtivaCobranca);
            AtribuirUltimaCobrancaValida(dividaAtivaCobranca);
        }
        private void AdicionarCobranca(DividaAtivaCobranca dividaAtivaCobranca)
        {
            if (dividaAtivaCobranca.EstadoValido())
            {
                Cobrancas.Add(dividaAtivaCobranca);
                return;
            }

            AdicionarQuebrasDeRegra(dividaAtivaCobranca.ObterMensagens());
        }
        private void VerificaSeDividaAtivaCobrancaValidaEstaComSituacaoAtivaComTipoValido(ETipoCobrancaDividaAtiva tipoCobrancaValorID)
        {
            if (DividaAtivaCobrancaValida != null
                && DividaAtivaCobrancaValida.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                && DividaAtivaCobrancaValida.TipoCobrancaValorID == tipoCobrancaValorID
                && TipoCobrancaValorIDDeAcordoComASituacaoAtual().Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)) return;

            AdicionarQuebraDeRegra($"Não existe cobrança ativa para o tipo {tipoCobrancaValorID.Descricao()}!");
        }
        private void VerificaSeDividaAtivaCobrancaValidaEstaComSituacaoAtivaComTipoValido(ETipoCobrancaDividaAtiva[] tiposCobranca)
        {
            if (DividaAtivaCobrancaValida != null
                && DividaAtivaCobrancaValida.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                && tiposCobranca.Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)
                && TipoCobrancaValorIDDeAcordoComASituacaoAtual().Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)) return;

            AdicionarQuebraDeRegra($"Não existe cobrança ativa para os tipos {string.Join(",", tiposCobranca.Select(t => t.Descricao()))}!");
        }
        private void VerificaSeDividaAtivaCobrancaValidaPossuiBoletoNaoVencidoOuPagamento()
        {
            if (SituacaoPagamentoPermiteGerarNovaCobranca()) return;

            AdicionarQuebraDeRegra($"O processo está {DividaAtivaCobrancaValida.SituacaoPagamentoValorID.Descricao()} e seu boleto não está vencido!");
        }
        private void ConfigurarCamposInsercao(int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }
        private ETipoCriterioCobranca ObterTipoCriterioCobrancaAdministrativo()
        {
            return ObterInteressado().TipoPessoa == ETipoPessoa.FÍSICA ? ObterTipoCriterioCobrancaAdministrativoPessoaFisica() : ObterTipoCriterioCobrancaAdministrativoPessoaJuridica();
        }
        private ETipoCriterioCobranca ObterTipoCriterioCobrancaAdministrativoPessoaFisica()
        {
            switch (TipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Anuidade:
                    return ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________;

                case ETipoProcessoDividaAtiva.Auto_de_infração:
                    return ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________;

                case ETipoProcessoDividaAtiva.Termo_de_Confissão:
                    return TermoConfissaoRescindido.NaturezaTermoRescindidoValorID ==  ENaturezaTermoRescindido.Anuidade
                        ? ETipoCriterioCobranca.Termo_de_Confissão_Rescindido_Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________
                        : ETipoCriterioCobranca.Termo_de_Confissão_Rescindido_Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc___________Leis_5194__66_e_6496__77_________;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        private ETipoCriterioCobranca ObterTipoCriterioCobrancaAdministrativoPessoaJuridica()
        {
            switch (TipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Anuidade:
                    return ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PJ_Tributária_____Anuidades_________;
                case ETipoProcessoDividaAtiva.Auto_de_infração:
                    return ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PJ_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________;
                case ETipoProcessoDividaAtiva.Termo_de_Confissão:
                    return TermoConfissaoRescindido.NaturezaTermoRescindidoValorID == ENaturezaTermoRescindido.Anuidade 
                        ? ETipoCriterioCobranca.Termo_de_Confissão_Rescindido_Dívida_Ativa_em_Fase_Administrativa_PJ_Tributária_____Anuidades_________
                        : ETipoCriterioCobranca.Termo_de_Confissão_Rescindido_Dívida_Ativa_em_Fase_Administrativa_PJ_Não_Tributária_____Multas_Disc___________Leis_5194__66_e_6496__77_________;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        private ETipoCriterioCobranca ObterTipoCriterioCobrancaExecutivo()
        {
            return ObterInteressado().TipoPessoa == ETipoPessoa.FÍSICA ? ObterTipoCriterioCobrancaExecutivoPessoaFisica() : ObterTipoCriterioCobrancaExecutivoPessoaJuridica();
        }
        private ETipoCriterioCobranca ObterTipoCriterioCobrancaExecutivoPessoaFisica()
        {
            switch (TipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Anuidade:
                    return ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Executiva_PF_Tributária_____Anuidades_________;
                case ETipoProcessoDividaAtiva.Auto_de_infração:
                    return ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Executiva_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________;
                case ETipoProcessoDividaAtiva.Termo_de_Confissão:
                    return TermoConfissaoRescindido.NaturezaTermoRescindidoValorID == ENaturezaTermoRescindido.Anuidade ?
                        ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Executiva_PF_Tributária_____Anuidades_________ :
                        ETipoCriterioCobranca.Termo_de_Confissão_Rescindido_Dívida_Ativa_em_Fase_Executiva_PF_Não_Tributária_____Multas_Disc___________Leis_5194__66_e_6496__77_________;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        private ETipoCriterioCobranca ObterTipoCriterioCobrancaExecutivoPessoaJuridica()
        {
            switch (TipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Anuidade:
                    return ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Executiva_PJ_Tributária_____Anuidades_________;
                case ETipoProcessoDividaAtiva.Auto_de_infração:
                    return ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Executiva_PJ_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________;
                case ETipoProcessoDividaAtiva.Termo_de_Confissão:
                    return TermoConfissaoRescindido.NaturezaTermoRescindidoValorID == ENaturezaTermoRescindido.Anuidade ?
                        ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Executiva_PJ_Tributária_____Anuidades_________ :
                        ETipoCriterioCobranca.Termo_de_Confissão_Dívida_Ativa_em_Fase_Executiva_PJ_Não_Tributária_____Multas_Disc___________Leis_5194__66_e_6496__77_________;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        private ETipoCobrancaDividaAtiva[] TipoCobrancaValorIDDeAcordoComASituacaoAtual()
        {
            switch (SituacaoValorID)
            {
                case ESituacaoDividaAtiva.CDA_GERADA:
                case ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DA_CDA:
                    return new[] { ETipoCobrancaDividaAtiva.CDA, ETipoCobrancaDividaAtiva.CDA_Residual };
                case ESituacaoDividaAtiva.CADIN:
                case ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN:
                    return new[] { ETipoCobrancaDividaAtiva.CADIN };
                case ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA:
                    return new[] { ETipoCobrancaDividaAtiva.Carta_de_Cobrança };
                case ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA:
                    return new[] { ETipoCobrancaDividaAtiva.Notificação_de_Inscrição };
                case ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO:
                case ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO:
                    return new[] { ETipoCobrancaDividaAtiva.Termo_de_Inscrição };
                case ESituacaoDividaAtiva.EM_PROTESTO:
                case ESituacaoDividaAtiva.AGUARDANDO_DATA_DO_PROTESTO:
                    return new[] { ETipoCobrancaDividaAtiva.Protesto };
                case ESituacaoDividaAtiva.EXECUÇÃO_FISCAL:
                    return new[] { ETipoCobrancaDividaAtiva.Execução_Fiscal };
                default:
                    return new[] { (ETipoCobrancaDividaAtiva)0 };
            }
        }
        private void VerificaSeInteressadoPossuiRestricaoQueImpecaGerarcaoDeCobranca()
        {
            if (ObterInteressado().Pessoa == null || !ObterInteressado().Pessoa.PossuiRestricaoAtiva(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa)) return;

            AdicionarQuebraDeRegra($"{ObterInteressado().Nome} possui restrição do tipo {ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa.Descricao()}!");
        }
    }
}