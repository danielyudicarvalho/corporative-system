namespace Domain.Logic.Entities.Financeiro
{
    using Anuidade;
    using Architecture;
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Anuidade;
    using ConstantTypes.Financeiro;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class Guia : BaseEntity
    {
        public Guia() { }

        public Guia(int usuarioID, decimal valor, int exercicio, int naturezaFinanceiraID, int creditoPlanoContasContabilID, int debitoPlanoContasContabilID, int criterioCobrancaID, DateTime dataVencimento, int numeroParcela, EFormaPagamento formaPagamento, decimal? valorDesconto = null)
        {
            ConfigurarGuiaPorConstrutor(usuarioID, valor, exercicio, naturezaFinanceiraID, creditoPlanoContasContabilID, debitoPlanoContasContabilID, criterioCobrancaID, dataVencimento, numeroParcela, formaPagamento, valorDesconto);
        }

        public Guia(int usuarioID, decimal valor, int exercicio, CriterioCobranca criterioCobranca, NaturezaFinanceira naturezaFinanceira, DateTime dataVencimento, int numeroParcela, EFormaPagamento formaPagamento)
        {
            ConfigurarGuiaPorConstrutor(usuarioID, valor, exercicio, naturezaFinanceira.NaturezaFinanceiraID, naturezaFinanceira.CreditoPlanoContasContabilID, naturezaFinanceira.DebitoPlanoContasContabilID, criterioCobranca.CriterioCobrancaID, dataVencimento, numeroParcela, formaPagamento, null);
            NaturezaFinanceira = naturezaFinanceira;
            CreditoPlanoContasContabil = naturezaFinanceira.CreditoPlanoContasContabil;
            DebitoPlanoContasContabil = naturezaFinanceira.DebitoPlanoContasContabil;
            CriterioCobranca = criterioCobranca;
        }

        public Guia(int usuarioID, decimal valor, int exercicio, CriterioCobranca criterioCobranca, NaturezaFinanceira naturezaFinanceira, AcrescimoDecrescimo acrescimoDecrescimo, DateTime dataVencimento, int numeroParcela, EFormaPagamento formaPagamento)
        {
            ConfigurarGuiaPorConstrutor(usuarioID, valor, exercicio, naturezaFinanceira.NaturezaFinanceiraID, naturezaFinanceira.CreditoPlanoContasContabilID, naturezaFinanceira.DebitoPlanoContasContabilID, criterioCobranca.CriterioCobrancaID, dataVencimento, numeroParcela, formaPagamento, null);
            NaturezaFinanceira = naturezaFinanceira;
            CreditoPlanoContasContabil = naturezaFinanceira.CreditoPlanoContasContabil;
            DebitoPlanoContasContabil = naturezaFinanceira.DebitoPlanoContasContabil;
            CriterioCobranca = criterioCobranca;
            AcrescimoDecrescimoID = acrescimoDecrescimo.AcrescimoDecrescimoID;
            AcrescimoDecrescimo = acrescimoDecrescimo;
        }

        public Guia(int usuarioID, decimal valor, decimal valorDesconto, int exercicio, CriterioCobranca criterioCobranca, NaturezaFinanceira naturezaFinanceira, AcrescimoDecrescimo acrescimoDecrescimo, DateTime dataVencimento, int numeroParcela, EFormaPagamento formaPagamento)
        {
            ConfigurarGuiaPorConstrutor(usuarioID, valor, exercicio, naturezaFinanceira.NaturezaFinanceiraID, naturezaFinanceira.CreditoPlanoContasContabilID, naturezaFinanceira.DebitoPlanoContasContabilID, criterioCobranca.CriterioCobrancaID, dataVencimento, numeroParcela, formaPagamento, null);
            ValorDesconto = valorDesconto;
            NaturezaFinanceira = naturezaFinanceira;
            CreditoPlanoContasContabil = naturezaFinanceira.CreditoPlanoContasContabil;
            DebitoPlanoContasContabil = naturezaFinanceira.DebitoPlanoContasContabil;
            CriterioCobranca = criterioCobranca;
            AcrescimoDecrescimoID = acrescimoDecrescimo.AcrescimoDecrescimoID;
            AcrescimoDecrescimo = acrescimoDecrescimo;
        }

        public Guia(int usuarioID, decimal valor, int exercicio, CriterioCobranca criterioCobranca, NaturezaFinanceira naturezaFinanceira, AcrescimoDecrescimo acrescimoDecrescimo, string descricao, DateTime dataVencimento, int numeroParcela, EFormaPagamento formaPagamento)
        {
            ConfigurarGuiaPorConstrutor(usuarioID, valor, exercicio, naturezaFinanceira.NaturezaFinanceiraID, naturezaFinanceira.CreditoPlanoContasContabilID, naturezaFinanceira.DebitoPlanoContasContabilID, criterioCobranca.CriterioCobrancaID, dataVencimento, numeroParcela, formaPagamento, null);
            NaturezaFinanceira = naturezaFinanceira;
            CreditoPlanoContasContabil = naturezaFinanceira.CreditoPlanoContasContabil;
            DebitoPlanoContasContabil = naturezaFinanceira.DebitoPlanoContasContabil;
            CriterioCobranca = criterioCobranca;
            AcrescimoDecrescimoID = acrescimoDecrescimo.AcrescimoDecrescimoID;
            AcrescimoDecrescimo = acrescimoDecrescimo;
            Descricao = descricao;
        }

        public int GuiaID { get; set; }
        public int CriterioCobrancaID { get; set; }
        public int TituloID { get; set; }
        public decimal Valor { get; set; }
        public decimal? ValorDesconto { get; set; }
        public decimal? ValorMulta { get; set; }
        public decimal? ValorJuros { get; set; }
        public int NumeroParcela { get; set; }
        public EFormaPagamento FormaPagamentoValorID { get; set; }
        public DateTime DataVencimento { get; set; }
        public int NaturezaFinanceiraID { get; set; }
        public int CreditoPlanoContasContabilID { get; set; }
        public int DebitoPlanoContasContabilID { get; set; }
        public int? BoletoID { get; set; }
        public int? BoletoSubstitutoID { get; set; }
        public int? GuiaSubstituidaID { get; set; }
        public int Exercicio { get; set; }
        public int? AcrescimoDecrescimoID { get; set; }
        public string Descricao { get; set; }
        public ESituacaoGuia SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Titulo Titulo { get; set; }
        public virtual CriterioCobranca CriterioCobranca { get; set; }
        public virtual NaturezaFinanceira NaturezaFinanceira { get; set; }
        public virtual PlanoContasContabil CreditoPlanoContasContabil { get; set; }
        public virtual PlanoContasContabil DebitoPlanoContasContabil { get; set; }
        public virtual Boleto.Boleto Boleto { get; set; }
        public virtual Boleto.Boleto BoletoSubstituto { get; set; }
        public virtual Guia GuiaSubstituida { get; set; }
        public virtual AcrescimoDecrescimo AcrescimoDecrescimo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ICollection<TituloMovimento> Movimentos { get; set; } = new List<TituloMovimento>();
        public virtual ICollection<AnuidadeProfissionalParcela> ParcelasAnuidadeProfissional { get; set; } = new List<AnuidadeProfissionalParcela>();
        public virtual ICollection<AnuidadeEmpresaParcela> ParcelasAnuidadeEmpresa { get; set; } = new List<AnuidadeEmpresaParcela>();
        public virtual ICollection<Guia> GuiasSubstitutas { get; set; } = new List<Guia>();

        public bool PossuiBaixaComSituacao(ESituacaoTituloMovimento situacaoTituloMovimento) => Movimentos.Any(m => m.SituacaoValorID == situacaoTituloMovimento);
        public bool GuiaPodeSerBaixadaManualmente => SituacaoValorID == ESituacaoGuia.ATIVO && (Movimentos.Sum(x => x.Valor) == 0 || (ValorPagoComArquivoDeRetornoComDesconto < Valor && SaldoGuia > 0));
        public decimal SaldoGuia => Valor - Movimentos.Where(t=>t.SituacaoValorID != ESituacaoTituloMovimento.CANCELADO).Sum(x => x.Valor);
        public decimal SaldoPagamentoGuia => Valor - Movimentos.Where(x => !x.TipoBaixaValorID.HasValue && x.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO).Sum(u => u.Valor);
        
        public decimal ValorPagoComArquivoDeRetornoSemDesconto => ValorPagoComArquivoDeRetornoSemDescontoPorSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO);
        public decimal ValorPagoComArquivoDeRetornoSemDescontoPorSituacao (ESituacaoTituloMovimento situacao) => Movimentos.Where(m =>  m.SituacaoValorID == situacao && m.TipoBaixaValorID != ETipoBaixaTitulo.Desconto).Sum(x => x.Valor);
        public decimal ValorPagoComArquivoDeRetornoComDesconto => Movimentos.Where(m => ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO == m.SituacaoValorID).Sum(m => m.Valor);
        public decimal ValorPagoSemDesconto => Movimentos.Where(m => m.TipoBaixaValorID != ETipoBaixaTitulo.Desconto).Sum(x => x.Valor);
        public decimal ValorPagoComDesconto => Movimentos.Sum(m => m.Valor);
        public DateTime? DataPagamentoArquivoDeRetorno => Movimentos.Where(m => ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO == m.SituacaoValorID).OrderBy(x => x.DataPagamento).Select(x => x.DataPagamento).Max();
        public bool EhMultaDeAnuidade => new[] { (int)ENaturezaFinanceira.Multas_sobre_a_Anuidades_PF, (int)ENaturezaFinanceira.Multas_sobre_a_Anuidades_PJ }.Contains(NaturezaFinanceiraID);
        public bool EhINPC => new[] { ETipoCriterioCobranca.INPC_PF, ETipoCriterioCobranca.INPC_PJ }.Contains((ETipoCriterioCobranca)CriterioCobranca.TipoCriterioCobrancaID);
        public bool EhAtualizacaoMonetaria => new[] { ETipoCriterioCobranca.Atualização_Monetária_Sobre_Multas_De_Infrações_PF, ETipoCriterioCobranca.Atualização_Monetária_Sobre_Multas_De_Infrações_PJ }.Contains((ETipoCriterioCobranca)CriterioCobranca.TipoCriterioCobrancaID);
        public bool EhGuiaPrincipal => CriterioCobranca.TipoCriterioCobrancaID == Titulo?.TipoCriterioCobrancaID || CriterioCobranca.AcrescimosDecrescimos.Any();// || !AcrescimoDecrescimoID.HasValue && !EhMultaDeAnuidade && !EhINPC && !EhAtualizacaoMonetaria;
        public bool EhEmolumentoCartorio => new[] { ETipoCriterioCobranca.Dívida_Ativa_Emolumento_Cartório_Pessoa_Física, ETipoCriterioCobranca.Dívida_Ativa_Emolumento_Cartório_Pessoa_Jurídica }.Contains((ETipoCriterioCobranca)CriterioCobranca.TipoCriterioCobrancaID);


        internal bool NaoEhSegundaVia()
        {
            return !EhINPC && (!AcrescimoDecrescimoID.HasValue || !AcrescimoDecrescimo.EhAcrescimo2Via());
        }

        public decimal ValorMenosDesconto()
        {
            return Valor - (ValorDesconto ?? 0);
        }

        public decimal ObterValorDevido()
        {
            return Valor + (ValorMulta ?? 0) + (ValorJuros ?? 0) - (ValorDesconto ?? 0);
        }

        public decimal ObterSaldoDevido()
        {
            return Valor + (ValorMulta ?? 0) + (ValorJuros ?? 0) - (ValorDesconto ?? 0) - ValorPagoSemDesconto;
        }

        public decimal? ObterValorPago(ESituacaoTituloMovimento situacao)
        {
            var movimentos = Movimentos.Where(m => m.SituacaoValorID == situacao && m.TipoBaixaValorID != ETipoBaixaTitulo.Desconto).ToList();
            if (!movimentos.Any()) return null;

            return movimentos.Sum(x => x.Valor);
        }

        public DateTime? ObterDataPagamento(ESituacaoTituloMovimento situacao)
        {
            var movimentos = Movimentos.Where(m => m.SituacaoValorID == situacao && m.DataPagamento.HasValue).ToList();
            if (!movimentos.Any()) return null;

            return movimentos.OrderBy(x => x.DataPagamento ?? MinValue).Select(x => x.DataPagamento.Value).Max();
        }

        internal bool EstaVencida()
        {
            return DataVencimento < Today;
        }

        public bool EstaVencidaSemPagamento()
        {
            return EstaVencida() && SaldoGuia > 0;
        }

        internal bool ValidaCancelamentoOuSubstituicao()
        {
            if (SituacaoValorID != ESituacaoGuia.ATIVO)
            {
                AdicionarMensagem($"Guia está {SituacaoValorID.Descricao()}!", ETipoMensagem.INFORMATIVO);
                return false;
            }

            VerificaSeNaoPossuiBaixaAutomatica();

            return EhValido;
        }

        private void VerificaSeNaoPossuiBaixaAutomatica()
        {
            if (Movimentos != null && Movimentos.Any(m => m.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO))
                AdicionarQuebraDeRegra("Já existe pagamento para esta guia portanto a situação não pode ser alterada!");

        }
        public void Cancelar(int usuarioID)
        {
            if (!ValidaCancelamentoOuSubstituicao()) return;

            SituacaoValorID = ESituacaoGuia.CANCELADO;

           InformarDataUsuarioDeAtualizacao(usuarioID);

            if (BoletoID.HasValue)
                Boleto.Cancelar(usuarioID);
        }

        internal DateTime ObterMaiorDataDeVencimento(IEnumerable<Guia> guias)
        {
            return guias.OrderByDescending(g => g.DataVencimento).First().DataVencimento;
        }

        internal bool EstadoValido(DateTime dataAtual)
        {
            ValidarGuia();

            if (DataVencimento < dataAtual.Date)
                AdicionarQuebraDeRegra("Data de Vencimento inválida!");

            return EhValido;
        }

        public override bool EstadoValido()
        {
            return EstadoValido(Today);
        }

        public bool EstadoValidoSegundaViaGuia()
        {
            ValidarGuia();

            if (DataVencimento >= Today)
                AdicionarQuebraDeRegra("Data de Vencimento inválida!");

            return EhValido;
        }

        private void ValidarGuia()
        {
            if (Exercicio <= 0)
                AdicionarQuebraDeRegra("Informe o exercício!");

            if (NaturezaFinanceiraID == 0)
                AdicionarQuebraDeRegra("Informe a natureza financeira!");

            if (CreditoPlanoContasContabilID == 0)
                AdicionarQuebraDeRegra("Informe a conta contábil de crédito!");

            if (DebitoPlanoContasContabilID == 0)
                AdicionarQuebraDeRegra("Informe a conta contábil de débito!");

            if (NumeroParcela <= 0)
                AdicionarQuebraDeRegra("Informe o número da parcela!");

            if (FormaPagamentoValorID == 0)
                AdicionarQuebraDeRegra("Informe a forma de pagamento!");

            if (Valor <= 0)
                AdicionarQuebraDeRegra("Informe o valor!");

            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (CriterioCobrancaID == 0)
                AdicionarQuebraDeRegra("Informe o critério de cobrança!");

            if (DataVencimento == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Vencimento!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            if (UsuarioCadastroID == 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");
        }

        public bool TodasAsGuiasEstaoComASituacao(ESituacaoGuia situacaoGuia, ICollection<Guia> guias)
        {
            return guias.All(g => g.SituacaoValorID == situacaoGuia);
        }

        public void AtribuirSituacao(ESituacaoGuia situacaoGuia, int usuarioID)
        {
            SituacaoValorID = situacaoGuia;
            InformarDataUsuarioDeAtualizacao(usuarioID);
        }

        internal void AtribuirBoleto(Boleto.Boleto boleto, int usuarioID)
        {
            if(BoletoID.HasValue) return;

            Boleto = boleto;
            InformarDataUsuarioDeAtualizacao(usuarioID);
        }

        internal void Substituir(int usuarioID)
        {
            if(!ValidaCancelamentoOuSubstituicao()) return;

            AtribuirSituacao(ESituacaoGuia.SUBSTITUIDO, usuarioID);

            if (!BoletoID.HasValue || Boleto.SituacaoValorID == ESituacaoBoleto.SUBSTITUÍDO) return;

            Boleto.VerificaSeEstaComSituacao(new []{ESituacaoBoleto.PENDENTE,ESituacaoBoleto.BAIXADO_MANUAL});
            if (!Boleto.EhValido)
            {
                AdicionarQuebrasDeRegra(Boleto.ObterMensagens());
                return;
            }

            Boleto.AtribuirSituacao(ESituacaoBoleto.SUBSTITUÍDO, usuarioID);
        }

        public void Ativar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoGuia.ATIVO) return;

            AtribuirSituacao(ESituacaoGuia.ATIVO, usuarioID);

            if (BoletoID.HasValue && new[] { ESituacaoBoleto.CANCELADO, ESituacaoBoleto.SUBSTITUÍDO }.Contains(Boleto.SituacaoValorID))
                Boleto.SituacaoValorID = ESituacaoBoleto.PENDENTE;
        }

        internal void AtivarGuiaAtivandoTitulo(int usuarioID)
        {
            Ativar(usuarioID);
            Titulo.Ativar(usuarioID);
        }

        internal List<Guia> CriarParcelas(int quantidadeParcelas, DateTime dataVencimentoPrimeiraParcela, int usuarioLogadoID)
        {
            var guias = new List<Guia>();
            var dataVencimento = dataVencimentoPrimeiraParcela;

            for (var numeroParcela = 1; numeroParcela <= quantidadeParcelas; numeroParcela++)
            {
                var novoValor = Valor;
                novoValor = decimal.Round(novoValor / quantidadeParcelas, 2);
                dataVencimento = numeroParcela == 1 ? dataVencimento : dataVencimento.NextMonth().LastDayOfMonth();

                if (numeroParcela > 1 && quantidadeParcelas == numeroParcela) novoValor = decimal.Round(novoValor + (Valor - novoValor * numeroParcela), 2);

                var novaGuia = new Guia(usuarioLogadoID, novoValor, Exercicio, CriterioCobranca, NaturezaFinanceira, dataVencimento, numeroParcela, FormaPagamentoValorID)
                {
                    Descricao = Descricao,
                    AcrescimoDecrescimoID = AcrescimoDecrescimoID,
                    AcrescimoDecrescimo = AcrescimoDecrescimo
                };
                guias.Add(novaGuia);
            }

            return guias;
        }

        public Guia ObterPrimeiraGuiaSubstituida(Guia guia)
        {
            if (!guia.GuiaSubstituidaID.HasValue || guia.GuiaSubstituida == null) return guia;

            return ObterPrimeiraGuiaSubstituida(guia.GuiaSubstituida);
        }

        public Guia Clonar(int usuarioID)
        {
            var guia = new Guia
            {
                GuiaSubstituida = this,
                GuiaSubstituidaID = GuiaID,
                Titulo = Titulo,
                TituloID = TituloID,
                CreditoPlanoContasContabil = CreditoPlanoContasContabil,
                CreditoPlanoContasContabilID = CreditoPlanoContasContabilID,
                CriterioCobranca = CriterioCobranca,
                CriterioCobrancaID = CriterioCobrancaID,
                Valor = Valor,
                ValorDesconto = ValorDesconto,
                ValorJuros = ValorJuros,
                ValorMulta = ValorMulta,
                DebitoPlanoContasContabil = DebitoPlanoContasContabil,
                DebitoPlanoContasContabilID = DebitoPlanoContasContabilID,
                DataVencimento = DataVencimento,
                FormaPagamentoValorID = FormaPagamentoValorID,
                NaturezaFinanceira = NaturezaFinanceira,
                NaturezaFinanceiraID = NaturezaFinanceiraID,
                NumeroParcela = NumeroParcela,
                DataCadastro = Now,
                SituacaoValorID = ESituacaoGuia.ATIVO,
                UsuarioCadastroID = usuarioID,
                Exercicio = Exercicio,
                AcrescimoDecrescimoID = AcrescimoDecrescimoID,
                Descricao = Descricao
            };

            return guia;
        }

        internal Guia GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto50PorCentoQuandoHouver(CriterioCobranca criterioAtual, NaturezaFinanceira naturezaFinanceira, EmpresaSistema empresaSistema, int exercicio, decimal valorAnuidade, DateTime dataVencimento, int numeroParcela, int usuarioID)
        {
            Guia guia;
            if (empresaSistema.TemDesconto50PorCento && criterioAtual.ExisteAcrescimosDecrescimosPorTipo(EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS))
            {
                var acrescimoDecrescimo = criterioAtual.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS);
                guia = new Guia(usuarioID, valorAnuidade, exercicio, criterioAtual, naturezaFinanceira, acrescimoDecrescimo, empresaSistema.TipoDesconto50PorCento.Descricao(), dataVencimento, numeroParcela, EFormaPagamento.Boleto_Bancário);
            }
            else
            {
                guia = new Guia(usuarioID, valorAnuidade, exercicio, criterioAtual, naturezaFinanceira, dataVencimento, numeroParcela, EFormaPagamento.Boleto_Bancário);
            }
            return guia;
        }

        internal Guia GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto90PorCentoQuandoHouver(CriterioCobranca criterioAtual, ProfissionalSistema profissionalSistema, int exercicio, decimal valorAnuidade, DateTime dataVencimento, int numeroParcela, DateTime dataInicioOperacao, int usuarioID, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            //recalcular valor para guia unica do exercicio
            Guia guia;

            if (profissionalSistema.TemDescontoPorIdadeOuTempoDeContribuicaoOuDoencaGrave(exercicio) && criterioAtual.ExisteAcrescimosDecrescimosPorTipo(EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave))
            {
                var acrescimoDecrescimo = criterioAtual.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave);
                guia = new Guia(usuarioID, valorAnuidade, exercicio, criterioAtual, criterioAtual.NaturezaFinanceira, acrescimoDecrescimo, profissionalSistema.TipoDataDeDescontoValorID.Descricao(), dataVencimento, numeroParcela, EFormaPagamento.Boleto_Bancário);
            }
            else if (profissionalSistema.TemDescontoPorSerSocioDeEmpresaEireliComAnuidadeQuite(exercicio, dataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual) && criterioAtual.ExisteAcrescimosDecrescimosPorTipo(EAcrescimoDecrescimo.Desconto_empresário_individual))
            {
                var acrescimoDecrescimo = criterioAtual.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto_empresário_individual);
                guia = new Guia(usuarioID, valorAnuidade, exercicio, criterioAtual, criterioAtual.NaturezaFinanceira, acrescimoDecrescimo, ETipoDescontoAnuidade.Empresário_individual.Descricao(), dataVencimento, numeroParcela, EFormaPagamento.Boleto_Bancário);
            }
            else
                guia = new Guia(usuarioID, valorAnuidade, exercicio, criterioAtual, criterioAtual.NaturezaFinanceira, dataVencimento, numeroParcela, EFormaPagamento.Boleto_Bancário);

            return guia;
        }

        internal Guia GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto50Ou90PorCentoQuandoHouver(CriterioCobranca criterioAtual, ProfissionalSistema profissionalSistema, bool ehPrimeiroRegistro, int exercicio, decimal valorAnuidade, DateTime dataVencimento, int numeroParcela, DateTime dataInicioOperacao, int usuarioID, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            //recalcular valor para guia unica do exercicio
            Guia guia;

            if (profissionalSistema.TemDescontoPorIdadeOuTempoDeContribuicaoOuDoencaGrave(exercicio) && criterioAtual.ExisteAcrescimosDecrescimosPorTipo(EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave))
            {
                var acrescimoDecrescimo = criterioAtual.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave);
                guia = new Guia(usuarioID, valorAnuidade, exercicio, criterioAtual, criterioAtual.NaturezaFinanceira, acrescimoDecrescimo, profissionalSistema.TipoDataDeDescontoValorID.Descricao(), dataVencimento, numeroParcela, EFormaPagamento.Boleto_Bancário);
            }
            else if (profissionalSistema.TemDescontoPorSerSocioDeEmpresaEireliComAnuidadeQuite(exercicio, dataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual) && criterioAtual.ExisteAcrescimosDecrescimosPorTipo(EAcrescimoDecrescimo.Desconto_empresário_individual))
            {
                var acrescimoDecrescimo = criterioAtual.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto_empresário_individual);
                guia = new Guia(usuarioID, valorAnuidade, exercicio, criterioAtual, criterioAtual.NaturezaFinanceira, acrescimoDecrescimo, ETipoDescontoAnuidade.Empresário_individual.Descricao(), dataVencimento, numeroParcela, EFormaPagamento.Boleto_Bancário);
            }
            else if (ehPrimeiroRegistro && profissionalSistema.TeveDescontoPrimeiroRegistro && criterioAtual.ExisteAcrescimosDecrescimosPorTipo(EAcrescimoDecrescimo.Desconto_recém___formado))
            {
                var acrescimoDecrescimo = criterioAtual.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto_recém___formado);
                guia = new Guia(usuarioID, valorAnuidade, exercicio, criterioAtual, criterioAtual.NaturezaFinanceira, acrescimoDecrescimo, EAcrescimoDecrescimo.Desconto_recém___formado.Descricao(), dataVencimento, numeroParcela, EFormaPagamento.Boleto_Bancário);
            }
            else
                guia = new Guia(usuarioID, valorAnuidade, exercicio, criterioAtual, criterioAtual.NaturezaFinanceira, dataVencimento, numeroParcela, EFormaPagamento.Boleto_Bancário);

            return guia;
        }

        private void ConfigurarGuiaPorConstrutor(int usuarioID, decimal valor, int exercicio, int naturezaFinanceiraID, int creditoPlanoContasContabilID, int debitoPlanoContasContabilID, int criterioCobrancaID, DateTime dataVencimento, int numeroParcela, EFormaPagamento formaPagamento, decimal? valorDesconto)
        {
            NaturezaFinanceiraID = naturezaFinanceiraID;
            CreditoPlanoContasContabilID = creditoPlanoContasContabilID;
            DebitoPlanoContasContabilID = debitoPlanoContasContabilID;
            NumeroParcela = numeroParcela;
            FormaPagamentoValorID = formaPagamento;
            Valor = valor;
            ValorDesconto = valorDesconto;
            SituacaoValorID = ESituacaoGuia.ATIVO;
            CriterioCobrancaID = criterioCobrancaID;
            DataVencimento = dataVencimento;
            Exercicio = exercicio;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        internal bool FoiBaixadaComSituacaoComDataCredito(DateTime dataCredito, ESituacaoTituloMovimento situacaoValorID)
        {
            return Movimentos.Any() && Movimentos.Any(m => m.SituacaoValorID == situacaoValorID && m.DataCredito == dataCredito);
        }

        internal bool PossuiMovimentoComTipoBaixaDataCredito(DateTime dataCredito, ETipoBaixaTitulo tipoBaixaTitulo)
        {
            return Movimentos.Any() && Movimentos.Any(m => m.TipoBaixaValorID == tipoBaixaTitulo && m.DataCredito == dataCredito);
        }

        internal decimal ObterValorDescontoPorDataCredito(DateTime dataDeCredito)
        {
            return Movimentos.Where(m => m.TipoBaixaValorID == ETipoBaixaTitulo.Desconto && m.DataCredito == dataDeCredito).Sum(m => m.Valor);
        }
        public decimal ValorParaGeracaoBoleto()
        {
            return Valor + (ValorJuros ?? 0) + (ValorMulta ?? 0) - +(ValorDesconto ?? 0);
        }

        public ETipoDescontoAnuidade? ObterTipoDescontoAnuidade()
        {
            if (Descricao.EhIgual( ETipoDescontoAnuidade.Empresário_individual.Descricao()))
                return ETipoDescontoAnuidade.Empresário_individual;

            if (Descricao.EhIgual( EAcrescimoDecrescimo.Desconto_recém___formado.Descricao()))
                return ETipoDescontoAnuidade.Recém___formado;

            if (Descricao.EhIgual(ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE.Descricao()))
                return ETipoDescontoAnuidade.Portador_de_doença_grave;

            if (Descricao.EhIgual(ETipoDataDeDescontoProfissional.POR_IDADE.Descricao()))
                return ETipoDescontoAnuidade.Por_idade;

            if (Descricao.EhIgual(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO.Descricao()))
                return ETipoDescontoAnuidade.Por_tempo_de_contribuição;

            if (Descricao.EhIgual(ETipoDescontoAnuidade.Por_filial_com_capital_social_informado_na_matriz.Descricao()))
                return ETipoDescontoAnuidade.Por_filial_com_capital_social_informado_na_matriz;

            if (Descricao.EhIgual(ETipoDescontoAnuidade.Por_matriz_com_junta_comercial_fora_do_MS.Descricao()))
                return ETipoDescontoAnuidade.Por_matriz_com_junta_comercial_fora_do_MS;

            return null;
        }

        private void InformarDataUsuarioDeAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}