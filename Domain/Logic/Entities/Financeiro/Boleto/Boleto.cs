namespace Domain.Logic.Entities.Financeiro.Boleto
{
    using Anuidade;
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.PF;
    using Cadastro.PJ;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using ConstantTypes.Processo.AutoInfracao;
    using Poco;
    using Processo.AutoInfracao;
    using Processo.AutoInfracao.Confissao;
    using RecuperacaoCredito;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class Boleto : BaseEntity
    {
        const decimal valorMinimoBoleto = 2m;

        public Boleto() { }

        public Boleto(ContaBancariaConvenio convenio, decimal valorTotal, Pessoa pagadorPessoa, ESituacaoBoleto situacaoValorID, DateTime dataVencimento, string mensagem, string mensagemCriteriosCobranca, bool bloqueiaImpressaoManutencao, bool bloqueiaSegundaViaManutencao)
        {
            CarteiraCobrancaValorID = convenio?.ContaBancaria?.CarteiraCobrancaValorID ?? 0;
            BeneficiarioContaBancariaID = convenio?.ContaBancariaID ?? 0;
            BeneficiarioContaBancaria = convenio?.ContaBancaria;
            ContaBancariaConvenioID = convenio?.ContaBancariaConvenioID ?? 0;
            Convenio = convenio;
            Valor = valorTotal;
            PagadorPessoaID = pagadorPessoa?.PessoaID ?? 0;
            PagadorPessoa = pagadorPessoa;
            SituacaoValorID = situacaoValorID;
            DataVencimento = dataVencimento;
            Mensagem = mensagem;
            MensagemCriteriosCobranca = mensagemCriteriosCobranca;
            DataDocumento = Now;
            BloqueiaImpressaoManutencao = bloqueiaImpressaoManutencao;
            BloqueiaSegundaViaManutencao = bloqueiaSegundaViaManutencao;
        }

        public int BoletoID { get; set; }
        public int BeneficiarioContaBancariaID { get; set; }
        public int ContaBancariaConvenioID { get; set; }
        public string NossoNumero { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime DataDocumento { get; set; }
        public int PagadorPessoaID { get; set; }
        public int? PessoaCorresponsavelID { get; set; }
        public ECarteiraCobranca CarteiraCobrancaValorID { get; set; }
        public ESituacaoBoleto SituacaoValorID { get; set; }
        public string Mensagem { get; set; }
        public string MensagemCriteriosCobranca { get; set; }
        public bool GeradoManual { get; set; }
        public bool PermiteCancelar { get; set; }
        public bool BloqueiaImpressaoManutencao { get; set; }
        public bool BloqueiaSegundaViaManutencao { get; set; }
        public int? RemessaID { get; set; }
        public int? BoletoOrigemResidualID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool EmTransmissao { get; set; }
        public bool ExecutouRotinaAposBaixa { get; set; }
        public DateTime? DataLimiteBloqueioTransmissao { get; set; }
        public DateTime? DataTransmissaoCaixa { get; set; }
        public DateTime? DataAlteracaoCaixa { get; set; }
        public DateTime? DataCancelamentoCaixa { get; set; }
        public int? UsuarioTransmissaoCaixaID { get; set; }
        public int? UsuarioAlteracaoCaixaID { get; set; }
        public int? UsuarioCancelamentoCaixaID { get; set; }
        public string PagadorFormatado => PagadorPessoa != null ? $"{PagadorPessoa.CpfCnpj.FormatarIeCpfCnpj()} - {(PagadorPessoa is PessoaJuridica pessoaJuridica ? pessoaJuridica.RazaoSocial : PagadorPessoa.Nome)}" : null;
        public string CorresponsavelFormatado => Corresponsavel != null ? $"{Corresponsavel.CpfCnpj.FormatarIeCpfCnpj()} - {(Corresponsavel is PessoaJuridica pessoaJuridica ? pessoaJuridica.RazaoSocial : Corresponsavel.Nome)}" : null;
        public string NossoNumeroImpressao => NossoNumero;
        public decimal ValorMinimo => valorMinimoBoleto;

        public virtual Pessoa PagadorPessoa { get; set; }
        public virtual Pessoa Corresponsavel { get; set; }
        public virtual ContaBancaria BeneficiarioContaBancaria { get; set; }
        public virtual ContaBancariaConvenio Convenio { get; set; }
        public virtual Remessa Remessa { get; set; }
        public virtual Boleto BoletoOrigemResidual { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioTransmissaoCaixa { get; set; }
        public virtual Usuario UsuarioAlteracaoCaixa { get; set; }
        public virtual Usuario UsuarioCancelamentoCaixa { get; set; }

        public virtual ICollection<Guia> Guias { get; set; } = new List<Guia>();
        public virtual ICollection<Boleto> BoletosResiduais { get; set; } = new List<Boleto>();
        public virtual ICollection<BoletoLogTransmissao> LogsTransmissao { get; set; } = new List<BoletoLogTransmissao>();
        public virtual ICollection<BoletoHistorico> Historicos { get; set; } = new List<BoletoHistorico>();
        public virtual ICollection<ProcessoAIConfissaoDividaParcela> ParcelasProcessoAiConfissao { get; set; } = new List<ProcessoAIConfissaoDividaParcela>();
        public virtual ICollection<AnuidadeProfissionalParcela> ParcelasAnuidadeProfissional { get; set; } = new List<AnuidadeProfissionalParcela>();
        public virtual ICollection<AnuidadeEmpresaParcela> ParcelasAnuidadeEmpresa { get; set; } = new List<AnuidadeEmpresaParcela>();

        public IEnumerable<Guia> GuiasComSituacao(ESituacaoGuia situacaoGuia) => Guias.Where(g => g.SituacaoValorID == situacaoGuia);
        public IEnumerable<Guia> GuiasAtivas => Guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO);

        internal IEnumerable<Guia> GuiasAtivasPorParcela(int numeroParcela) => GuiasAtivas.Where(_=>_.NumeroParcela == numeroParcela);


        internal bool EstaValidoParaPagamento() 
        {
            return SituacaoValorID == ESituacaoBoleto.PENDENTE && !EstaVencido();
        }

        internal IEnumerable<int> ObterNumerosDeParcelas() 
        {
            return GuiasAtivas.Select(x => x.NumeroParcela).Distinct();
        }



        public ESituacaoTituloMovimento ObterSituacaoMovimentoDeAcordoComSituacaoBoleto()
        {
            switch (SituacaoValorID)
            {
                case ESituacaoBoleto.BAIXADO_AUTOMÁTICO:
                    return ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO;
                case ESituacaoBoleto.BAIXADO_MANUAL:
                    return ESituacaoTituloMovimento.BAIXADO_MANUAL;
                case ESituacaoBoleto.BAIXADO_PELO_CONFEA:
                    return ESituacaoTituloMovimento.BAIXADO_PELO_CONFEA;
                case ESituacaoBoleto.BAIXADO_POR_SOLICITAÇÃO:
                    return ESituacaoTituloMovimento.BAIXADO_POR_SOLICITAÇÃO;
                case ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE:
                    return ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE;
            }

            return 0;
        }

        public decimal ObterValorPorParcela(int parcela) 
        {
            return GuiasAtivasPorParcela(parcela).Sum(x => x.ObterValorDevido());
        }

        public decimal? ObterValorPagoPorParcela(ESituacaoTituloMovimento situacao, int parcela)
        {
            var guias = GuiasAtivasPorParcela(parcela).Where(guia => guia.ObterValorPago(situacao).HasValue).ToList();
            return !guias.Any() ? null : guias.Sum(guia => guia.ObterValorPago(situacao));
        }

        public decimal? ObterValorPago(ESituacaoTituloMovimento situacao)
        {
            var guias = GuiasComSituacao(ESituacaoGuia.ATIVO).Where(guia => guia.ObterValorPago(situacao).HasValue).ToList();
            return !guias.Any() ? null : guias.Sum(guia => guia.ObterValorPago(situacao));
        }

        public DateTime? ObterDataPagamento(ESituacaoTituloMovimento situacao)
        {
            var guias = GuiasComSituacao(ESituacaoGuia.ATIVO).Where(guia => guia.ObterDataPagamento(situacao).HasValue).ToList();
            return !guias.Any() ? null : guias.Max(guia => guia.ObterDataPagamento(situacao));
        }

        public Usuario ObterUsuarioCadastro()
        {
            return Guias.LastOrDefault()?.UsuarioCadastro;
        }

        public int ObterNumeroDaParcela()
        {
            return GuiasAtivas.Max(x => x.NumeroParcela);
        }

        public bool PodeGerarBoletoResidual()
        {
            var pode = !BloqueiaImpressaoManutencao
                    && Guias.Any(x => x.SaldoGuia > 0 && x.Titulo.SituacaoValorID == ESituacaoTitulo.ATIVO)
                    && SituacaoValorID == ESituacaoBoleto.PENDENTE && Guias.Any(g => g.Movimentos.Any(tm => tm.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO))
                    && EhValido;

            if (!pode) return false;

            if (!Guias.First().Titulo.TituloEhDeAnuidade()) return true;

            CopiarMensagensEstadoDoObjeto();

            VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValida();
            if (EhValido) return true;

            ReverterMensagensEstadoDoObjeto();

            return false;
        }

        public bool PodeCancelarBoletoResidual()
        {
            return Guias.Any(x => x.SaldoGuia > 0)
                   && SituacaoValorID == ESituacaoBoleto.PENDENTE
                   && Guias.Any(g => g.Movimentos.All(tm => tm.SituacaoValorID != ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO))
                   && DataVencimento < Today && BoletoOrigemResidualID.HasValue;
        }

        public bool PermiteImpressaoBoleto()
        {
            if (BloqueiaImpressaoManutencao || DataVencimento < Now.Date || !EhValido) return false;

            // sem saldo
            //if (!Guias.Any(g => g.Titulo.Saldo > 0) && !Guias.Any(g => g.SaldoGuia > 0)) return false;

            if (SituacaoValorID != ESituacaoBoleto.PENDENTE) return false;

            if (Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.CANCELADO || g.SituacaoValorID == ESituacaoGuia.SUBSTITUIDO)) return false;

            if (Guias.Any(g => g.Titulo.SituacaoValorID == ESituacaoTitulo.CANCELADO || g.Titulo.SituacaoValorID == ESituacaoTitulo.SUBSTITUÍDO)) return false;


            CopiarMensagensEstadoDoObjeto();

            VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValida();
            if (EhValido) return true;

            ReverterMensagensEstadoDoObjeto();

            return false;
        }

        public bool PodeCancelar()
        {
            //////////////////////////////////////////////////////////////////////////////////////////
            // está na mesma sequencia do BoletoManualBusiness "private bool PodeCancelar(Boleto b)"
            //////////////////////////////////////////////////////////////////////////////////////////

            if (!GeradoManual) return false;

            if (!PermiteCancelar) return false;

            if (SituacaoValorID == ESituacaoBoleto.CANCELADO) return false;

            if (SituacaoValorID == ESituacaoBoleto.SUBSTITUÍDO) return false;

            if (new[] { ESituacaoBoleto.BAIXADO_AUTOMÁTICO, ESituacaoBoleto.BAIXADO_MANUAL, ESituacaoBoleto.BAIXADO_PELO_CONFEA, ESituacaoBoleto.BAIXADO_POR_SOLICITAÇÃO }.Contains(SituacaoValorID))
                return false;

            if (Guias.Any(g => new[] { ESituacaoGuia.CANCELADO, ESituacaoGuia.SUBSTITUIDO }.Contains(g.SituacaoValorID))) return false;

            if (Guias.Any(g => new[] { ESituacaoTitulo.CANCELADO, ESituacaoTitulo.SUBSTITUÍDO }.Contains(g.Titulo.SituacaoValorID))) return false;

            return true;
        }

        public bool EstaVencido()
        {
            return DataVencimento < Today;
        }

        public bool EhResidualDeParcelamento()
        {
            return GuiasAtivas.Select(x => x.NumeroParcela).Distinct().Count() > 1;
        }

        public void Cancelar(int usuarioID)
        {
            if (SituacaoValorID != ESituacaoBoleto.PENDENTE) return;
            SituacaoValorID = ESituacaoBoleto.CANCELADO;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
            AdicionarHistorico(new BoletoHistorico(ESituacaoBoleto.CANCELADO, usuarioID));
        }

        internal void BloquearImpressaoNaManutencao(int usuarioID)
        {
            BloqueiaImpressaoManutencao = true;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        internal void BloquearSegundaViaNaManutencao(int usuarioID)
        {
            BloqueiaSegundaViaManutencao = true;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        public void ValidarGeracaoBoleto()
        {
            PagadorPessoa.VerificaSePossuiEnderecoDeCorrespondencia();
            if (!PagadorPessoa.EhValido)
            {
                AdicionarQuebrasDeRegra(PagadorPessoa.ObterMensagens());
                return;
            }

            ValorDoBoletoEhIgualAoValorDasGuias();

            VerificaSeTodasAsGuiasPertencemAoMesmoGrupoDeParticionamento();

            if (Valor < 0.10m)
                AdicionarQuebraDeRegra($"O boleto não foi gerado pois valor de {Valor:C} é inferior a Zero reais!");

            if (Guias.Any(g => g.SituacaoValorID != ESituacaoGuia.ATIVO))
                AdicionarQuebraDeRegra("Não é permitido gerar boleto para guia com a situação diferente de ativa!");
        }

        internal void VerificaSeTodasAsGuiasPertencemAoMesmoGrupoDeParticionamento()
        {
            if(Guias.All(t=>t.NaturezaFinanceira.GrupoParticionamentoID == Guias.First().NaturezaFinanceira.GrupoParticionamentoID)) return;

            AdicionarQuebraDeRegra("Não é permitido gerar boleto com grupos de particionamento diferentes!");

        }

        internal void VerificaSeEstaComSituacao(ESituacaoBoleto situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O boleto {NossoNumero} não está {situacaoValorID.Descricao()}");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoBoleto[] situacoes)
        {
            if (situacoes.Contains(SituacaoValorID)) return;

            AdicionarQuebraDeRegra($"O Boleto {NossoNumero} não está com a situação {string.Join(" ou ", situacoes.Select(s => s.Descricao()))}!");
        }

        internal void ValorDoBoletoEhIgualAoValorDasGuias()
        {
            VerificaSeSomatorioDasGuiasCorrespondeAoValorDoBoleto(GuiasAtivas.ToList());
        }

        public void ConfiguraNossoNumero(string sequencia)
        {
            if (!string.IsNullOrEmpty(NossoNumero)) return;

            if (BeneficiarioContaBancaria.Banco.EBanco == EBanco.CAIXA_ECONOMICA_FEDERAL)
            {
                FormataNossoNumeroCaixa(sequencia);
            }
            else if (BeneficiarioContaBancaria.Banco.EBanco == EBanco.BANCO_DO_BRASIL_S__________A__________)
            {
                NossoNumero = $"000{Convenio.Codigo}{sequencia.PadLeft(10, '0')}";
            }
        }

        private void FormataNossoNumeroCaixa(string sequencia)
        {
            NossoNumero = string.Empty;

            if (CarteiraCobrancaValorID == ECarteiraCobranca.RG)
                NossoNumero = "1";
            else if (CarteiraCobrancaValorID == ECarteiraCobranca.SR)
                NossoNumero = "2";

            //Emissão do boleto(4 - Beneficiário)
            NossoNumero += '4';

            //NNNNNNNNNNNNNNN Nosso Número(15 posições livres do Beneficiário)
            NossoNumero += sequencia.PadLeft(15, '0');

            //calcula o dígito
            NossoNumero += Funcoes.DigitoModulo11(Convert.ToInt64(NossoNumero));
        }

        public bool TodosEstaoComASituacao(ESituacaoBoleto situacaoBoleto, IEnumerable<Boleto> boletos)
        {
            return boletos.All(b => b.SituacaoValorID == situacaoBoleto);
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public bool ExisteBoletoComAMesmaDataDeVencimento(IEnumerable<Boleto> boletos)
        {
            return boletos.GroupBy(b => b.DataVencimento).Any(b => b.Count() != 1);
        }

        internal void VerificaSeExisteBoletoComAMesmaDataDeVencimento(IEnumerable<Boleto> boletos)
        {
            if (!ExisteBoletoComAMesmaDataDeVencimento(boletos)) return;

            AdicionarQuebraDeRegra("Os boletos não podem conter a mesma data de vencimento!");
        }

        internal bool VerificaSeExisteLogNossoNumeroJaCadastrado()
        {
            return LogsTransmissao != null && LogsTransmissao.Any(x => x.MensagemRetorno.Contains("NOSSO NUMERO JA CADASTRADO") && x.CodigoErroTransmissaoBoletoCaixa == ECodigoTransmissaoBoletoCaixa.Registro_Não_Efetuado_Informações_Inválidas.ToInt32() || x.MensagemRetorno.Contains("4432632.1 - Titulo ja incluido"));
        }

        internal void AtribuirSituacao(ESituacaoBoleto situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
            AdicionarHistorico(new BoletoHistorico(situacaoValorID, usuarioID));
        }

        internal void AdicionarHistorico(BoletoHistorico historico)
        {
            if (historico.EstadoValido())
                Historicos.Add(historico);
            else
                AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }

        internal void VerificaSePodeSerVinculadoAConfissaoDivida(ProcessoAutoInfracao processoAutoInfracao, int numeroParcela)
        {
            if (PagadorPessoa.PessoaID != processoAutoInfracao.ObterAutuado().PessoaID)
            {
                AdicionarQuebraDeRegra($"O nosso número {NossoNumero} da parcela {numeroParcela} não pertence ao autuado com o CPF/CNPJ {processoAutoInfracao.ObterAutuado().CpfCnpj.RemoveMascara().FormatarIeCpfCnpj()}!");
                return;
            }

            var tipoCriterioCobrancaID = Guias.First().Titulo.TipoCriterioCobrancaID;
            var ehPessoaFisica = processoAutoInfracao.ObterAutuado().Pessoa is PessoaFisica;
            bool criterioEhIgual;
            switch (processoAutoInfracao.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).Last().SituacaoPenalidadeValorID)
            {
                case ESituacaoPenalidade.Grau_máximo:
                    criterioEhIgual = ehPessoaFisica ?
                        tipoCriterioCobrancaID == (int?)processoAutoInfracao.IrregularidadeFiscalizada.Penalidade.TipoCriterioCobrancaMaximoPessoaFisicaID :
                        tipoCriterioCobrancaID == (int?)processoAutoInfracao.IrregularidadeFiscalizada.Penalidade.TipoCriterioCobrancaMaximoPessoaJuridicaID;

                    if (!criterioEhIgual)
                        AdicionarQuebraDeRegra($"O Tipo do Critério de Cobrança '{((ETipoCriterioCobranca)tipoCriterioCobrancaID).Descricao()}' do boleto não corresponde ao Tipo do Critério de Cobrança em grau máximo '{(ehPessoaFisica ? processoAutoInfracao.IrregularidadeFiscalizada.Penalidade.TipoCriterioCobrancaMaximoPessoaFisicaID.Descricao() : processoAutoInfracao.IrregularidadeFiscalizada.Penalidade.TipoCriterioCobrancaMaximoPessoaJuridicaID.Descricao())}' da penalidade do Auto de Infração!");
                    break;
                case ESituacaoPenalidade.Manter_em_grau_mínimo:
                    criterioEhIgual = ehPessoaFisica ?
                        tipoCriterioCobrancaID == (int?)processoAutoInfracao.IrregularidadeFiscalizada.Penalidade.TipoCriterioCobrancaMinimoPessoaFisicaID :
                        tipoCriterioCobrancaID == (int?)processoAutoInfracao.IrregularidadeFiscalizada.Penalidade.TipoCriterioCobrancaMinimoPessoaJuridicaID;

                    if (!criterioEhIgual)
                        AdicionarQuebraDeRegra($"O Tipo do Critério de Cobrança '{((ETipoCriterioCobranca)tipoCriterioCobrancaID).Descricao()}' do boleto não corresponde ao Tipo do Critério de Cobrança em grau mínimo '{(ehPessoaFisica ? processoAutoInfracao.IrregularidadeFiscalizada.Penalidade.TipoCriterioCobrancaMinimoPessoaFisicaID.Descricao() : processoAutoInfracao.IrregularidadeFiscalizada.Penalidade.TipoCriterioCobrancaMinimoPessoaJuridicaID.Descricao())}' da penalidade do Auto de Infração!");
                    break;
                default:
                    AdicionarQuebraDeRegra($"O boleto não pode ser vinculado, pois o julgamento não está em {ESituacaoPenalidade.Grau_máximo.Descricao()} ou {ESituacaoPenalidade.Manter_em_grau_mínimo.Descricao()}!");
                    break;
            }
        }

        internal void VerificaSePodeSerImpresso()
        {
            if (DataVencimento < Today)
            {
                AdicionarQuebraDeRegra("O boleto está vencido!");
                return;
            }

            if (!new[] { ESituacaoBoleto.PENDENTE, ESituacaoBoleto.BAIXADO_MANUAL }.Contains(SituacaoValorID))
                AdicionarQuebraDeRegra($"O boleto {NossoNumero} está com a situação {SituacaoValorID.Descricao()}, só é permitido imprimir boletos com a situação pendente ou baixado manual!");
        }

        internal void VerificaSeEhDeParcelamento()
        {
            if (Guias.First().Titulo.EhParcelamento) return;

            AdicionarQuebraDeRegra($"O boleto {NossoNumero} não é de parcelamento!");
        }

        public List<Boleto> ObterBoletosParcela()
        {
            return Guias.First().Titulo.GuiasAtivas.GroupBy(g => g.NumeroParcela).Select(g => g.First().Boleto).ToList();
        }

        internal void VerificaSePertenceAoPagadorComOCpfCnpj(string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();
            if (PagadorPessoa.CpfCnpj == cpfCnpj) return;

            AdicionarQuebraDeRegra($"O boleto {NossoNumero} não pertence ao pagador com o CPF/CNPJ {cpfCnpj.FormatarIeCpfCnpj()}!");
        }

        public void VerificaSePossuiTipoCriterio(ETipoCriterioCobranca tipoCriterioCobranca)
        {
            if (GuiasComSituacao(ESituacaoGuia.ATIVO).Any(x => x.CriterioCobranca.TipoCriterioCobrancaID == (int)tipoCriterioCobranca)) return;

            AdicionarQuebraDeRegra($"O boleto não possuí o tipo critério {tipoCriterioCobranca.Descricao()}!");
        }

        internal void VerificaSeNaoEstaCanceladoOuSubstituido()
        {
            if (!new[] { ESituacaoBoleto.CANCELADO, ESituacaoBoleto.SUBSTITUÍDO }.Contains(SituacaoValorID)) return;

            AdicionarQuebraDeRegra($"O boleto {NossoNumero} está {SituacaoValorID.Descricao()}!");
        }

        internal DateTime ObterDataVencimentoGuiaAtiva()
        {
            return GuiasComSituacao(ESituacaoGuia.ATIVO).FirstOrDefault()?.DataVencimento ?? MinValue;
        }

        internal int ObterPrincipalCriterioCobrancaID()
        {
            return GuiasComSituacao(ESituacaoGuia.ATIVO).FirstOrDefault(x => x.EhGuiaPrincipal)?.CriterioCobrancaID ?? 0;
        }

        private void AdicionarGuia(Guia guia, int usurioID)
        {
            guia.AtribuirBoleto(this, usurioID);
            Guias.Add(guia);
        }

        internal void AdicionarGuias(List<Guia> guias, int usuarioID)
        {
            VerificaSeSomatorioDasGuiasCorrespondeAoValorDoBoleto(guias);
            if (!EhValido) return;

            foreach (var guia in guias)
                AdicionarGuia(guia, usuarioID);
        }

        private void VerificaSeSomatorioDasGuiasCorrespondeAoValorDoBoleto(List<Guia> guias)
        {
            if (Valor != guias.Sum(x => x.ObterValorDevido()))
                AdicionarQuebraDeRegra($"O Somatório das guias {guias.Sum(x => x.ValorMenosDesconto())} não corresponde ao valor total {Valor} do Boleto!");
        }


        public string ObterMensagemBoletoParaGerarTituloFinanceiroRecuperacaoCredito(RecuperacaoCredito recuperacaoCredito)
        {
            var msg = string.Empty;
            switch (recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID)
            {
                case ETipoDividaRecuperacaoCredito.Anuidade:
                    msg = $" das anuidades de {string.Join(",", recuperacaoCredito.AnuidadesAtivas.Select(a => a.ObterAno()).Distinct().OrderBy(a => a))}.<br>";
                    break;
                case ETipoDividaRecuperacaoCredito.Dívida_Ativa:
                    msg = recuperacaoCredito.DividasAtivasValidas.Count() > 1 ?
                        $" dos processos {string.Join(string.Empty, recuperacaoCredito.DividasAtivasValidas.Select(a => a.ObterMensagemBoletoParaGerarTituloFinanceiro()))}" :
                        $" do processo {recuperacaoCredito.DividasAtivasValidas.First().ObterMensagemBoletoParaGerarTituloFinanceiro()}";
                    break;
                case ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração:
                    msg = $" do processo {recuperacaoCredito.ProcessoAINumero} do ano de {recuperacaoCredito.ProcessoAIAno.IntNullToStr()}.<br>";
                    break;
            }

            if (!string.IsNullOrWhiteSpace(recuperacaoCredito.NumeroTermo)) msg += $" do termo de confissão {recuperacaoCredito.NumeroTermo}.<br>";

            return $"{msg}";
        }

        public bool PodeExibirNumeroDaARTNaManutencao()
        {
            return Guias.Any(g => g.Titulo.Arts.Any()) && new[] { ESituacaoBoleto.BAIXADO_AUTOMÁTICO, ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE, ESituacaoBoleto.BAIXADO_MANUAL }.Contains(SituacaoValorID);
        }

        internal void VerificaSeUsuarioPodeImprimirOuGerarSegundaViaBoleto(UsuarioLogado usuarioLogado)
        {
            if (usuarioLogado.EhFuncionarioDoCrea
                || PagadorPessoaID == usuarioLogado.PessoaID
                || PessoaCorresponsavelID == usuarioLogado.PessoaID
                || PagadorPessoa is PessoaJuridica pessoaJuridica && pessoaJuridica.GrupoAcessos.Any(grupoAcesso => grupoAcesso.SituacaoID == ESituacao.ATIVO && grupoAcesso.GrupoAcessoPerfils.Any(grupoAcessoPerfil => grupoAcessoPerfil.SituacaoValorID == ESituacao.ATIVO && grupoAcessoPerfil.UsuarioGrupoAcessoPerfils.Any(usuarioGrupoAcessoPerfil => usuarioGrupoAcessoPerfil.SituacaoID == ESituacao.ATIVO && usuarioGrupoAcessoPerfil.UsuarioID == usuarioLogado.UsuarioID)))) return;

            AdicionarQuebraDeRegra($"O boleto com o nosso número {NossoNumeroImpressao} não pertence ao usuário {usuarioLogado.Nome}!");
        }

        internal bool EstaBaixadoAutomaticoOuPorRetornoOnline()
        {
            return new[] { ESituacaoBoleto.BAIXADO_AUTOMÁTICO, ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE }.Contains(SituacaoValorID);
        }

        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}