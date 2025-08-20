namespace Domain.Logic.Entities.Anuidade
{
    using Architecture;
    using Autenticacao;
    using BaixaAnuidadeOutroCrea;
    using Cadastro.PF.Profissional;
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
    public class AnuidadeProfissional : BaseEntity
    {
        private const int TotalMesesAno = 12;
        private const int TotalCasasDecimais = 2;

        public AnuidadeProfissional() { }

        public AnuidadeProfissional(int profissionalSistemaID, int ano, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidadeProfissional, ETipoAnuidade tipoAnuidadeValorID, ESituacaoEnvioRecebimento situacaoEnvioRecebimentoValorID, int usuarioID, List<AnuidadeProfissionalParcela> parcelas)
        {
            parcelas.ForEach(AdicionarParcela);
            Ano = ano;
            ProfissionalSistemaID = profissionalSistemaID;
            TipoCriterioCobrancaID = tipoCriterioCobrancaAnuidadeProfissional;
            SituacaoEnvioRecebimentoValorID = situacaoEnvioRecebimentoValorID;
            TipoAnuidadeValorID = tipoAnuidadeValorID;
            InformarSituacaoDataUsuarioCadastro(usuarioID);
        }

        internal AnuidadeProfissional(int ano, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaAnuidadeProfissional, ETipoAnuidade tipoAnuidadeValorID, Titulo titulo, int usuarioID)
        {
            Titulo = titulo;
            TipoDescontoValorID = titulo.GuiasAtivas.FirstOrDefault(g => g.Descricao != null)?.ObterTipoDescontoAnuidade();
            Ano = ano;
            ProfissionalSistemaID = titulo.PessoaID;
            TipoCriterioCobrancaID = tipoCriterioCobrancaAnuidadeProfissional;
            SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Pendente;
            TipoAnuidadeValorID = tipoAnuidadeValorID;
            GerarParcelas(titulo);
            InformarSituacaoDataUsuarioCadastro(usuarioID);
        }

        public AnuidadeProfissional(RecuperacaoCreditoAnuidade recuperacaoCreditoAnuidade, int usuarioID)
        {
            TituloID = recuperacaoCreditoAnuidade.RecuperacaoCredito.TituloID;
            ProfissionalSistemaID = recuperacaoCreditoAnuidade.RecuperacaoCredito.PessoaID;
            Ano = recuperacaoCreditoAnuidade.ObterAno();
            TipoCriterioCobrancaID = recuperacaoCreditoAnuidade.AnuidadeProfissional.TipoCriterioCobrancaID;
            TipoAnuidadeValorID = recuperacaoCreditoAnuidade.ObterTipoAnuidadeValorID();
            SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Pendente;
            InformarSituacaoDataUsuarioCadastro(usuarioID);
            GerarParcelas(recuperacaoCreditoAnuidade.RecuperacaoCredito.Titulo);
            ConfiguraBaixaAutomaticaDasParcelas(usuarioID);
            AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(usuarioID);
        }

        public AnuidadeProfissional(DividaAtivaAnuidade dividaAtivaAnuidade, int usuarioID)
        {
            TituloID = dividaAtivaAnuidade.DividaAtiva.ObterUltimoPagamentoAtivo().Pagamento.TituloID;
            ProfissionalSistemaID = dividaAtivaAnuidade.AnuidadeProfissional.ProfissionalSistema.PessoaID;
            Ano = dividaAtivaAnuidade.Exercicio;
            TipoCriterioCobrancaID = dividaAtivaAnuidade.AnuidadeProfissional.TipoCriterioCobrancaID;
            TipoAnuidadeValorID = dividaAtivaAnuidade.AnuidadeProfissional.TipoAnuidadeValorID;
            SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Pendente;
            InformarSituacaoDataUsuarioCadastro(usuarioID);

            GerarParcelas(dividaAtivaAnuidade.DividaAtiva.ObterUltimoPagamentoAtivo().Pagamento.Titulo);

            foreach (var parcela in ParcelasValidas)
            {
                parcela.BaixarManualPelaDividaAtiva(dividaAtivaAnuidade.ValorDevido, Today, $"Dívida Ativa {dividaAtivaAnuidade.DividaAtiva.ProcessoAdministrativo.NumeroProtocoloFormatado}", usuarioID);
                if (parcela.EhValido) continue;

                AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                return;
            }

            AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(usuarioID);
        }

        public int AnuidadeProfissionalID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int Ano { get; set; }
        public DateTime? DataPagamento { get; set; }
        public ETipoCriterioCobrancaAnuidadeProfissional TipoCriterioCobrancaID { get; set; }
        public bool EhParcelamento { get; set; }
        public int TotalParcelas { get; set; }
        public int? TotalParcelasPagas { get; set; }
        public int? TituloID { get; set; }
        public int? SolicitacaoBaixaAnuidadeID { get; set; }
        public DateTime? DataEnvioRecebimento { get; set; }
        public ESituacaoEnvioRecebimento SituacaoEnvioRecebimentoValorID { get; set; }
        public ESituacaoPagamento? SituacaoPagamentoValorID { get; set; }
        public EConselhoRegional? CodigoCreaPagamento { get; set; }
        public ETipoDescontoAnuidade? TipoDescontoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public ETipoAnuidade TipoAnuidadeValorID { get; set; }
        public ESituacaoAnuidade SituacaoValorID { get; set; }
        public int? QuantidadeDuodecimo { get; set; }
        public DateTime? DataSolicitacao { get; set; }

        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual Titulo Titulo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<AnuidadeProfissionalParcela> Parcelas { get; set; } = new List<AnuidadeProfissionalParcela>();
        public virtual ICollection<DividaAtivaAnuidade> DividasAtiva { get; set; } = new List<DividaAtivaAnuidade>();
        public virtual ICollection<RecuperacaoCreditoAnuidade> RecuperacoesCredito { get; set; } = new List<RecuperacaoCreditoAnuidade>();
        public virtual ICollection<AnuidadeProfissionalLogTransmissaoConfea> LogsTransmissaoConfea { get; set; } = new List<AnuidadeProfissionalLogTransmissaoConfea>();

        public IEnumerable<DividaAtivaAnuidade> DividasAtivaValidas => DividasAtiva.Where(p => p.SituacaoValorID == ESituacaoDividaAtivaAnuidade.ATIVA);
        public IEnumerable<DividaAtivaAnuidade> DividasAtivaValidasNaoArquivadasOuPrescritas => DividasAtiva.Where(p => p.SituacaoValorID == ESituacaoDividaAtivaAnuidade.ATIVA && !new[] { ESituacaoDividaAtiva.ARQUIVADO, ESituacaoDividaAtiva.PRESCRITO, ESituacaoDividaAtiva.EXCLUÍDA }.Contains(p.DividaAtiva.SituacaoValorID));
        public int TotalDeParcelasEnviadas => ParcelasValidas.Count(p => p.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Enviada);
        public bool ExisteParcelamentoEmAtraso => !ParcelasValidas.Any() || ParcelasValidas.Any(p => p.ParcelaEstaAtrasada);
        public bool ExisteParcelamentoPagoComValorMenor => ParcelasValidas.Any(p => p.PagouValorMenorQueValorDoBoleto);
        public bool QuitouTodasAsParcelas => ParcelasValidas.Any() && ParcelasValidas.All(p => p.ParcelaEstaPaga);
        public bool NaoQuitouNenhumaParcela => ParcelasValidas.All(p => !p.ParcelaEstaPaga);
        public bool AnuidadeEmAbertoSemPagamento => SituacaoValorID == ESituacaoAnuidade.ATIVA && !QuitouTodasAsParcelas;
        public IEnumerable<AnuidadeProfissionalParcela> ParcelasValidas => Parcelas.Where(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA);
        public string Origem => ParcelasValidas.Any(p => !string.IsNullOrWhiteSpace(p.NossoNumero) && p.NossoNumero.StartsWith("2") ) ? "Legado" : "eCrea";
        public string Nivel => TipoCriterioCobrancaID == ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico ? "Técnico" : TipoCriterioCobrancaID == ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior ? "Superior" : string.Empty;
        
        public DateTime ObterDataVencimento()
        {
            return new DateTime(Ano, (int)EMes.ABRIL, 1);
        }

        public DateTime ObterDataQuePermiteEnviarParaDivida()
        {
            return new DateTime(Ano+1,EMes.JANEIRO.ToInt16(),1);
        }

        public bool ParcelaEstaPaga(int numero)
        {
            return ParcelasValidas.Any(r => r.NumeroParcela == numero && r.ParcelaEstaPaga);
        }

        internal AnuidadeProfissionalParcela ObterPorParcela(int numero)
        {
            return ParcelasValidas.LastOrDefault(r => r.NumeroParcela == numero);
        }

        public bool NaoPermiteQueParcelamentoUltrapasseOExercicio()
        {
            return new[]
            {
                ETipoAnuidade.Proporcional_de_Reabilitação, ETipoAnuidade.Primeira_Anuidade, ETipoAnuidade.Complementar}.Contains(TipoAnuidadeValorID);
        }

        internal ETipoCriterioCobranca ObtemTipoCriterioRenegociacaoDeAcordoComTipoAnuidade()
        {
            if (TipoAnuidadeValorID == ETipoAnuidade.Primeira_Anuidade)
                return TipoCriterioCobrancaID ==
                       ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior
                    ? ETipoCriterioCobranca.Renegociação_Primeira_Anuidade_PF________Nível_Superior
                    : ETipoCriterioCobranca.Renegociação_Primeira_Anuidade_PF________Nível_Técnico;


            return TipoCriterioCobrancaID == ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior
                ? ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior
                : ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico;
        }

        internal ETipoCriterioCobranca ObtemTipoCriterioDeAcordoComTipoAnuidade()
        {
            if (TipoAnuidadeValorID == ETipoAnuidade.Primeira_Anuidade)
                return TipoCriterioCobrancaID ==
                       ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior
                    ? ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior
                    : ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Técnico;


            return TipoCriterioCobrancaID == ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior
                ? ETipoCriterioCobranca.Anuidade_PF________Nível_Superior
                : ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico;
        }

        public DateTime? ObterProximaDataVencimento()
        {
            return ParcelasValidas.Where(x => x.DataPagamento == null).OrderBy(x => x.DataVencimento).FirstOrDefault()?.DataVencimento;
        }

        internal decimal ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade()
        {
            return Titulo?.ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade(Ano) ?? 0;
        }

        internal decimal ObterSaldoDevedorPorExercicioPorParcelaParaCobrancaDeAnuidade(int numeroParcela)
        {
            return Titulo?.ObterSaldoDevedorPorExercicioPorParcelaParaCobrancaDeAnuidade(Ano, numeroParcela) ?? 0;
        }

        internal decimal ObterSomaGuiasPorExercicioParaCobrancaDeAnuidade()
        {
            return Titulo?.ObterSomaGuiasPorExercicioParaCobrancaDeAnuidade(Ano) ?? 0;
        }

        internal decimal ObterValorPago()
        {
            return Titulo?.ObterValorPagoAnuidadePorExercicio(Ano) ?? 0;
        }

        internal decimal CalcularValorAnuidade10PorCento(CriterioCobranca criterioCobranca, ProfissionalSistema profissionalSistema, decimal valor, int exercicio, DateTime dataInicioOperacao, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            var temDescontoPorIdadeOuTempoDeContribuicaoOuDoencaGrave = profissionalSistema.TemDescontoPorIdadeOuTempoDeContribuicaoOuDoencaGrave(exercicio);
            var temDescontoPorSerSocioDeEmpresaEireliComAnuidadeQuite = profissionalSistema.TemDescontoPorSerSocioDeEmpresaEireliComAnuidadeQuite(exercicio, dataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual);
            if (!temDescontoPorIdadeOuTempoDeContribuicaoOuDoencaGrave && !temDescontoPorSerSocioDeEmpresaEireliComAnuidadeQuite) return decimal.Round(valor, TotalCasasDecimais);

            var tipoDesconto = temDescontoPorIdadeOuTempoDeContribuicaoOuDoencaGrave ? EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave : EAcrescimoDecrescimo.Desconto_empresário_individual;

            valor -= tipoDesconto == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave ? criterioCobranca.CalculaValorDeDescontoIndependenteDoPeriodo(tipoDesconto, valor) : criterioCobranca.CalculaValorDeDesconto(tipoDesconto, valor, dataInicioOperacao);
            return decimal.Round(valor, TotalCasasDecimais);
        }

        internal void VerificaSePossuiParcelamentoComPagamento()
        {
            if (!ParcelasValidas.Any(p => p.ParcelaEstaPaga) || !QuitouTodasAsParcelas) return;

            AdicionarQuebraDeRegra($"Profissional {ProfissionalSistema?.Nome} possui pagamento já realizado na anuidade {Ano}!");
        }

        internal decimal CalcularValorAnuidadeRenegociacao(ProfissionalSistema profissionalSistema, CriterioCobranca criterioCobranca, int ano, DateTime dataInicioOperacao, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            decimal valor = 0;
            var valorCriterio = criterioCobranca.Valor ?? 0;

            foreach (var anuidade in profissionalSistema.AnuidadesProfissionalValidas.Where(ap => !ap.DividasAtivaValidas.Any() && ap.AnuidadeEmAbertoSemPagamento && ap.Ano < ano))
            {
                var valorAnuidade = valorCriterio + criterioCobranca.CalcularValorMultaIndependenteDoPeriodo(valorCriterio);
                valorAnuidade = CalcularValorAnuidade10PorCento(criterioCobranca, profissionalSistema, valorAnuidade, anuidade.Ano, dataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual);
                valor += valorAnuidade;
            }

            return decimal.Round(valor, TotalCasasDecimais);
        }

        public override bool EstadoValido()
        {
            if (Ano <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o ano!");

            if (TotalParcelas <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o total de parcelas!");

            if (SituacaoEnvioRecebimentoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação do envio/recebimento!");

            if (TipoAnuidadeValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo da anuidade!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (!ParcelasValidas.Any())
                AdicionarQuebraDeRegra("Anuidade não possui parcelas!");
            else
                ParcelasValidas.Where(x => !x.EstadoValido()).ToList().ForEach(parcela => AdicionarQuebrasDeRegra(parcela.ObterMensagens()));

            return EhValido;
        }

        internal void Cancelar(int usuarioID)
        {
            if (!PodeCancelar()) return;

            foreach (var parcela in ParcelasValidas)
            {
                parcela.Cancelar(usuarioID);
                if (parcela.EhValido) continue;

                AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                break;
            }

            if (!EhValido) return;

            AtribuirSituacaoUsuarioDataAtualizacao(ESituacaoAnuidade.CANCELADA, usuarioID);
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

        private void AtribuirSituacaoCancelandoTituloFinanceiro(ESituacaoAnuidade situacao,int usuarioID)
        {
            
            if (SituacaoValorID == situacao || !EhValido) return;

            if (TituloID.HasValue)
            {
                Titulo.CancelarTituloCancelandoGuiasSemPagamento(usuarioID);
                if (!Titulo.EhValido)
                {
                    AdicionarQuebrasDeRegra(Titulo.ObterMensagens());
                    return;
                }
            }

            foreach (var parcela in ParcelasValidas.Where(p => !p.ParcelaEstaPaga))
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

        public bool PodeObterAnuidadeDoConfea()
        {
            return !ParcelasValidas.Any(p =>
                                                p.SituacaoBaixaValorID.HasValue && (new[]
                                                    {
                                                        ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO,
                                                        ESituacaoBaixaAnuidade.BAIXADO_PELO_CONFEA,
                                                        ESituacaoBaixaAnuidade.BAIXADO_POR_SOLICITAÇÃO
                                                    }.Contains(p.SituacaoBaixaValorID.Value) ||
                                                    p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL &&
                                                    p.NossoNumero != null));
        }

        internal bool EstaVinculadaRecuperacaoCreditoValida()
        {
            return RecuperacoesCredito.Any(r => r.SituacaoValorID == ESituacaoRecuperacaoCreditoAnuidade.ATIVA);
        }

        internal void CancelarPorCobrancaDividaAtiva(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA) return;

            foreach (var parcela in ParcelasValidas)
                parcela.CancelarPorCobrancaDividaAtiva(usuarioID);

            AtribuirSituacaoUsuarioDataAtualizacao(ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA, usuarioID);
        }

        internal void CancelarParcelasEmAberto(int usuarioID)
        {
            foreach (var parcela in ParcelasValidas.Where(x => !x.ParcelaEstaPaga))
            {
                CancelarParcela(parcela, usuarioID);
            }

            AtualizarCamposDependentesDasParcelas();
        }

        public bool TodasAsAnuidadesDeOrigemEstaoComASituacao(ESituacaoAnuidade situacaoAnuidade, IEnumerable<AnuidadeProfissional> anuidadesDeOrigem)
        {
            return anuidadesDeOrigem.Any() && anuidadesDeOrigem.All(ap => ap.SituacaoValorID == situacaoAnuidade);
        }

        internal void VerificaSeTodasAsAnuidadesDeOrigemEstaoComASituacao(ESituacaoAnuidade situacaoAnuidade, IEnumerable<AnuidadeProfissional> anuidadesDeOrigem)
        {
            if (TodasAsAnuidadesDeOrigemEstaoComASituacao(situacaoAnuidade, anuidadesDeOrigem)) return;

            AdicionarQuebraDeRegra($"Todas as anuidades de origem devem estar com a situação de {situacaoAnuidade.Descricao()}!");
        }

        internal decimal CalculaValorAnuidade(DateTime dataInicioOperacao, ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, CriterioCobranca criterioCobranca, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            return CalculaValorAnuidade(dataInicioOperacao, profissionalSistema, exercicioGerarAnuidade, criterioCobranca, true, exercicioLimiteDescontoEmpresarioIndividual);
        }

        internal decimal CalculaValorAnuidadeSemMulta(ProfissionalSistema profissionalSistema, CriterioCobranca criterioCobranca, int exercicioGerarAnuidade, DateTime dataInicioOperacao, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            var valorAnuidade = criterioCobranca?.Valor ?? 0;
            valorAnuidade = CalcularValorAnuidade10PorCento(criterioCobranca, profissionalSistema, valorAnuidade, exercicioGerarAnuidade, dataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual);
            return decimal.Round(valorAnuidade, TotalCasasDecimais);
        }

        internal decimal CalculaValorAnuidadeIndividualComMulta(DateTime dataInicioOperacao, ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, CriterioCobranca criterioCobranca, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            return CalculaValorAnuidade(dataInicioOperacao, profissionalSistema, exercicioGerarAnuidade, criterioCobranca, false, exercicioLimiteDescontoEmpresarioIndividual);
        }

        internal decimal CalculaValorAnuidadeIndividualSemMulta(DateTime dataInicioOperacao, ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, CriterioCobranca criterioCobranca, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            var valorAnuidade = criterioCobranca?.Valor ?? 0;
            valorAnuidade = CalcularValorAnuidade10PorCento(criterioCobranca, profissionalSistema, valorAnuidade, exercicioGerarAnuidade, dataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual);

            return decimal.Round(valorAnuidade, TotalCasasDecimais);
        }

        internal decimal CalculaValorAnuidadeRegistroRenegociacao(ProfissionalSistema profissionalSistema, CriterioCobranca criterioAtual, CriterioCobranca criterioOriginal, DateTime dataGeracao, EMes mesReferencia, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            return CalculaValorAnuidadeRegistro(profissionalSistema, criterioAtual, criterioOriginal, dataGeracao, mesReferencia,
                exercicioLimiteDescontoEmpresarioIndividual);
        }

        internal decimal CalculaValorAnuidadeRegistro(ProfissionalSistema profissionalSistema, CriterioCobranca criterioCobranca, DateTime dataGeracao, EMes mesReferencia, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            return CalculaValorAnuidadeRegistro(profissionalSistema, criterioCobranca, null, dataGeracao, mesReferencia, exercicioLimiteDescontoEmpresarioIndividual);
        }

        internal decimal CalculaValorAnuidadeInterrupcao(ProfissionalSistema profissionalSistema, CriterioCobranca criterioCobranca, DateTime dataCancelamento, EMes eMesCancelamento, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            var valorTotal = CalculaValorAnuidade(dataCancelamento, profissionalSistema, dataCancelamento.Year, criterioCobranca, false, exercicioLimiteDescontoEmpresarioIndividual);
            return decimal.Round(valorTotal / TotalMesesAno * (int)eMesCancelamento, TotalCasasDecimais);
        }

        internal decimal CalculaValorAnuidadeInterrupcaoSemMulta(ProfissionalSistema profissionalSistema, CriterioCobranca criterioCobranca, DateTime dataCancelamento, EMes eMesCancelamento, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            var valorTotal = CalculaValorAnuidadeSemMulta(profissionalSistema, criterioCobranca, dataCancelamento.Year, dataCancelamento, exercicioLimiteDescontoEmpresarioIndividual);
            return decimal.Round(valorTotal / TotalMesesAno * (int)eMesCancelamento, TotalCasasDecimais);
        }


        internal decimal CalculaValorAtualizacaoAnuidadeInterrupcaoSemMulta(ProfissionalSistema profissionalSistema, CriterioCobranca criterioCobranca, DateTime dataInicioOperaca,int exercicioCancelamento, EMes eMesCancelamento, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            var valorTotal = CalculaValorAnuidadeSemMulta(profissionalSistema, criterioCobranca, exercicioCancelamento, dataInicioOperaca, exercicioLimiteDescontoEmpresarioIndividual);
            return decimal.Round(valorTotal / TotalMesesAno * (int)eMesCancelamento, TotalCasasDecimais);
        }

        internal decimal CalcularValorAnuidadeDuodecimo(DateTime dataInicioOperacao, ProfissionalSistema profissionalSistema, int exercicioAnuidade, CriterioCobranca criterioCobranca, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            return CalcularValorAnuidadeDuodecimo(CalculaValorAnuidadeIndividualSemMulta(dataInicioOperacao, profissionalSistema, exercicioAnuidade, criterioCobranca, exercicioLimiteDescontoEmpresarioIndividual), dataInicioOperacao);
        }

        internal decimal CalcularValorAnuidadeDuodecimo(decimal valor, DateTime dataInicioOperacao)
        {
            //13: doze meses mais 1 para complementar a subtração, exemplo em janeiro: 13 - 1 = 12 meses de duodécimo
            var qtdDuodecimo = 13 - dataInicioOperacao.Month;
            var valorDuodecimo = valor / TotalMesesAno * qtdDuodecimo;

            return decimal.Round(valorDuodecimo, TotalCasasDecimais);
        }

        public bool TodasAsAnuidadesAnterioresForamIncuidasNaRenegociacao(IEnumerable<Titulo> anuidadesDeOrigem, IEnumerable<AnuidadeProfissional> anuidadesASeremRenegociadas)
        {
            return anuidadesASeremRenegociadas.Any() && anuidadesASeremRenegociadas.All(ar => anuidadesDeOrigem.Any(to => to.TituloID == ar.TituloID));
        }

        internal void VerificaSeTodasAsAnuidadesAnterioresForamIncuidasNaRenegociacao(IEnumerable<Titulo> anuidadesDeOrigem, IEnumerable<AnuidadeProfissional> anuidadesASeremRenegociadas)
        {
            if (!TodasAsAnuidadesAnterioresForamIncuidasNaRenegociacao(anuidadesDeOrigem, anuidadesASeremRenegociadas))
                AdicionarQuebraDeRegra("Todas as anuidades a serem renegociadas, devem ser adicionadas na renegociação!");
        }

        internal bool VerificaSePodeGerarCobranca()
        {
            var exercicioLimiteMaximo = Today.AddYears(-1).Year;
            //var exercicioLimiteMinimo = Today.AddYears(-2).Year;

            if (Ano > exercicioLimiteMaximo) AdicionarQuebraDeRegra($"Não é permitido gerar cobrança para o exercício maior que {exercicioLimiteMaximo}!");

            //if (Ano < exercicioLimiteMinimo)
            //    AdicionarQuebraDeRegra($"Não é permitido gerar cobrança para o exercício menor que {exercicioLimiteMinimo}!");

            if (!AnuidadeEmAbertoSemPagamento) AdicionarQuebraDeRegra("Não é permitido cobrança para anuidades com pagamento!");

            EstaComSituacao(ESituacaoAnuidade.ATIVA);
            return EhValido;
        }

        public void AdicionarParcela(AnuidadeProfissionalParcela parcela)
        {
            parcela.AnuidadeProfissional = this;

            if (parcela.EstadoValido())
            {
                Parcelas.Add(parcela);
                return;
            }

            AdicionarQuebrasDeRegra(parcela.ObterMensagens());
        }

        internal void CancelarParcela(AnuidadeProfissionalParcela parcela, int usuarioID)
        {
            parcela.Cancelar(usuarioID);
        }

        internal void BaixarManual(AnuidadeProfissionalParcela parcela, int usuarioID, DateTime dataPagamento, decimal valorPago)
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

        public void EstaComSituacao(ESituacaoAnuidade situacaoAnuidade)
        {
            if (SituacaoValorID == situacaoAnuidade) return;

            AdicionarQuebraDeRegra($"Anuidade está {SituacaoValorID.Descricao()}!");
        }

        public DateTime? ObterDataDePagamentoParaRenovacaoDoTerco(ProfissionalSistema profissionalSistema, int exercicio, DateTime dataLimite)
        {
            if (profissionalSistema.AnuidadesProfissionalValidas.Any(x => x.Ano == exercicio && x.QuitouTodasAsParcelas && x.ParcelasValidas.Any() && ParcelasValidas.Last().DataPagamento <= dataLimite))
                return profissionalSistema.AnuidadesProfissionalValidas.LastOrDefault(x => x.Ano == exercicio)?.ParcelasValidas.LastOrDefault(x => x.DataPagamento != null && x.DataPagamento <= dataLimite)?.DataPagamento;

            return null;
        }

        /// <summary>
        /// Atualiza os campos TotalParcelasPagas, DataPagamento, SituacaoPagamentoValorID
        /// </summary>
        internal void AtualizarCamposDependentesDasParcelas()
        {
            TotalParcelas = ParcelasValidas.Count();
            EhParcelamento = TotalParcelas > 1;
            TotalParcelasPagas = ParcelasValidas.Where(p => p.ParcelaEstaPaga).GroupBy(p => p.NumeroParcela).Count();
            DataPagamento = ParcelasValidas.Any(p => p.ParcelaEstaPaga) ? ParcelasValidas.Where(p => p.ParcelaEstaPaga).Select(p => p.DataPagamento ?? MinValue).Max() : (DateTime?)null;
            SituacaoPagamentoValorID = TotalParcelasPagas == TotalParcelas ? ESituacaoPagamento.Quite : ESituacaoPagamento.Aberto;
        }

        /// <summary>
        /// Atualiza os campos TotalParcelasPagas, DataPagamento, SituacaoPagamentoValorID, UsuarioAtualizacaoID, DataAtualizacao
        /// </summary>
        internal void AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(int usuarioID)
        {
            AtualizarCamposDependentesDasParcelas();
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        internal void AtualizarAnuidadeEnviadaAoConfea(string mensagem, ESituacaoPagamento situacaoPagamentoValorID, int usuarioID)
        {
            SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Enviada;
            SituacaoPagamentoValorID = situacaoPagamentoValorID;
            DataEnvioRecebimento = Now;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
            LogsTransmissaoConfea.Add(new AnuidadeProfissionalLogTransmissaoConfea(this, mensagem, true));
        }

        public void InformarQuantidadeDuodecimoEDataSolicitacao(int quantidade, DateTime dataSolicitacao)
        {
            QuantidadeDuodecimo = quantidade;
            DataSolicitacao = dataSolicitacao;

            ValidarQuantidadeDuodecimoEDataSolicitacao();
        }

        public void VerificaSeParcelasDaAnuidadeProfissionalEstaoComSituacaoBaixadas(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, List<int> parcelasJaPagas)
        {
            var parcelas = new List<AnuidadeProfissionalParcela>();
            solicitacaoBaixaAnuidade.Anuidades.ToList().ForEach(a =>
            {
                parcelas.AddRange(a.ParcelasValidas.Where(p => parcelasJaPagas.Any(x => x == p.NumeroParcela)));
            });

            if (!parcelas.Any() || parcelas.Any(p => !p.ParcelaEstaPaga))
                AdicionarQuebraDeRegra($"A(s) parcela(s) {string.Join(",", parcelasJaPagas)} não foi(ram) baixada(s)!");
        }

        internal void VerificaSeAnuidadesPodemSerCanceladasAoDeferir(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade)
        {
            var anuidades = solicitacaoBaixaAnuidade.ProfissionalSistema.AnuidadesProfissionalValidas.Where(a => solicitacaoBaixaAnuidade.Anos.Any(ano => ano.Ano == a.Ano)).ToList();

            if (anuidades.Any(a => a.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Recebida))
                AdicionarQuebraDeRegra($"A(s) anuidade(s) {string.Join(",", anuidades.Select(a => a.Ano))} não podem ser aprovada(s), pois a(s) anuidade(s) {string.Join(",", anuidades.Where(a => a.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Recebida).Select(a => a.Ano))} foi(ram) recebida(s) do Confea, a solicitação deve ser arquivada!");

            if (anuidades.Any(a => a.ParcelasValidas.Any(p => p.SituacaoBaixaValorID.HasValue && p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO)))
                AdicionarQuebraDeRegra($"A(s) anuidade(s) {string.Join(",", anuidades.Select(a => a.Ano))} não podem ser aprovada(s), pois existe(m) pagamento(s) na(s) anuidade(s) {string.Join(",", anuidades.Where(a => a.ParcelasValidas.Any(p => p.SituacaoBaixaValorID.HasValue && p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO)).Select(a => a.Ano))} , a solicitação deve ser arquivada!");

            if (anuidades.Any(a => !a.QuitouTodasAsParcelas && a.Titulo != null && a.Titulo.Movimentos.Any(m => m.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)))
                AdicionarQuebraDeRegra($"A(s) anuidade(s) {string.Join(",", anuidades.Select(a => a.Ano))} não podem ser aprovada(s), pois existe(m) pagamento(s) a menor na(s) anuidade(s) {string.Join(",", anuidades.Where(a => !a.QuitouTodasAsParcelas && a.Titulo != null && a.Titulo.Movimentos.Any(m => m.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)).Select(a => a.Ano))} , a solicitação deve ser arquivada!");

            if (anuidades.Any(a => a.ParcelasValidas.Any(p => !string.IsNullOrWhiteSpace(p.NossoNumero))))
                AdicionarQuebraDeRegra($"A(s) anuidade(s) {string.Join(",", anuidades.Select(a => a.Ano))} não podem ser aprovada(s), pois a(s) anuidade(s) {string.Join(",", anuidades.Where(a => a.ParcelasValidas.Any(p => !string.IsNullOrWhiteSpace(p.NossoNumero))).Select(a => a.Ano))} foi(ram) recebida(s) do sistema legado, a solicitação deve ser arquivada!");
        }

        internal void VerificaSeAnuidadesSaoDeRenegociacao(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade)
        {
            var anuidades = solicitacaoBaixaAnuidade.ProfissionalSistema.AnuidadesProfissionalValidas.Where(a => solicitacaoBaixaAnuidade.Anos.Any(ano => ano.Ano == a.Ano) && a.Titulo != null && a.Titulo.EhRenegociacao).ToList();

            if (!anuidades.Any()) return;

            AdicionarQuebraDeRegra($"A(s) anuidade(s) {string.Join(",", anuidades.Select(a => a.Ano))} é(são) de renegociação, por favor cancele a renegociação para poder realizar a aprovação!");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoAnuidade situacao) 
        { 
            if(SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A anuidade não está {situacao.Descricao()}!");
        }

        public ETipoAnuidade ObterTipoAnuidadeValorID(Titulo titulo)
        {
            var tipoAnuidade = ETipoAnuidade.Integral;

            if (!titulo.Solicitacoes.Any()) return tipoAnuidade;

            var servicoAnuidadePessoaFisica = (EServicoAnuidadePessoaFisica)titulo.Solicitacoes.First().ServicoID;

            if (new[]
            {
                EServicoAnuidadePessoaFisica.Registro,
                EServicoAnuidadePessoaFisica.Registro_Definitivo__________Diplomados_no_exterior
            }.Contains(servicoAnuidadePessoaFisica))
            {
                tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;
            }
            else if (new[]
            {
                EServicoAnuidadePessoaFisica.Inclusão_de_Novo_Título,
                EServicoAnuidadePessoaFisica.Prorrogação_da_Validade_de_Registro_Provisório,
                EServicoAnuidadePessoaFisica.Conversão_de_Registro_Provisório_para_Registro_Definitivo,
            }.Contains(servicoAnuidadePessoaFisica))
            {
                tipoAnuidade = ETipoAnuidade.Complementar;
            }
            else if (EServicoAnuidadePessoaFisica.Interrupção_de_Registro == servicoAnuidadePessoaFisica)
            {
                tipoAnuidade = ETipoAnuidade.Proporcional_de_Interrupção;
            }
            else if (EServicoAnuidadePessoaFisica.Reabilitação_do_Registro_Definitivo_____validade_________ == servicoAnuidadePessoaFisica)
            {
                tipoAnuidade = ETipoAnuidade.Proporcional_de_Reabilitação;
            }

            return tipoAnuidade;
        }

        internal void GerarParcelas(Titulo titulo)
        {
            foreach (var parcela in titulo.GuiasAtivas.GroupBy(g => g.NumeroParcela))
            {
                AdicionarParcela(new AnuidadeProfissionalParcela(titulo.ObterGuiasAtivasPorExercicioEParcela(Ano, parcela.Key).ToList()));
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

        public bool PodeImprimir()
        {
            return Titulo != null
                && SituacaoValorID == ESituacaoAnuidade.ATIVA
                && !QuitouTodasAsParcelas
                && Titulo.GuiasAtivas.Any()
                && (Titulo.PodeEmitirSegundaViaParcelamentoDeAnuidade() || Titulo.PodeGerar2ViaAnuidadeProporcional() || Titulo.PermiteAtualizacaoDeTituloDeAnuidade()
                                                                        || Titulo.GuiasAtivas.Any(g => g.Boleto != null
                                                                                                       && (g.Boleto.PermiteImpressaoBoletoAnuidade() || g.Boleto.PodeGerarBoletoResidualAnuidade() || g.Boleto.PodeCancelarBoletoResidual()
                                                                                                           || g.Boleto.PodeEmitirSegundaViaAnuidade() || g.Boleto.PodeEmitirSegundaViaParcelamentoDeAnuidade())));
        }

        public bool PermiteGerarBoletoPorGuias()
        {
            return Titulo != null
                   && SituacaoValorID == ESituacaoAnuidade.ATIVA
                   && !QuitouTodasAsParcelas
                   && ParcelasValidas.Any(x => x.PermiteGerarBoletoPorGuias());

        }

        public bool PermiteGerarSegundaViaProporcionalInterrupcao()
        {
            return TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Interrupção
                   && Titulo != null
                   && ParcelasValidas.Any(x => !x.ParcelaEstaPaga)
                   && (!Titulo.GuiasAtivas.Any() || Titulo.GuiasAtivas.Any(x => x.EstaVencida() && x.SaldoGuia > 0))
                       && !ProfissionalSistema.AnuidadesProfissionalValidasQueNaoEstaoNaDivida.Any(x => x.Ano < Ano && x.NaoQuitouNenhumaParcela);
        }

        public bool PermitePrescrever() {

            return SituacaoValorID == ESituacaoAnuidade.ATIVA && !QuitouTodasAsParcelas &&
                ObterDataVencimento().CalcularPrazoPrescricional() < Today;
        }

        internal void AtivarPelaRecuperacaoCredito(int usuarioID)
        {
            AtribuirSituacaoUsuarioDataAtualizacao(ESituacaoAnuidade.ATIVA, usuarioID);
            foreach (var parcela in Parcelas.Where(p => p.SituacaoValorID == ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO))
            {
                parcela.AtribuirSituacaoUsuarioDataAtualizacao(ESituacaoAnuidade.ATIVA, usuarioID);
            }
        }

        internal bool PodeConcederDesconto10Ou5PorCento(ProfissionalSistema profissionalSistema, CriterioCobranca criterioCobranca, DateTime periodo, int exercicioGerarAnuidade, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            //Descontos não são acumulativos
            return PodeConcederDesconto10Ou5PorCento(profissionalSistema, periodo, exercicioGerarAnuidade, exercicioLimiteDescontoEmpresarioIndividual) && criterioCobranca.ExisteDescontoNoPeriodo(periodo);
        }

        public bool PodeConcederDesconto10Ou5PorCento(ProfissionalSistema profissionalSistema, DateTime periodo, int exercicioGerarAnuidade, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            //Descontos não são acumulativos
            return !profissionalSistema.TemDescontoPorIdadeOuTempoDeContribuicaoOuDoencaGrave(exercicioGerarAnuidade) && !profissionalSistema.TemDescontoPorSerSocioDeEmpresaEireliComAnuidadeQuite(exercicioGerarAnuidade, periodo, exercicioLimiteDescontoEmpresarioIndividual);
        }

        public ESituacaoPagamento ObterSituacaoPagamentoParaEnvioAoCONFEA()
        {
            return QuitouTodasAsParcelas && ParcelasValidas.All(p => p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO || p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && !string.IsNullOrWhiteSpace(p.NossoNumero)) ? ESituacaoPagamento.Quite : ESituacaoPagamento.Aberto;
        }

        internal decimal CalculaValorAnuidadeDuodecimo(ProfissionalSistema profissional, CriterioCobranca criterioCobranca, DateTime dataGeracao, EMes mesReferencia, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            var valorTotal = CalculaValorAnuidadeIndividualSemMulta(dataGeracao, profissional, criterioCobranca.AnoReferencia, criterioCobranca, exercicioLimiteDescontoEmpresarioIndividual);
            var valorRecalculado = valorTotal / TotalMesesAno * DiferencaDeMesesParaCalculoAnuidadeRegistro(mesReferencia);

            return decimal.Round(valorRecalculado, TotalCasasDecimais);
        }

        public int DiferencaDeMesesParaCalculoAnuidadeRegistro(EMes mesReferencia)
        {
            var diferencaMeses = TotalMesesAno;

            // ex. janeiro paga 12 meses (integral); julho paga 6; dezembro paga 1 mes; (conta o mes atual também)
            if (!new[] { EMes.JANEIRO }.Contains(mesReferencia)) diferencaMeses = diferencaMeses - mesReferencia.ToInt32() + 1;

            return diferencaMeses;
        }

        internal bool TipoAnuidadeEhPrimeiraAnuidadeOuProporcionalReabilitacao()
        {
            return new[] { ETipoAnuidade.Primeira_Anuidade, ETipoAnuidade.Proporcional_de_Reabilitação }.Contains(TipoAnuidadeValorID);
        }

        internal bool EhDoTipoIntegral()
        {
            return TipoAnuidadeValorID == ETipoAnuidade.Integral;
        }

        internal bool EhDoTipo(ETipoAnuidade tipo)
        {
            return TipoAnuidadeValorID == tipo;
        }

        private decimal CalculaValorAnuidadeRegistro(ProfissionalSistema profissionalSistema, CriterioCobranca criterioAtual, CriterioCobranca criterioOriginal, DateTime dataGeracao, EMes mesReferencia, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            var valorTotal = CalculaValorAnuidadeDuodecimo(profissionalSistema, criterioAtual, dataGeracao, mesReferencia, exercicioLimiteDescontoEmpresarioIndividual);

            if (profissionalSistema.DiferencaEntreDataSolicitacaoRegistroComDataColacaoMaisAntigaEhMenorOuIgual180Dias() && PodeConcederDesconto10Ou5PorCento(profissionalSistema, dataGeracao, criterioAtual.AnoReferencia, exercicioLimiteDescontoEmpresarioIndividual))
                valorTotal -= criterioOriginal?.CalculaValorDeDesconto(EAcrescimoDecrescimo.Desconto_recém___formado, valorTotal, dataGeracao) ?? criterioAtual.CalculaValorDeDesconto(EAcrescimoDecrescimo.Desconto_recém___formado, valorTotal, dataGeracao);

            return decimal.Round(valorTotal, TotalCasasDecimais);
        }
        private decimal CalculaValorAnuidade(DateTime dataInicioOperacao, ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, CriterioCobranca criterioCobranca, bool comValorRenegociacao, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            var valorAnuidade = criterioCobranca.Valor ?? 0;

            if (criterioCobranca.ExisteMultaNoPeriodo(dataInicioOperacao))
                valorAnuidade += criterioCobranca.CalcularValorMulta(valorAnuidade, dataInicioOperacao);

            valorAnuidade = CalcularValorAnuidade10PorCento(criterioCobranca, profissionalSistema, valorAnuidade, exercicioGerarAnuidade, dataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual);

            if (comValorRenegociacao && profissionalSistema.PossuiAnuidadeExercicioAnteriorEmAbertoGeradaPeloCreaQueNaoEstaNaDividaAtiva(dataInicioOperacao.Year))
                valorAnuidade += CalcularValorAnuidadeRenegociacao(profissionalSistema, criterioCobranca, dataInicioOperacao.Year, dataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual);

            return decimal.Round(valorAnuidade, TotalCasasDecimais);
        }
        private bool PodeCancelar()
        {
            if (SituacaoValorID == ESituacaoAnuidade.CANCELADA)
            {
                AdicionarMensagem("Anuidade já foi cancelada", ETipoMensagem.INFORMATIVO);
                return false;
            }

            if (!ParcelasValidas.Any(x => x.ParcelaEstaPaga)) return EhValido;

            AdicionarMensagem("Já existe pagamento para esta anuidade, portanto não pode ser cancelada", ETipoMensagem.INFORMATIVO);
            EhValido = false;
            return EhValido;
        }
        private void VerificaSePodeAtribuirSituacaoEmRecuperacaoCredito()
        {
            if (EstaVinculadaRecuperacaoCreditoValida()) return;

            AdicionarQuebraDeRegra($"A anuidade do exercício {Ano} não está vinculada a uma Recuperação de Crédito!");
        }

        private void VerificaSePodeAtribuirSituacaoPrescrita()
        {
            VerificaSeEstaComSituacao(ESituacaoAnuidade.ATIVA);            

            if (ObterDataVencimento().CalcularPrazoPrescricional() > Today)
                AdicionarQuebraDeRegra($"A anuidade do exercício {Ano} não está {ESituacaoAnuidade.PRESCRITA.Descricao()}, pois seu vencimento ocorre em {ObterDataVencimento().CalcularPrazoPrescricional().DateToStr()}!");

            if(QuitouTodasAsParcelas)
                AdicionarQuebraDeRegra($"A anuidade do exercício {Ano} está Quite!");

            if (ParcelasValidas.Any(x => x.BoletoID.HasValue && x.Boleto.EstaValidoParaPagamento()))
                AdicionarQuebraDeRegra($"A anuidade do exercício {Ano} possui boleto que não está vencido!");

            ProfissionalSistema.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaParaExercicio(Ano);
            ProfissionalSistema.VerificaSePossuiDividaAtivaValidaParaExercicio(Ano);
            if (!ProfissionalSistema.EhValido)
                AdicionarQuebrasDeRegra(ProfissionalSistema.ObterMensagens());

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
            foreach (var parcela in ParcelasValidas)
                parcela.ConfiguraBaixaAutomaticaPorBoleto(usuarioID);
        }
        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private void InformarSituacaoDataUsuarioCadastro(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoAnuidade.ATIVA;
        }

       
    }
}