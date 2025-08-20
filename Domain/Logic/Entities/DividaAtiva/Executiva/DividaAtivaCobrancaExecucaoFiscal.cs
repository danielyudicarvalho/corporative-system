namespace Domain.Logic.Entities.DividaAtiva.Executiva
{
    using Acompanhamento;
    using Architecture;
    using Autenticacao;
    using Cadastro.Judicial;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using MemoriaCalculo;
    using Processo.Administrativo;
    using Processo.Administrativo.Documento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using TermoConfissao;
    using static System.DateTime;
    public partial class DividaAtivaCobrancaExecucaoFiscal : BaseEntity
    {
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public int? DividaAtivaMemoriaCalculoID { get; set; }
        public string NumeroProcessoJudicial { get; set; }
        public DateTime? DataDistribuicao { get; set; }
        public DateTime? DataPeticao { get; set; }
        public int? OrgaoJulgadorID { get; set; }
        public int? ProcessoAdmDocumentoPeticaoID { get; set; }
        public int? UltimaMemoriaCalculoPagamentoID { get; set; }
        public int? UltimoDividaAtivaTermoConfissaoID { get; set; }

        public ETipoProcessoDividaAtiva? TipoProcessoValorID { get; set; }
        public ESituacaoDividaAtivaExecutiva SituacaoValorID { get; set; }
        public DateTime? DataPagamento { get; set; }
        public decimal? ValorPago { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public virtual OrgaoJulgador OrgaoJulgador { get; set; }
        public virtual DividaAtivaCobranca DividaAtivaCobranca { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual DividaAtivaMemoriaCalculo MemoriaCalculo { get; set; }
        public virtual ProcessoAdmDocumento DocumentoPeticao { get; set; }
        public virtual DividaAtivaCobrancaExecFiscMemoriaPag UltimaMemoriaCalculoPagamento { get; set; }

        public virtual DividaAtivaTermoConfissao UltimoTermoConfissao { get; set; }
        public virtual ICollection<DividaAtivaExecucaoFiscalAcompanhamento> Acompanhamentos { get; set; } = new List<DividaAtivaExecucaoFiscalAcompanhamento>();
        public virtual ICollection<DividaAtivaCertidao> CertidoesDividaAtiva { get; set; } = new List<DividaAtivaCertidao>();
        public virtual ICollection<DividaAtivaCobrancaExecucaoFiscalMovimento> Movimentos { get; set; } = new List<DividaAtivaCobrancaExecucaoFiscalMovimento>();
        public virtual ICollection<DividaAtivaCobrancaExecucaoFiscalMemoriaCalculo> MemoriasDeCalculo { get; set; } = new List<DividaAtivaCobrancaExecucaoFiscalMemoriaCalculo>();
        public virtual ICollection<DividaAtivaCobrancaExecFiscMemoriaPag> MemoriasDeCalculoPagamento { get; set; } = new List<DividaAtivaCobrancaExecFiscMemoriaPag>();


        public string Justificativa { get; set; }

        public IEnumerable<DividaAtivaExecucaoFiscalAcompanhamento> AcompanhamentosQueFazemParteDoCalculoDaGeracaoDeMemoriaParaPagamento => Acompanhamentos.Where(a => a.SituacaoValorID == ESituacaoExecucaoFiscalAcompanhamento.ATIVO && a.ItensQueFazemParteDoCalculoDaGeracaoDeMemoriaParaPagamento.Any());


        public bool PossuiTermoDeConfissaoRescindido()
        {
            return MemoriasDeCalculoPagamento.Any(x =>
                x.TermoConfissao?.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.RESCINDIDO);
        }

        internal void InformarTermoDeConfissao(int dividaAtivaTermoConfissaoID)
        {
            UltimoDividaAtivaTermoConfissaoID = dividaAtivaTermoConfissaoID;
            if (UltimaMemoriaCalculoPagamento != null && !UltimaMemoriaCalculoPagamento.DividaAtivaTermoConfissaoID.HasValue)
                UltimaMemoriaCalculoPagamento.DividaAtivaTermoConfissaoID = dividaAtivaTermoConfissaoID;
        }


        internal DateTime ObterDataPeticaoInicialParaCalculo()
        {
            if (!PossuiTermoDeConfissaoRescindido()) 
                return DataPeticao ?? MinValue;

            return MemoriasDeCalculoPagamento
                .Last(x => x.TermoConfissao?.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.RESCINDIDO)
                .TermoConfissao.ObterMenorDataVencimentoSemPagamento();
        }

        internal decimal ObterValorInicialParaCalculo()
        {
            if (!PossuiTermoDeConfissaoRescindido())
                return MemoriaCalculo.ValorAtualizado;

            return MemoriasDeCalculoPagamento
                .Last(x => x.TermoConfissao?.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.RESCINDIDO)
                .TermoConfissao.ObterSaldoDevedor();
        }

        public ETipoCriterioCobranca ObterTipoCriterioTermoRescindido()
        {
            return ObterInteressado().TipoPessoa == ETipoPessoa.FÍSICA
                ? ETipoCriterioCobranca
                    .Termo_de_Confissão_Rescindido_Dívida_Ativa_em_Fase_Executiva_PF_Não_Tributária_____Multas_Disc___________Leis_5194__66_e_6496__77_________
                : ETipoCriterioCobranca
                    .Termo_de_Confissão_Rescindido_Dívida_Ativa_em_Fase_Executiva_PJ_Não_Tributária_____Multas_Disc___________Leis_5194__66_e_6496__77_________;
        }


        public ProcessoAdmInteressado ObterInteressado()
        {
            return ProcessoAdministrativo?.InteressadosAtivos.FirstOrDefault();
        }

        internal void AdicionarAcompanhamento(DividaAtivaExecucaoFiscalAcompanhamento acompanhamento)
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL);

            if (!EhValido) return;

            if (acompanhamento.EstadoValido())
                Acompanhamentos.Add(acompanhamento);
            else
            {
                AdicionarMensagens(acompanhamento.ObterMensagens());
                EhValido = false;
            }
        }

        internal void CancelarAcompanhamento(int dividaAtivaExecucaoFiscalAcompanhamentoID, string justificativa, int usuarioID)
        {
            var acompanhamento = Acompanhamentos.FirstOrDefault(x => x.DividaAtivaExecucaoFiscalAcompanhamentoID == dividaAtivaExecucaoFiscalAcompanhamentoID);
            if (acompanhamento == null)
            {
                AdicionarQuebraDeRegra("Acompanhamento não foi encontrado!");
                return;
            }

            acompanhamento.Cancelar(justificativa, usuarioID);
            if (acompanhamento.EhValido) return;

            AdicionarMensagens(acompanhamento.ObterMensagens());
            EhValido = false;

        }

        internal void VerificaSeEstaComSituacao(ESituacaoDividaAtivaExecutiva situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A dívida não está com a situação {situacao.Descricao()}!");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoDividaAtivaExecutiva[] situacoes)
        {
            if (situacoes.Contains(SituacaoValorID)) return;

            AdicionarQuebraDeRegra($"A dívida não está com a situação {string.Join(" ou ", situacoes.Select(s => s.Descricao()))}!");
        }

        internal void InformarDadosExecucaoFiscal(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, int usuarioID)
        {
            VerificaSeEstaComSituacao(new[] { ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL, ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL });
            if (!EhValido) return;

            execucaoFiscal.SituacaoValorID = ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL;

            AdicionarMovimento(EAcaoDividaAtivaCobrancaExecucaoFiscal.Dados_da_execução_fiscal_informados, execucaoFiscal, usuarioID);
            if (!EhValido) return;

            NumeroProcessoJudicial = execucaoFiscal.NumeroProcessoJudicial;
            DataDistribuicao = execucaoFiscal.DataDistribuicao;
            OrgaoJulgadorID = execucaoFiscal.OrgaoJulgadorID;
            DataPeticao = execucaoFiscal.DataPeticao;

            if (SituacaoValorID == ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL)
                SituacaoValorID = ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL;

            ValidarDadosExecucaoFiscal();
        }

        public void InformarQuitacaoAcao(DateTime dataPagamento, decimal valorPago, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL);
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);

            if (!ProcessoAdministrativo.EhValido)
            {
                AdicionarMensagens(ProcessoAdministrativo.ObterMensagens());
                EhValido = false;
            }

            if (!EhValido) return;

            DataPagamento = dataPagamento;
            ValorPago = valorPago;
            DividaAtivaCobranca.AtribuirSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_JUÍZO, usuarioID);

            ValidarQuitacaoAcao();
            if (!EhValido) return;

            AdicionarMovimento(EAcaoDividaAtivaCobrancaExecucaoFiscal.Informada_quitação_da_ação, usuarioID);
        }

        internal void AdicionarMovimento(EAcaoDividaAtivaCobrancaExecucaoFiscal acaoValorID, int usuarioID)
        {
            var movimento = new DividaAtivaCobrancaExecucaoFiscalMovimento(acaoValorID, usuarioID);
            movimento.CriarMovimento(this);

            if (movimento.EstadoValido())
            {
                Movimentos.Add(movimento);
                return;
            }

            AdicionarMensagens(movimento.ObterMensagens());
            EhValido = false;
        }

        internal void AdicionarMovimento(EAcaoDividaAtivaCobrancaExecucaoFiscal acaoValorID, DividaAtivaCobrancaExecucaoFiscal execucaoFiscalNova, int usuarioID)
        {
            var movimento = new DividaAtivaCobrancaExecucaoFiscalMovimento(acaoValorID, usuarioID);
            movimento.CriarMovimento(this, execucaoFiscalNova);

            if (movimento.EstadoValido())
            {
                Movimentos.Add(movimento);
                return;
            }

            AdicionarMensagens(movimento.ObterMensagens());
            EhValido = false;
        }

        internal void InformarDataSituacaoEUsuarioDeCadastro(int usuarioID, ESituacaoDividaAtivaExecutiva situacaoValorID)
        {
            if (DividaAtivaCobrancaExecucaoFiscalID > 0) return;

            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = situacaoValorID;
        }

        internal void InformarMemoriaDeCalculoProcessoFisico(decimal valor, int usuarioID)
        {
            MemoriaCalculo = new DividaAtivaMemoriaCalculo(ObterValorDasCDAs(), valor, usuarioID);
        }

        public List<string> ObterNumeroCDAs()
        {
            return CertidoesDividaAtiva?.Select(x => x.NumeroFormatado).ToList();
        }

        public void VerificaSePodeEnviarProcessoFisicoParaExecucaoFiscal()
        {
            VerificaSePodeEnviarParaExecucaoFiscalProcessoDigitalOuFisico(false);
            if (!EhValido) return;

            ValidarDadosExecucaoFiscal();
        }

        public void VerificaSePodeEnviarProcessoDigitalParaExecucaoFiscal()
        {
            VerificaSePodeEnviarParaExecucaoFiscalProcessoDigitalOuFisico(true);
        }

        internal void AdicionarMemoriaCalculo(DividaAtivaCobrancaExecucaoFiscalMemoriaCalculo dividaAtivaCobrancaExecucaoFiscalMemoriaCalculo)
        {
            dividaAtivaCobrancaExecucaoFiscalMemoriaCalculo.EstadoValido();
            if (dividaAtivaCobrancaExecucaoFiscalMemoriaCalculo.EhValido)
            {
                MemoriasDeCalculo.Add(dividaAtivaCobrancaExecucaoFiscalMemoriaCalculo);
                return;
            }

            EhValido = false;
            AdicionarMensagens(dividaAtivaCobrancaExecucaoFiscalMemoriaCalculo.ObterMensagens());
        }

        internal void AdicionarMemoriaCalculoPagamento(DividaAtivaCobrancaExecFiscMemoriaPag memoriaCalculoPagamento)
        {
            if (memoriaCalculoPagamento.EstadoValido())
            {
                MemoriasDeCalculoPagamento.Add(memoriaCalculoPagamento);
                UltimaMemoriaCalculoPagamento = memoriaCalculoPagamento;
                return;
            }

            AdicionarQuebrasDeRegra(memoriaCalculoPagamento.ObterMensagens());
        }

        public override bool EstadoValido()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de cadastro!");

            return EhValido;
        }

        public void InformarAnexoPeticao(ProcessoAdmDocumento anexoPeticao, int usuarioID)
        {
            if (anexoPeticao == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o documento da petição!");
                return;
            }

            DocumentoPeticao = anexoPeticao;
            ProcessoAdmDocumentoPeticaoID = anexoPeticao.ProcessoAdmDocumentoID;

            AdicionarMovimento(EAcaoDividaAtivaCobrancaExecucaoFiscal.Petição_gerada, usuarioID);
        }

        internal void LimparCamposDaCobrancaAposRescindirTermo(int usuarioID)
        {
            DividaAtivaCobranca.ControlePagamentoValido = null;
            DividaAtivaCobranca.DividaAtivaCobrancaControlePagamentoValidoID = null;
            DividaAtivaCobranca.SituacaoPagamentoValorID = null;
            DividaAtivaCobranca.AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        private decimal ObterValorDasCDAs()
        {
            return CertidoesDividaAtiva?.Sum(x => x.Cobrancas.Sum(c => c.Valor)) ?? 0;
        }
        private void ValidarDadosExecucaoFiscal()
        {
            if (string.IsNullOrEmpty(NumeroProcessoJudicial))
                AdicionarQuebraDeRegra("Informe o Número do processo judicial!");

            if (DataDistribuicao == null || DataDistribuicao == MinValue)
                AdicionarQuebraDeRegra("Informe a data da distribuição!");

            if (DataDistribuicao > Now)
                AdicionarQuebraDeRegra($"A data da distribuição não pode ser maior que {Today.ToShortDateString()}!");

            VerificaSeDataPeticaoFoiInformada();

            if (DataPeticao > Now)
                AdicionarQuebraDeRegra($"A data da petição não pode ser maior que {Today.ToShortDateString()}!");

            if (DataDistribuicao.HasValue && CertidoesDividaAtiva.Any(c => c.DataEmissao.Date > DataDistribuicao.Value.Date))
                AdicionarQuebraDeRegra("A data da distribuição não pode ser inferior a data da emissão das CDAs");

            if (!OrgaoJulgadorID.HasValue || OrgaoJulgadorID <= 0)
                AdicionarQuebraDeRegra("Informe o Foro!");
        }

        private void VerificaSeDataPeticaoFoiInformada()
        {
            if (DataPeticao == null || DataPeticao == MinValue)
                AdicionarQuebraDeRegra("Informe a data da petição!");
        }

        private void ValidarQuitacaoAcao()
        {
            if (!DataPagamento.HasValue)
                AdicionarQuebraDeRegra("Informe a Data do pagamento!");
            else if (DataPagamento < DataDistribuicao)
                AdicionarQuebraDeRegra($"A Data do pagamento não pode ser menor que a data da distribuição do processo ({DataDistribuicao.DateTimeToStr()})!");
            else if (DataPagamento > Today)
                AdicionarQuebraDeRegra($"A Data do pagamento não pode ser maior que {Today.ToShortDateString()}!");
            if (!ValorPago.HasValue || ValorPago <= 0)
                AdicionarQuebraDeRegra("Informe o Valor pago!");

            if (DividaAtivaCobranca.SituacaoPagamentoValorID != ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_JUÍZO)
                AdicionarQuebraDeRegra("Informe a situação do pagamento!");
        }
        private void VerificaSePodeEnviarParaExecucaoFiscalProcessoDigitalOuFisico(bool digital)
        {
            EstadoValido();

            if (!CertidoesDividaAtiva.Any())
                AdicionarQuebraDeRegra("Informe a(s) CDA(s)!");

            if (MemoriaCalculo == null)
                AdicionarQuebraDeRegra("Informe a Memória do Cálculo!");
            else
            {
                MemoriaCalculo.EstadoValido();
                if (!MemoriaCalculo.EhValido)
                {
                    AdicionarMensagens(MemoriaCalculo.ObterMensagens());
                    EhValido = false;
                    return;
                }

                if (!digital) return;

                if (!MemoriasDeCalculo.Any())
                    AdicionarQuebraDeRegra("Obrigatório informar as memórias de cálculo para cada CDA!");
                else if (decimal.Round(MemoriaCalculo.ValorOriginal, 2) != decimal.Round(MemoriasDeCalculo.Sum(m => m.MemoriaCalculo.ValorOriginal), 2))
                    AdicionarQuebraDeRegra("O Valor Original deve corresponder a soma dos valores das memórias de cálculo das CDAs!");
                else if (decimal.Round(MemoriaCalculo.ValorAtualizado, 2) != decimal.Round(MemoriasDeCalculo.Sum(m => m.MemoriaCalculo.ValorAtualizado), 2))
                    AdicionarQuebraDeRegra("O Valor Atualizado deve corresponder a soma dos valores das memórias de cálculo das CDAs!");
                //else if (MemoriaCalculo.Calculo != string.Join("<br>", MemoriasDeCalculo.Select(m => m.MemoriaCalculo.Calculo)))
                //    AdicionarQuebraDeRegra("O Cálculo deve corresponder a soma dos valores das memórias de cálculo das CDAs!");
            }
        }
    }
}