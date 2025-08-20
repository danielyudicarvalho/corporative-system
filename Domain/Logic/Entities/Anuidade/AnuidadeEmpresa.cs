namespace Domain.Logic.Entities.Anuidade
{
    using Architecture;
    using Autenticacao;
    using Cadastro.PJ.Empresa;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Anuidade;
    using ConstantTypes.Financeiro;
    using DividaAtiva;
    using Financeiro;
    using Financeiro.Boleto;
    using RecuperacaoCredito;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class AnuidadeEmpresa : BaseEntity
    {
        private const int TotalMesesAno = 12;
        private const int TotalCasasDecimais = 2;

        public AnuidadeEmpresa() { }

        public AnuidadeEmpresa(int ano, int empresaSistemaID, int faixaCriterioCobrancaID, ETipoAnuidade tipoAnuidadeValorID, List<AnuidadeEmpresaParcela> parcelas, int usuarioID)
        {
            parcelas.ForEach(AdicionarParcela);

            Ano = ano;
            EmpresaSistemaID = empresaSistemaID;
            FaixaCriterioCobrancaID = faixaCriterioCobrancaID;
            TipoAnuidadeValorID = tipoAnuidadeValorID;
            TotalParcelas = parcelas.Count;
            InformarSituacaoDataUsuarioCadastro(usuarioID);
        }

        public AnuidadeEmpresa(RecuperacaoCreditoAnuidade recuperacaoCreditoAnuidade, int usuarioID)
        {
            TituloID = recuperacaoCreditoAnuidade.RecuperacaoCredito.TituloID ?? 0;
            EmpresaSistemaID = recuperacaoCreditoAnuidade.RecuperacaoCredito.PessoaID;
            Ano = recuperacaoCreditoAnuidade.ObterAno();
            FaixaCriterioCobrancaID = recuperacaoCreditoAnuidade.AnuidadeEmpresa.FaixaCriterioCobrancaID;
            TipoAnuidadeValorID = recuperacaoCreditoAnuidade.ObterTipoAnuidadeValorID();
            InformarSituacaoDataUsuarioCadastro(usuarioID);
            GerarParcelas(recuperacaoCreditoAnuidade.RecuperacaoCredito.Titulo);
            ConfiguraBaixaAutomaticaDasParcelas(usuarioID);
            AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(usuarioID);
        }

        public AnuidadeEmpresa(DividaAtivaAnuidade dividaAtivaAnuidade, int usuarioID)
        {
            TituloID = dividaAtivaAnuidade.DividaAtiva.ObterUltimoPagamentoAtivo().Pagamento.TituloID ?? 0;
            EmpresaSistemaID = dividaAtivaAnuidade.AnuidadeEmpresa.EmpresaSistema.PessoaID;
            Ano = dividaAtivaAnuidade.Exercicio;
            FaixaCriterioCobrancaID = dividaAtivaAnuidade.AnuidadeEmpresa.FaixaCriterioCobrancaID;
            TipoAnuidadeValorID = dividaAtivaAnuidade.AnuidadeEmpresa.TipoAnuidadeValorID;
            InformarSituacaoDataUsuarioCadastro(usuarioID);
            GerarParcelas(dividaAtivaAnuidade.DividaAtiva.ObterUltimoPagamentoAtivo().Pagamento.Titulo);
            ConfiguraBaixaAutomaticaDasParcelas(usuarioID);
            AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(usuarioID);
        }

        internal AnuidadeEmpresa(int ano, int faixaCriterioCobrancaID, ETipoAnuidade tipoAnuidadeValorID, Titulo titulo, int usuarioID)
        {
            Ano = ano;
            Titulo = titulo;
            TipoDescontoValorID = titulo.GuiasAtivas.FirstOrDefault(g => g.Descricao != null)?.ObterTipoDescontoAnuidade();
            EmpresaSistemaID = titulo.PessoaID;
            FaixaCriterioCobrancaID = faixaCriterioCobrancaID;
            TipoAnuidadeValorID = tipoAnuidadeValorID;
            TotalParcelas = titulo.TotalParcelas;
            GerarParcelas(titulo);
            InformarSituacaoDataUsuarioCadastro(usuarioID);
        }

        public int AnuidadeEmpresaID { get; set; }
        public int EmpresaSistemaID { get; set; }
        public int Ano { get; set; }
        public DateTime? DataPagamento { get; set; }
        public int FaixaCriterioCobrancaID { get; set; }
        public bool EhParcelamento { get; set; }
        public int TotalParcelas { get; set; }
        public int? TotalParcelasPagas { get; set; }
        public int TituloID { get; set; }
        public ETipoDescontoAnuidade? TipoDescontoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public ETipoAnuidade TipoAnuidadeValorID { get; set; }
        public ESituacaoAnuidade SituacaoValorID { get; set; }
        public int? QuantidadeDuodecimo { get; set; }
        public DateTime? DataSolicitacao { get; set; }

        public virtual EmpresaSistema EmpresaSistema { get; set; }
        public virtual FaixaCriterioCobranca FaixaCriterioCobranca { get; set; }
        public virtual Titulo Titulo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<AnuidadeEmpresaParcela> Parcelas { get; set; } = new List<AnuidadeEmpresaParcela>();
        public virtual ICollection<DividaAtivaAnuidade> DividasAtiva { get; set; } = new List<DividaAtivaAnuidade>();
        public virtual ICollection<RecuperacaoCreditoAnuidade> RecuperacoesCredito { get; set; } = new List<RecuperacaoCreditoAnuidade>();
        public IEnumerable<DividaAtivaAnuidade> DividasAtivaValidas => DividasAtiva.Where(x => x.SituacaoValorID == ESituacaoDividaAtivaAnuidade.ATIVA);
        public IEnumerable<DividaAtivaAnuidade> DividasAtivaValidasNaoArquivadasOuPrescritas => DividasAtiva.Where(p => p.SituacaoValorID == ESituacaoDividaAtivaAnuidade.ATIVA && !new[] { ESituacaoDividaAtiva.ARQUIVADO, ESituacaoDividaAtiva.PRESCRITO }.Contains(p.DividaAtiva.SituacaoValorID));
        public IEnumerable<AnuidadeEmpresaParcela> ParcelasAtivas => Parcelas.Where(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA);
        public bool ExisteParcelamentoEmAtraso => SituacaoValorID == ESituacaoAnuidade.ATIVA && (!ParcelasAtivas.Any() || ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada));
        public bool ExisteParcelamentoPagoComValorMenor => SituacaoValorID == ESituacaoAnuidade.ATIVA && ParcelasAtivas.Any(p => p.PagouValorMenorQueValorDoBoleto);
        public bool QuitouTodasAsParcelas => ParcelasAtivas.Any() && ParcelasAtivas.All(p => p.DataPagamento.HasValue && p.ValorPago > 0);
        public bool NaoQuitouNenhumaParcela => ParcelasAtivas.Any() && ParcelasAtivas.All(p => !p.ParcelaEstaPaga);
        public bool AnuidadeEmAbertoSemPagamento => SituacaoValorID == ESituacaoAnuidade.ATIVA && (!ParcelasAtivas.Any() || !QuitouTodasAsParcelas);
        public string Origem => ParcelasAtivas.Any(p => string.IsNullOrWhiteSpace(p.NossoNumero)) ? "eCrea" : "Legado";


        public DateTime ObterDataVencimento()
        {
            return new DateTime(Ano, (int)EMes.ABRIL, 1);
        }

        public DateTime ObterDataQuePermiteEnviarParaDivida()
        {
            return new DateTime(Ano + 1, EMes.JANEIRO.ToInt16(), 1);//ObterDataVencimento().AddYears(1);
        }

        public bool ParcelaEstaPaga(int numero)
        {
            return ParcelasAtivas.Any(r => r.NumeroParcela == numero && r.ParcelaEstaPaga);
        }

        internal AnuidadeEmpresaParcela ObterPorParcela(int numero)
        {
            return ParcelasAtivas.LastOrDefault(r => r.NumeroParcela == numero);
        }

        public bool NaoPermiteQueParcelamentoUltrapasseOExercicio()
        {
            return new[]
            {
                ETipoAnuidade.Proporcional_de_Reabilitação, ETipoAnuidade.Primeira_Anuidade, ETipoAnuidade.Complementar}.Contains(TipoAnuidadeValorID);
        }

        internal bool EhDoTipo(ETipoAnuidade tipo)
        {
            return TipoAnuidadeValorID == tipo;
        }

        public bool PermitePrescrever()
        {

            return SituacaoValorID == ESituacaoAnuidade.ATIVA && !QuitouTodasAsParcelas &&
                ObterDataVencimento().CalcularPrazoPrescricional() < Today;
        }


        public bool PermiteGerarBoletoPorGuias()
        {
            return Titulo != null
                   && SituacaoValorID == ESituacaoAnuidade.ATIVA
                   && !QuitouTodasAsParcelas
                   && ParcelasAtivas.Any(x => x.PermiteGerarBoletoPorGuias());

        }

        public bool PermiteGerarSegundaViaProporcionalInterrupcao()
        {
            return TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Interrupção
                   && Titulo != null
                   && ParcelasAtivas.Any(x => !x.ParcelaEstaPaga)
                   && (!Titulo.GuiasAtivas.Any() || Titulo.GuiasAtivas.Any(x => x.EstaVencida() && x.SaldoGuia > 0))
                   && !EmpresaSistema.AnuidadesEmpresaValidasQueNaoEstaoNaDivida.Any(x =>
                       x.Ano < Ano && !x.QuitouTodasAsParcelas);
        }

        internal ETipoCriterioCobranca ObtemTipoCriterioDeAcordoComTipoAnuidade()
        {
            return TipoAnuidadeValorID == ETipoAnuidade.Primeira_Anuidade ? ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro
                    : ETipoCriterioCobranca.Anuidade_PJ;
        }

        internal ETipoCriterioCobranca ObtemTipoCriterioRenegociacaoDeAcordoComTipoAnuidade()
        {
            return TipoAnuidadeValorID == ETipoAnuidade.Primeira_Anuidade
                ? ETipoCriterioCobranca.Renegociação_Primeira_Anuidade_PJ
                : ETipoCriterioCobranca.Renegociação_Anuidade_PJ;
        }

        public DateTime? ObterProximaDataVencimento()
        {
            return ParcelasAtivas.Where(x => x.DataPagamento == null).OrderBy(x => x.DataVencimento).FirstOrDefault()?.DataVencimento;
        }

        public ETipoAnuidade ObterTipoAnuidadeValorID(Titulo titulo)
        {
            var tipoAnuidade = ETipoAnuidade.Integral;
            if (!titulo.Solicitacoes.Any()) return tipoAnuidade;

            var servicoAnuidadePessoaFisica = (EServicoAnuidadePessoaJuridica)titulo.Solicitacoes.First().ServicoID;
            if (new[]
            {
                EServicoAnuidadePessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoAnuidadePessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial
            }.Contains(servicoAnuidadePessoaFisica))
            {
                tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;
            }
            else if (EServicoAnuidadePessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica == servicoAnuidadePessoaFisica)
            {
                tipoAnuidade = ETipoAnuidade.Proporcional_de_Interrupção;
            }
            else if (EServicoAnuidadePessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica == servicoAnuidadePessoaFisica)
            {
                tipoAnuidade = ETipoAnuidade.Proporcional_de_Reabilitação;
            }

            return tipoAnuidade;
        }

        internal int QuantidadeDeExerciciosEmAberto(EmpresaSistema empresaSistema)
        {
            return empresaSistema.AnuidadesEmpresaValidas.Count(x => !x.QuitouTodasAsParcelas);
        }

        internal int QuantidadeDeExerciciosEmAbertoDiferenteDoExercicio(EmpresaSistema empresaSistema, int exercicio)
        {
            //return empresaSistema.AnuidadesEmpresaValidas.Count(x => !x.QuitouTodasAsParcelas && x.Ano != exercicio);
            return empresaSistema.AnuidadesEmpresaValidas.Count(x => (x.NaoQuitouNenhumaParcela || x.ExisteParcelamentoEmAtraso) && x.Ano != exercicio);
        }

        internal int QuantidadeDeExerciciosVencidosEmAberto(EmpresaSistema empresaSistema)
        {
            return empresaSistema.AnuidadesEmpresaValidas.Where(a => a.ParcelasAtivas.All(p => p.DataVencimento < Today)).Count(x => !x.QuitouTodasAsParcelas);
        }

        public void VerificaSePossuiAnuidadeDiferenteDeIntegralEEstaQuite(EmpresaSistema empresaSistema)
        {
            if (!empresaSistema.AnuidadesEmpresaValidas.Any(x => x.TipoAnuidadeValorID != ETipoAnuidade.Integral && !x.QuitouTodasAsParcelas) 
                    || empresaSistema.AnuidadesEmpresaValidas.Any(x => x.TipoAnuidadeValorID != ETipoAnuidade.Integral && !x.QuitouTodasAsParcelas && x.ParcelasAtivas.Any(p => p.ParcelaEstaPaga) && !x.ExisteParcelamentoEmAtraso)) 
                return;

            AdicionarQuebraDeRegra($"Empresa possui {empresaSistema.AnuidadesEmpresaValidas.First(x => x.TipoAnuidadeValorID != ETipoAnuidade.Integral && !x.QuitouTodasAsParcelas).TipoAnuidadeValorID.Descricao()} anuidade em aberto!");
        }

        public void VerificaSePossuiAnuidadeDiferenteDeIntegralEEstaQuite(EmpresaSistema empresaSistema, int? exercicio)
        {
            if (!empresaSistema.AnuidadesEmpresaValidas.Any(x => x.TipoAnuidadeValorID != ETipoAnuidade.Integral && !x.QuitouTodasAsParcelas && (!exercicio.HasValue || x.Ano < exercicio))) return;

            AdicionarQuebraDeRegra($"Empresa possui {empresaSistema.AnuidadesEmpresaValidas.First(x => x.TipoAnuidadeValorID != ETipoAnuidade.Integral && !x.QuitouTodasAsParcelas && (!exercicio.HasValue || x.Ano < exercicio)).TipoAnuidadeValorID.Descricao()} anuidade em aberto!");
        }

        public void VerificaSePossuiAnuidadeProporcionalDeInterrupcaoENaoEstaQuite(EmpresaSistema empresaSistema, int? exercicio)
        {
            if (!empresaSistema.AnuidadesEmpresaValidas.Any(x => x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Interrupção && !x.QuitouTodasAsParcelas && (!exercicio.HasValue || x.Ano <= exercicio))) return;

            AdicionarQuebraDeRegra($"Empresa possui anuidade  {ETipoAnuidade.Proporcional_de_Interrupção.Descricao()} em aberto!");
        }

        internal void VerificaSePossuiTresOuMaisExerciciosEmAberto(EmpresaSistema empresaSistema)
        {
            if (empresaSistema.QuantidadeDeExerciciosEmAberto() <= 2) return;

            AdicionarQuebraDeRegra("A empresa possui três ou mais exercícios em aberto!");
        }

        internal void VerificaSePossuiDoisOuMaisExerciciosEmAbertoDiferenteDoExercicio(EmpresaSistema empresaSistema, int exercicio)
        {
            if (QuantidadeDeExerciciosEmAbertoDiferenteDoExercicio(empresaSistema, exercicio) <= 1) return;

            AdicionarQuebraDeRegra("A empresa possui dois ou mais exercícios em aberto!");
        }

        internal void VerificaSePossuiParcelamentoIniciadoEComParcelasEmAberto(EmpresaSistema empresaSistema)
        {
            if (!empresaSistema.AnuidadesEmpresaValidas.Any(x => x.ParcelasAtivas.Any(p => p.ParcelaEstaPaga) && !x.QuitouTodasAsParcelas)) return;

            AdicionarQuebraDeRegra("Empresa possui um parcelamento de anuidade em aberto!");
        }

        internal void VerificaSePossuiParcelamentoIniciadoEComParcelasEmDia(EmpresaSistema empresaSistema)
        {
            if (!empresaSistema.AnuidadesEmpresaValidas.Any(x => x.ParcelasAtivas.Any(p => p.ParcelaEstaPaga) && !x.QuitouTodasAsParcelas)
                    || empresaSistema.AnuidadesEmpresaValidas.Any(x => x.ParcelasAtivas.Any(p => p.ParcelaEstaPaga) && !x.ExisteParcelamentoEmAtraso)) return;

            AdicionarQuebraDeRegra("Empresa possui um parcelamento de anuidade em aberto!");
        }
        internal void VerificaSePossuiParcelamentoIniciadoEComParcelasEmAtrasoSemEstarNaDivida(EmpresaSistema empresaSistema)
        {
            if (!empresaSistema.AnuidadesEmpresaValidas.Any(x => !x.DividasAtivaValidas.Any() && x.ParcelasAtivas.Any(p => p.ParcelaEstaPaga) && !x.QuitouTodasAsParcelas && x.ExisteParcelamentoEmAtraso)) return;

            AdicionarQuebraDeRegra("Empresa possui um parcelamento de anuidade em aberto/atraso!");
        }

        internal void VerificaSePossuiParcelamentoComPagamento()
        {
            if (!ParcelasAtivas.Any(p => p.ParcelaEstaPaga)) return;

            AdicionarQuebraDeRegra($"Empresa {EmpresaSistema.RazaoSocial ?? EmpresaSistema.Nome} possui pagamento já realizado na anuidade {Ano}!");
        }

        internal decimal CalcularDesconto50PorCento(EmpresaSistema empresaSistema, decimal valorAnuidade)
        {
            return empresaSistema.TemDesconto50PorCento ? decimal.Round(valorAnuidade / 2, TotalCasasDecimais) : valorAnuidade;
        }

        internal decimal CalculaValorAnuidade(EmpresaSistema empresaSistema, CriterioCobranca criterioCobranca, DateTime data)
        {
            var valorAnuidade = CalculaValorAnuidadeSemMulta(empresaSistema, criterioCobranca);
            if (criterioCobranca.ExisteMultaNoPeriodo(data))
                valorAnuidade += criterioCobranca.CalcularValorMulta(valorAnuidade, data);

            return decimal.Round(valorAnuidade, TotalCasasDecimais);
        }

        public decimal CalculaValorAnuidadeSemMulta(EmpresaSistema empresaSistema, CriterioCobranca criterioCobranca)
        {
            var capitalSocial = empresaSistema.CapitalSocialAnuidade;

            var valorAnuidade = criterioCobranca.ObterValorPelaFaixa(capitalSocial);
            valorAnuidade = CalcularDesconto50PorCento(empresaSistema, valorAnuidade);
            return decimal.Round(valorAnuidade, TotalCasasDecimais);
        }

        internal decimal CalculaValorAnuidadeCancelamento(EmpresaSistema empresaSistema, CriterioCobranca criterioCobranca, DateTime dataCancelamento, EMes mesReferencia)
        {
            var valorTotal = CalculaValorAnuidade(empresaSistema, criterioCobranca, dataCancelamento);
            return decimal.Round(valorTotal / TotalMesesAno * (int)mesReferencia, TotalCasasDecimais);
        }

        internal decimal CalculaValorAnuidadeCancelamentoSemMulta(EmpresaSistema empresaSistema, CriterioCobranca criterioCobranca, DateTime dataCancelamento, EMes mesReferencia)
        {
            var valorTotal = CalculaValorAnuidadeSemMulta(empresaSistema, criterioCobranca);
            return decimal.Round(valorTotal / TotalMesesAno * (int)mesReferencia, TotalCasasDecimais);
        }

        internal decimal CalculaValorAnuidadeRegistro(EmpresaSistema empresaSistema, CriterioCobranca criterioCobranca, DateTime dataGeracao, EMes mesReferencia)
        {
            var valorTotal = CalculaValorAnuidadeSemMulta(empresaSistema, criterioCobranca);

            var valorRecalculado = valorTotal / TotalMesesAno * DiferencaDeMesesParaCalculoAnuidadeRegistro(mesReferencia);
            valorTotal = decimal.Round(valorRecalculado, TotalCasasDecimais);
            return valorTotal;
        }

        public int DiferencaDeMesesParaCalculoAnuidadeRegistro(EMes mesReferencia)
        {
            var diferencaMeses = TotalMesesAno;

            // ex. janeiro paga 12 meses (integral); julho paga 6; dezembro paga 1 mes; (conta o mes atual também)
            if (!new[] { EMes.JANEIRO }.Contains(mesReferencia)) diferencaMeses = diferencaMeses - mesReferencia.ToInt32() + 1;

            return diferencaMeses;
        }

        internal decimal CalcularValorAnuidadeRenegociacao(EmpresaSistema empresaSistema, CriterioCobranca criterioCobranca, int ano)
        {
            decimal valor = 0;

            foreach (var anuidade in empresaSistema.AnuidadesEmpresaValidasQueNaoEstaoNaDivida.Where(ap => ap.AnuidadeEmAbertoSemPagamento && ap.Ano < ano))
            {
                var valorFaixa = criterioCobranca.ObterValorPelaFaixa(empresaSistema.CapitalSocialAnuidade);

                var valorAnuidade = valorFaixa + criterioCobranca.CalcularValorMultaIndependenteDoPeriodo(valorFaixa);
                valorAnuidade = CalcularDesconto50PorCento(empresaSistema, valorAnuidade);
                valor += valorAnuidade;
            }

            return decimal.Round(valor, TotalCasasDecimais);
        }


        internal decimal ReCalcularValorAnuidadeEmpresaSistema(CriterioCobranca criterioCobranca)
        {
            DateTime dataSolicitacao = DataSolicitacao ?? Titulo.DataCadastro;

            switch (TipoAnuidadeValorID)
            {
                case ETipoAnuidade.Primeira_Anuidade:
                case ETipoAnuidade.Proporcional_de_Reabilitação:
                    return CalculaValorAnuidadeRegistro(EmpresaSistema, criterioCobranca, dataSolicitacao, (EMes)dataSolicitacao.Month);
                case ETipoAnuidade.Proporcional_de_Interrupção:
                    return CalculaValorAnuidadeCancelamentoSemMulta(EmpresaSistema, criterioCobranca, dataSolicitacao, (EMes)dataSolicitacao.Month);
                default:
                    return CalculaValorAnuidadeSemMulta(EmpresaSistema, criterioCobranca);
            }
        }


        internal void Cancelar(int usuarioID)
        {
            if (!PodeCancelar()) return;

            foreach (var parcela in ParcelasAtivas)
            {
                parcela.Cancelar(usuarioID);
                if (parcela.EhValido) continue;

                AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                break;
            }

            if (!EhValido) return;

            AtribuirSituacaoUsuarioDataAtualizacao(ESituacaoAnuidade.CANCELADA, usuarioID);

        }

        internal void CancelarParcelasEmAberto(int usuarioID)
        {
            foreach (var parcela in ParcelasAtivas.Where(x => !x.ParcelaEstaPaga))
            {
                CancelarParcela(parcela, usuarioID);
            }

            AtualizarCamposDependentesDasParcelas();
        }

        internal void AtribuirSituacaoEmRecuperacaoCreditoCancelandoTituloFinanceiro(int usuarioID)
        {
            VerificaSePodeAtribuirSituacaoEmRecuperacaoCredito();
            if (!EhValido) return;

            AtribuirSituacaoCancelandoTituloFinanceiro(ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO, usuarioID);
        }

        internal void AtribuirSituacaoPrescritaCreditoCancelandoTituloFinanceiro(int usuarioID)
        {
            VerificaSePodeAtribuirSituacaoPrescrita();
            if (!EhValido) return;

            AtribuirSituacaoCancelandoTituloFinanceiro(ESituacaoAnuidade.PRESCRITA, usuarioID);
        }

        private void AtribuirSituacaoCancelandoTituloFinanceiro(ESituacaoAnuidade situacao, int usuarioID)
        {

            if (SituacaoValorID == situacao || !EhValido) return;

            Titulo.CancelarTituloCancelandoGuiasSemPagamento(usuarioID);
            if (!Titulo.EhValido)
            {
                AdicionarQuebrasDeRegra(Titulo.ObterMensagens());
                return;
            }

            foreach (var parcela in ParcelasAtivas.Where(p => !p.ParcelaEstaPaga))
            {
                parcela.AtribuirSituacaoUsuarioDataAtualizacao(situacao, usuarioID);
                if (parcela.EhValido) continue;

                AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                return;
            }

            AtribuirSituacaoUsuarioDataAtualizacao(situacao, usuarioID);
        }


        internal void AtribuirSituacaoCobrancaEmDividaAtiva(int usuarioID)
        {
            VerificaSePodeAtribuirSituacaoCobrancaNaDividaAtiva();
            if (!EhValido) return;

            AtribuirSituacaoUsuarioDataAtualizacao(ESituacaoAnuidade.COBRANÇA_EM_DÍVIDA_ATIVA, usuarioID);
        }


        internal bool EstaVinculadaRecuperacaoCreditoValida()
        {
            return RecuperacoesCredito.Any(r => r.SituacaoValorID == ESituacaoRecuperacaoCreditoAnuidade.ATIVA);
        }

        internal void CancelarPorCobrancaDividaAtiva(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA) return;

            foreach (var parcela in ParcelasAtivas)
                parcela.CancelarPorCobrancaDividaAtiva(usuarioID);

            AtribuirSituacaoUsuarioDataAtualizacao(ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA, usuarioID);
        }

        internal void AdicionarParcela(AnuidadeEmpresaParcela parcela)
        {
            parcela.AnuidadeEmpresa = this;

            if (parcela.EstadoValido())
            {
                Parcelas.Add(parcela);
                return;
            }

            AdicionarQuebrasDeRegra(parcela.ObterMensagens());
        }

        internal void CancelarParcela(AnuidadeEmpresaParcela parcela, int usuarioID)
        {
            parcela.Cancelar(usuarioID);
        }

        public bool TodasAsAnuidadesAnterioresForamIncuidasNaRenegociacao(IEnumerable<Titulo> anuidadesDeOrigem, IEnumerable<AnuidadeEmpresa> anuidadesASeremRenegociadas)
        {
            return anuidadesASeremRenegociadas.Any() && anuidadesASeremRenegociadas.All(ar => anuidadesDeOrigem.Any(to => to.TituloID == ar.TituloID));
        }

        internal void VerificaSeTodasAsAnuidadesAnterioresForamIncuidasNaRenegociacao(IEnumerable<Titulo> anuidadesDeOrigem, IEnumerable<AnuidadeEmpresa> anuidadesASeremRenegociadas)
        {
            if (TodasAsAnuidadesAnterioresForamIncuidasNaRenegociacao(anuidadesDeOrigem, anuidadesASeremRenegociadas)) return;

            AdicionarQuebraDeRegra("Todas as anuidades a serem renegociadas, devem ser adicionadas na renegociação!");
        }

        public override bool EstadoValido()
        {
            if (EmpresaSistemaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a empresa do sistema!");

            if (Ano <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o ano!");

            if (TipoAnuidadeValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo!");

            if (FaixaCriterioCobrancaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a faixa!");

            if (TotalParcelas <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o total de parcelas!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (!ParcelasAtivas.Any())
                AdicionarQuebraDeRegra("Anuidade não possui parcelas!");
            else
                ParcelasAtivas.Where(x => !x.EstadoValido()).ToList().ForEach(parcela => AdicionarQuebrasDeRegra(parcela.ObterMensagens()));

            return EhValido;
        }

        internal void VerificaSePossuiAnuidadesASeremRenegociadas(EmpresaSistema empresaSistema, int? exercicio)
        {
            var anuidades = empresaSistema.ObterAnuidadesASeremRenegociadas(exercicio).ToList();
            if (!anuidades.Any())
            {
                AdicionarQuebraDeRegra("A empresa não possui anuidade(s) a serem renegociada(s)!");
                return;
            }

            if (anuidades.Any(x => x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Interrupção))
            {
                AdicionarQuebraDeRegra($"Não é permitido renegociar anuidades cujo o tipo {ETipoAnuidade.Proporcional_de_Interrupção.Descricao()}!");
                return;
            }

            if (anuidades.Any(x => x.TipoAnuidadeValorID != ETipoAnuidade.Integral && (!x.QuantidadeDuodecimo.HasValue || !x.DataSolicitacao.HasValue)))
            {
                AdicionarQuebraDeRegra($"Não é possível renegociar a anuidade {anuidades.First(x => x.TipoAnuidadeValorID != ETipoAnuidade.Integral && (!x.QuantidadeDuodecimo.HasValue || !x.DataSolicitacao.HasValue)).Ano} pois a mesma não possui a quantidade de duodécimos para realizar o cálculo da cobrança!");
            }

            //if (anuidades.Count > 2)
            //{
            //    AdicionarQuebraDeRegra("Não é permitido renegociar mais do que duas anuidades!");
            //    return;
            //}

            //if (anuidades.Count == 1 || anuidades.Max(a => a.Ano) - anuidades.Min(a => a.Ano) <= 1) return;

            //AdicionarQuebraDeRegra("Só é permitido gerar renegociações com anuidades consecutivas!");
        }

        public bool TodasAsAnuidadesDeOrigemEstaoComASituacao(ESituacaoAnuidade situacaoAnuidade, IEnumerable<AnuidadeEmpresa> anuidadesDeOrigem)
        {
            return anuidadesDeOrigem.Any() && anuidadesDeOrigem.All(ap => ap.SituacaoValorID == situacaoAnuidade);
        }

        internal void VerificaSeTodasAsAnuidadesDeOrigemEstaoComASituacao(ESituacaoAnuidade situacaoAnuidade, IEnumerable<AnuidadeEmpresa> anuidadesDeOrigem)
        {
            if (TodasAsAnuidadesDeOrigemEstaoComASituacao(situacaoAnuidade, anuidadesDeOrigem)) return;

            AdicionarQuebraDeRegra($"Todas as anuidades de origem devem estar com a situação de {situacaoAnuidade.Descricao()}!");
        }

        public decimal ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade()
        {
            return Titulo?.ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade(Ano) ?? 0;
        }

        public decimal ObterSaldoDevedorPorExercicioPorParcelaParaCobrancaDeAnuidade(int numeroParcela)
        {
            return Titulo?.ObterSaldoDevedorPorExercicioPorParcelaParaCobrancaDeAnuidade(Ano, numeroParcela) ?? 0;
        }

        public decimal ObterSomaGuiasPorExercicioParaCobrancaDeAnuidade()
        {
            return Titulo?.ObterSomaGuiasPorExercicioParaCobrancaDeAnuidade(Ano) ?? 0;
        }

        internal void BaixarManual(AnuidadeEmpresaParcela parcela, int usuarioID, DateTime dataPagamento, decimal valorPago)
        {
            if (!parcela.PodeRealizarBaixaManual)
            {
                AdicionarQuebraDeRegra("A parcela não pode ser baixada manualmente!");
                return;
            }

            parcela.BaixarManual(usuarioID, dataPagamento, valorPago);

            if (!parcela.EhValido || !parcela.ValidarBaixaManual())
            {
                AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                return;
            }

            TotalParcelasPagas++;
            DataPagamento = parcela.DataPagamento;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        internal void VerificaSePossuiAnuidadeAnteriorAoExercicio(EmpresaSistema empresaSistema, int exercicioAnuidade)
        {
            if (empresaSistema.AnuidadesEmpresaValidas.Any(ap => ap.Ano < exercicioAnuidade)) return;

            AdicionarQuebraDeRegra("A empresa não possui anuidade de exercícios anteriores!");
        }

        public bool PossuiAnuidadeDoExercicioGeradaAtiva(EmpresaSistema empresaSistema, int exercicioAnuidade)
        {
            return empresaSistema.AnuidadesEmpresaValidas.Any(ap => ap.Ano == exercicioAnuidade && ap.ParcelasAtivas.Any());
        }

        internal bool PossuiAnuidadeDoExercicioGeradaAtivaComBoleto(EmpresaSistema empresaSistema, int exercicioAnuidade)
        {
            return empresaSistema.AnuidadesEmpresaValidas.Any(ap => ap.Ano == exercicioAnuidade && ap.ParcelasAtivas.Any() && ap.ParcelasAtivas.All(p => p.Boleto != null));
        }

        internal void VerificaSePossuiAnuidadeDoExercicioGeradaAtivaComBoleto(EmpresaSistema empresaSistema, int exercicioAnuidade)
        {
            if (!PossuiAnuidadeDoExercicioGeradaAtivaComBoleto(empresaSistema, exercicioAnuidade)) return;

            AdicionarQuebraDeRegra("A empresa possui anuidade do exercício gerada!");
        }

        public bool PossuiAnuidadeDoExercicioGeradaAtivaSemBoleto(EmpresaSistema empresaSistema, int exercicioAnuidade)
        {
            return empresaSistema.AnuidadesEmpresaValidas.Any(ap => ap.Ano == exercicioAnuidade && ap.ParcelasAtivas.Any() && ap.ParcelasAtivas.All(p => p.Boleto == null));
        }

        public void EstaComSituacao(ESituacaoAnuidade situacaoAnuidade)
        {
            if (SituacaoValorID == situacaoAnuidade) return;

            AdicionarQuebraDeRegra($"Anuidade está {SituacaoValorID.Descricao()}!");
        }

        internal bool VerificaSePodeGerarCobranca()
        {
            var exercicioLimiteMaximo = Today.AddYears(-1).Year;
            //var exercicioLimiteMinimo = Today.AddYears(-2).Year;

            if (Ano > exercicioLimiteMaximo)
                AdicionarQuebraDeRegra($"Não é permitido gerar cobrança para o exercício maior que {exercicioLimiteMaximo}!");

            //if (Ano < exercicioLimiteMinimo)
            //    AdicionarQuebraDeRegra($"Não é permitido gerar cobrança para o exercício menor que {exercicioLimiteMinimo}!");

            if (!AnuidadeEmAbertoSemPagamento)
                AdicionarQuebraDeRegra("Não é permitido cobrança para anuidades com pagamento!");

            EstaComSituacao(ESituacaoAnuidade.ATIVA);
            return EhValido;
        }

        /// <summary>
        /// Atualiza os campos TotalParcelasPagas, DataPagamento
        /// </summary>
        internal void AtualizarCamposDependentesDasParcelas()
        {
            TotalParcelas = ParcelasAtivas.Count();
            EhParcelamento = TotalParcelas > 1;
            TotalParcelasPagas = ParcelasAtivas.Where(p => p.ParcelaEstaPaga).GroupBy(p => p.NumeroParcela).Count();
            DataPagamento = ParcelasAtivas.Any(p => p.ParcelaEstaPaga) ? ParcelasAtivas.Where(p => p.ParcelaEstaPaga).Select(p => p.DataPagamento.Value).Max() : (DateTime?)null;
        }

        /// <summary>
        /// Atualiza os campos TotalParcelasPagas, DataPagamento, UsuarioAtualizacaoID, DataAtualizacao
        /// </summary>
        internal void AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(int usuarioID)
        {
            AtualizarCamposDependentesDasParcelas();
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        public void InformarQuantidadeDuodecimoEDataSolicitacao(int quantidade, DateTime dataSolicitacao)
        {
            QuantidadeDuodecimo = quantidade;
            DataSolicitacao = dataSolicitacao;

            ValidarQuantidadeDuodecimoEDataSolicitacao();
        }

        internal void GerarParcelas(Titulo titulo)
        {
            foreach (var parcela in titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).GroupBy(g => g.NumeroParcela))
            {
                AdicionarParcela(new AnuidadeEmpresaParcela(titulo.ObterGuiasAtivasPorExercicioEParcela(Ano, parcela.Key).ToList()));
            }
        }

        internal void ConfigurarBoletoDasGuiasVinculadasNaParcela(int numeroParcela, int usuarioID)
        {
            var parcela = ObterPorParcela(numeroParcela);
            if (parcela == null)
            {
                AdicionarQuebraDeRegra("Parcela não encontrada!");
                return;
            }

            parcela.ConfigurarBoletoDasGuiasVinculadasNaParcela(usuarioID);

            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);

        }

        internal void AtribuirBoletoSegundaViaVinculandoNaParcela(Boleto boleto, int numeroParcela, int usuarioID)
        {
            var parcela = ObterPorParcela(numeroParcela);
            if (parcela == null)
            {
                AdicionarQuebraDeRegra("Parcela não encontrada!");
                return;
            }

            parcela.VincularBoletoSegundaVia(boleto, usuarioID);

            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);

        }

        internal void VerificaSePodeGerarRenegociacao(EmpresaSistema empresaSistema, int? exercicio = null)
        {
            empresaSistema.VerificaSePossuiRenegociacaoEmAberto();
            if (!empresaSistema.EhValido)
            {
                AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());
                return;
            }

            VerificaSePossuiParcelamentoIniciadoEComParcelasEmAberto(empresaSistema);
            if (!EhValido) return;

            VerificaSePossuiAnuidadesASeremRenegociadas(empresaSistema, exercicio);
        }

        public bool PodeImprimir()
        {
            return Titulo != null
                && SituacaoValorID == ESituacaoAnuidade.ATIVA
                && !QuitouTodasAsParcelas
                && Titulo.GuiasAtivas.Any()
                && (Titulo.PodeEmitirSegundaViaParcelamentoDeAnuidade() || Titulo.PodeGerar2ViaAnuidadeProporcional()
                    || Titulo.PermiteAtualizacaoDeTituloDeAnuidade() || Titulo.GuiasAtivas.Any(g => g.Boleto != null
                                                                                                    && (g.Boleto.PermiteImpressaoBoletoAnuidade() || g.Boleto.PodeGerarBoletoResidualAnuidade() || g.Boleto.PodeCancelarBoletoResidual()
                                                                                                        || g.Boleto.PodeEmitirSegundaViaAnuidade() || g.Boleto.PodeEmitirSegundaViaParcelamentoDeAnuidade())));
        }

        internal decimal ObterValorPago()
        {
            return Titulo?.ObterValorPagoAnuidadePorExercicio(Ano) ?? 0;
        }

        internal void AtivarPelaRecuperacaoCredito(int usuarioID)
        {
            AtribuirSituacaoUsuarioDataAtualizacao(ESituacaoAnuidade.ATIVA, usuarioID);
            foreach (var parcela in Parcelas.Where(p => p.SituacaoValorID == ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO))
            {
                parcela.AtribuirSituacaoUsuarioDataAtualizacao(ESituacaoAnuidade.ATIVA, usuarioID);
            }
        }

        internal bool TipoAnuidadeEhPrimeiraAnuidadeOuProporcionalReabilitacao()
        {
            return new[] { ETipoAnuidade.Primeira_Anuidade, ETipoAnuidade.Proporcional_de_Reabilitação }.Contains(TipoAnuidadeValorID);
        }

        internal bool EhDoTipoIntegral()
        {
            return TipoAnuidadeValorID == ETipoAnuidade.Integral;
        }

        private void VerificaSePodeAtribuirSituacaoPrescrita()
        {
            EstaComSituacao(ESituacaoAnuidade.ATIVA);

            if (ObterDataVencimento().CalcularPrazoPrescricional() > Today)
                AdicionarQuebraDeRegra($"A anuidade do exercício {Ano} não está {ESituacaoAnuidade.PRESCRITA.Descricao()}, pois seu vencimento ocorre em {ObterDataVencimento().CalcularPrazoPrescricional().DateToStr()}!");

            if (QuitouTodasAsParcelas)
                AdicionarQuebraDeRegra($"A anuidade do exercício {Ano} está Quite!");

            if (ParcelasAtivas.Any(x => x.BoletoID.HasValue && x.Boleto.EstaValidoParaPagamento()))
                AdicionarQuebraDeRegra($"A anuidade do exercício {Ano} possui boleto que não está vencido!");

            EmpresaSistema.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaParaExercicio(Ano);
            EmpresaSistema.VerificaSePossuiDividaAtivaValidaParaExercicio(Ano);

            if (!EmpresaSistema.EhValido)
                AdicionarQuebrasDeRegra(EmpresaSistema.ObterMensagens());

        }


        private void VerificaSePodeAtribuirSituacaoEmRecuperacaoCredito()
        {
            if (EstaVinculadaRecuperacaoCreditoValida()) return;

            AdicionarQuebraDeRegra($"A anuidade do exercício {Ano} não está vinculada a uma Recuperação de Crédito!");
        }


        private void VerificaSePodeAtribuirSituacaoCobrancaNaDividaAtiva()
        {
            if (DividasAtivaValidas.Any()) return;

            AdicionarQuebraDeRegra($"A anuidade do exercício {Ano} não está vinculada a Dívida Ativa!");
        }

        private void AtribuirSituacaoUsuarioDataAtualizacao(ESituacaoAnuidade situacaoAnuidade, int usuarioID)
        {
            if (SituacaoValorID == situacaoAnuidade) return;

            SituacaoValorID = situacaoAnuidade;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }
        private bool PodeCancelar()
        {
            if (SituacaoValorID == ESituacaoAnuidade.CANCELADA)
            {
                AdicionarMensagem("Anuidade já foi cancelada", ETipoMensagem.INFORMATIVO);
                return false;
            }

            if (!ParcelasAtivas.Any(x => x.ParcelaEstaPaga)) return EhValido;

            AdicionarMensagem("Já existe pagamento para esta anuidade, portanto não pode ser cancelada", ETipoMensagem.INFORMATIVO);
            EhValido = false;
            return EhValido;
        }
        private void ValidarQuantidadeDuodecimoEDataSolicitacao()
        {
            if (QuantidadeDuodecimo == null)
                AdicionarQuebraDeRegra("A quantidade de duodécimos não foi informada!");

            if (DataSolicitacao == null || DataSolicitacao == MinValue)
                AdicionarQuebraDeRegra("A data da solicitacao não foi informada!");

            if (QuantidadeDuodecimo < 1 || QuantidadeDuodecimo > 12)
                AdicionarQuebraDeRegra("A quantidade de duodécimos deve ser de 1 a 12!");
        }
        private void ConfiguraBaixaAutomaticaDasParcelas(int usuarioID)
        {
            foreach (var parcela in ParcelasAtivas)
                parcela.ConfiguraBaixaAutomaticaPorBoleto(usuarioID);
        }
        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private void InformarSituacaoDataUsuarioCadastro(int usuarioID)
        {
            SituacaoValorID = ESituacaoAnuidade.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }
    }
}