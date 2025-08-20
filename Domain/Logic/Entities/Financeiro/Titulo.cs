namespace Domain.Logic.Entities.Financeiro
{
    using Administracao;
    using Anuidade;
    using Architecture;
    using Art;
    using Atendimento;
    using Autenticacao;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Fiscalizacao.Auto;
    using FluentDateTime;
    using Processo.AutoInfracao.Julgamento;
    using RecuperacaoCredito;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Services.Description;
    using static System.DateTime;
    public partial class Titulo : BaseEntity
    {
        private const int parcelaUnica = 1;

        public Titulo() { }

        public Titulo(ETipoTitulo tipoTitulo, ETipoCriterioCobranca tipoCriterioCobrancaID, int pessoaID, decimal valorTotal, DateTime dataVencimento, int usuarioCadastroID, int? faixaReferenciaPrimaryKeyID = null, int totalParcelas = 1)
        {
            TipoTituloValorID = tipoTitulo;
            PessoaID = pessoaID;
            TipoCriterioCobrancaID = (int)tipoCriterioCobrancaID;
            Valor = valorTotal;
            Saldo = valorTotal;
            DataVencimento = dataVencimento;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoTitulo.ATIVO;
            FaixaReferenciaPrimaryKeyID = faixaReferenciaPrimaryKeyID;
            GeradoManual = false;
            TotalParcelas = totalParcelas;
            UsuarioCadastroID = usuarioCadastroID;
        }

        public Titulo(ETipoTitulo tipoTitulo, ETipoCriterioCobranca tipoCriterioCobrancaID, int pessoaID, decimal valorTotal, DateTime dataVencimento, int naturezaFinanceiraID, int usuarioCadastroID)
        {
            TipoTituloValorID = tipoTitulo;
            PessoaID = pessoaID;
            TipoCriterioCobrancaID = (int)tipoCriterioCobrancaID;
            Valor = valorTotal;
            Saldo = valorTotal;
            DataVencimento = dataVencimento;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoTitulo.ATIVO;
            NaturezaFinanceiraID = naturezaFinanceiraID;
            GeradoManual = false;
            TotalParcelas = 1;
            UsuarioCadastroID = usuarioCadastroID;
        }

        public int TituloID { get; set; }
        public ETipoTitulo TipoTituloValorID { get; set; }

        public int PessoaID { get; set; }
        public int? ServicoID { get; set; }
        public int TipoCriterioCobrancaID { get; set; }
        public decimal Valor { get; set; }
        public decimal Saldo { get; set; }
        public int? RestricaoID { get; set; }

        #region Somente preenchido quando for título gerado manualmente, pq não gera guia
        public int? NaturezaFinanceiraID { get; set; }
        public int? DebitoPlanoContasContabilID { get; set; }
        public int? CreditoPlanoContasContabilID { get; set; }
        #endregion

        public int TotalParcelas { get; set; }
        public string Observacao { get; set; }
        public string MensagemBoleto { get; set; }
        public long? FaixaReferenciaPrimaryKeyID { get; set; }
        public DateTime? DataVencimento { get; set; }
        public ESituacaoTitulo SituacaoValorID { get; set; }
        public bool GeradoManual { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Servico Servico { get; set; }
        public virtual Restricao Restricao { get; set; }
        public virtual Pessoa Pessoa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual PlanoContasContabil CreditoPlanoContasContabil { get; set; }
        public virtual PlanoContasContabil DebitoPlanoContasContabil { get; set; }
        public virtual NaturezaFinanceira NaturezaFinanceira { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual TipoCriterioCobranca TipoCriterioCobranca { get; set; }

        public virtual ICollection<Guia> Guias { get; set; } = new List<Guia>();
        public virtual ICollection<TituloMovimento> Movimentos { get; set; } = new List<TituloMovimento>();
        public virtual ICollection<Titulo> TitulosOrigem { get; set; } = new List<Titulo>();
        public virtual ICollection<Titulo> TitulosDestino { get; set; } = new List<Titulo>();
        public virtual ICollection<Art> Arts { get; set; } = new List<Art>();
        public virtual ICollection<Solicitacao> Solicitacoes { get; set; } = new List<Solicitacao>();
        public virtual ICollection<AnuidadeProfissional> AnuidadesProfissional { get; set; } = new List<AnuidadeProfissional>();
        public virtual ICollection<AnuidadeEmpresa> AnuidadesEmpresa { get; set; } = new List<AnuidadeEmpresa>();
        public virtual ICollection<AutoInfracao> AutosInfracao { get; set; } = new List<AutoInfracao>();
        public virtual ICollection<ProcessoAIJulgamento> JulgamentosProcessoAI { get; set; } = new List<ProcessoAIJulgamento>();
        public virtual ICollection<RecuperacaoCredito> RecuperacoesCreditos { get; set; } = new List<RecuperacaoCredito>();

        public IEnumerable<AnuidadeProfissional> AnuidadesProfissionalAtivas => AnuidadesProfissional.Where(a => a.SituacaoValorID == ESituacaoAnuidade.ATIVA);
        public IEnumerable<AnuidadeEmpresa> AnuidadesEmpresaAtivas => AnuidadesEmpresa.Where(a => a.SituacaoValorID == ESituacaoAnuidade.ATIVA);
        public ETipoCriterioCobranca EnumTipoCriterioCobrancaID => (ETipoCriterioCobranca)TipoCriterioCobrancaID;
        public IEnumerable<Guia> GuiasComSituacao(ESituacaoGuia situacaoGuia) => Guias.Where(g => g.SituacaoValorID == situacaoGuia);
        public IEnumerable<Guia> GuiasAtivas => GuiasComSituacao(ESituacaoGuia.ATIVO);
        public IEnumerable<Guia> GuiasValidasParaBaixaManual => Guias.Where(g => g.GuiaPodeSerBaixadaManualmente);
        public IEnumerable<Guia> GuiasAtivasPorTipoAcrescimoDecrescimo(EAcrescimoDecrescimo tipoAcrescimoDecrescimo) => GuiasAtivas.Where(x => x.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID == tipoAcrescimoDecrescimo);
        public bool EhRenegociacaoComMaisDeUmExercicio => TitulosOrigem.Any() && TitulosOrigem.Count > parcelaUnica;
        public bool PermiteImpressaoBoleto => SituacaoValorID == ESituacaoTitulo.ATIVO && Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO) && DataVencimento <= Now && Saldo > 0;
        public bool PermiteImpressao2ªViaBoleto => DataVencimento < Now && Saldo > 0 && SituacaoValorID == ESituacaoTitulo.ATIVO;
        public decimal ValorPagoSemDesconto => Movimentos.Where(m => m.TipoBaixaValorID != ETipoBaixaTitulo.Desconto).Sum(x => x.Valor);
        public decimal ValorPagoComDesconto => Movimentos.Sum(m => m.Valor);
        public decimal ValorPagoComArquivoDeRetornoSemDesconto => Movimentos.Where(m => ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO == m.SituacaoValorID && m.TipoBaixaValorID != ETipoBaixaTitulo.Desconto).Sum(x => x.Valor);
        public decimal ValorPagoComArquivoDeRetornoComDesconto => MovimentosComBaixaAutomatica.Sum(m => m.Valor);
        public decimal TotalParticionadoCrea => MovimentosComBaixaAutomatica.Sum(m => m.ValorParticionadoCrea ?? 0);
        public bool TituloEstaQuitado => Saldo <= 0 && ValorPagoComDesconto >= Valor;
        public bool EhRenegociacao => new[] { ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior, ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico, ETipoCriterioCobranca.Renegociação_Anuidade_PJ, ETipoCriterioCobranca.Renegociação_Primeira_Anuidade_PF________Nível_Superior, ETipoCriterioCobranca.Renegociação_Primeira_Anuidade_PF________Nível_Técnico, ETipoCriterioCobranca.Renegociação_Primeira_Anuidade_PJ }.Contains(EnumTipoCriterioCobrancaID);
        public bool EhParcelamento => TotalParcelas > parcelaUnica;
        public IEnumerable<TituloMovimento> MovimentosComBaixaAutomatica => Movimentos.Where(m => ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO == m.SituacaoValorID);
        public IEnumerable<TituloMovimento> MovimentosComBaixaOnline => Movimentos.Where(m => ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE == m.SituacaoValorID);
        public IEnumerable<Titulo> TitulosOrigemAtivos => TitulosOrigem.Where(to => to.SituacaoValorID == ESituacaoTitulo.ATIVO);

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

            return movimentos.OrderBy(x => x.DataPagamento.Value).Select(x => x.DataPagamento.Value).Max();
        }

        public int ObterExercicioDaDataDeVencimentoDoTitulo()
        {
            return DataVencimento.Value.Year;
        }

        public bool PermiteCancelamentoPelaManutencao()
        {
            return SituacaoValorID == ESituacaoTitulo.ATIVO && !EhRenegociacao && NaoPossuiPagamentoParaCancelamento();
        }

        private bool NaoPossuiPagamentoParaCancelamento()
        {
            return !Movimentos.Any() || Movimentos.All(m => !new[] { ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO }.Contains(m.SituacaoValorID)) && ValorPagoComDesconto == 0;
        }

        public bool PermiteAtivar()
        {
            return SituacaoValorID == ESituacaoTitulo.CANCELADO && Saldo <= 0;
        }

        public bool PermiteBaixaManual()
        {
            return SituacaoValorID == ESituacaoTitulo.ATIVO && Saldo > 0 && (!Guias.Any() || GuiasValidasParaBaixaManual.Any());
        }

        public bool ParcelaNumeroEstaBaixadaPorRetornoOnLineOuAutomatica(int numero)
        {
            return GuiasAtivas.Where(x => x.NumeroParcela == numero).Any(p =>
                p.PossuiBaixaComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) ||
                p.PossuiBaixaComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE));
        }

        public decimal ValorMenosDesconto()
        {
            return ValorMenosDesconto(Now);
        }

        public decimal ValorMenosDesconto(DateTime dataVencimento)
        {
            return decimal.Round(Valor - ValorDesconto(dataVencimento), 2);
        }

        private decimal ValorDesconto(DateTime dataVencimento)
        {
            return Guias.Where(x => x.SituacaoValorID == ESituacaoGuia.ATIVO && x.DataVencimento >= dataVencimento.Date).Sum(x => x.ValorDesconto ?? 0);
        }

        internal bool TituloEhAutoInfracao()
        {
            return Enum.IsDefined(typeof(ETipoCriterioCobrancaAutoInfracaoPF), TipoCriterioCobrancaID) || Enum.IsDefined(typeof(ETipoCriterioCobrancaAutoInfracaoPJ), TipoCriterioCobrancaID);
        }

        public bool PossuiPagamentoComBaixaAutomatica()
        {
            return MovimentosComBaixaAutomatica.Any();
        }

        public bool PossuiPagamentoComBaixaOnline()
        {
            return MovimentosComBaixaOnline.Any();
        }

        public decimal ObterSaldoDevedor()
        {
            if (PossuiPagamentoComBaixaAutomatica()) return Valor - ValorPagoComArquivoDeRetornoComDesconto;

            return Valor;
        }

        internal DateTime? ObterUltimaDataCreditoArquivoDeRetorno()
        {
            return MovimentosComBaixaAutomatica.LastOrDefault()?.DataCredito;
        }

        internal bool AdicionarGuia(Guia guia)
        {
            return AdicionarGuia(guia, Today);
        }

        internal bool AdicionarGuia(Guia guia, DateTime dataAtual)
        {
            if (!guia.EstadoValido(dataAtual))
            {
                AdicionarQuebrasDeRegra(guia.ObterMensagens());
                return EhValido;
            }

            Guias.Add(guia);
            return true;
        }

        public bool TodosOsTitulosDeOrigemEstaoComASituacao(ESituacaoTitulo situacaoTitulo)
        {
            return TitulosOrigem.All(to => to.SituacaoValorID == situacaoTitulo);
        }

        public bool TitulosDeOrigemPossuiTituloComExercicio(int exercicio)
        {
            return TitulosOrigem.Any(to => to.DataVencimento.Value.Year == exercicio);
        }

        public bool PossuiGuiasComASituacao(ESituacaoGuia situacaoGuia)
        {
            return Guias.Any(g => g.SituacaoValorID == situacaoGuia);
        }

        public void Cancelar(int usuarioID)
        {
            if (!ValidaCancelamento()) return;

            foreach (var guia in GuiasAtivas)
            {
                guia.Cancelar(usuarioID);
                if (guia.EhValido) continue;

                AdicionarQuebrasDeRegra(guia.ObterMensagens());
            }

            if (!EhValido) return;

            AtualizarSituacao(ESituacaoTitulo.CANCELADO, usuarioID);
        }

        internal void CancelarTituloCancelandoGuiasSemPagamento(int usuarioID)
        {
            CancelarGuiasSemPagamento(usuarioID);
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoTitulo.CANCELADO, usuarioID);
        }

        internal void CancelarGuiasSemPagamento(int usuarioID)
        {
            CancelarGuiasSemPagamento(0, usuarioID);
        }
        internal void CancelarGuiasSemPagamento(int exercicio, int usuarioID)
        {
            var guias = exercicio > 0 ? ObterGuiasAtivasPorExercicio(exercicio) : GuiasAtivas;

            foreach (var guia in guias.Where(x => !x.Movimentos.Any() || x.Movimentos.All(m => m.SituacaoValorID != ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)))
            {
                guia.Cancelar(usuarioID);
                if (guia.EhValido) continue;

                AdicionarQuebrasDeRegra(guia.ObterMensagens());
            }
        }

        internal void Ativar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoTitulo.ATIVO) return;

            AtualizarSituacao(ESituacaoTitulo.ATIVO, usuarioID);
            TitulosOrigem.ToList().ForEach(titulo =>
            {
                titulo.AnuidadesEmpresaAtivas.ToList().ForEach(anuidade => anuidade.Cancelar(usuarioID));
                titulo.AnuidadesProfissionalAtivas.ToList().ForEach(anuidade => anuidade.Cancelar(usuarioID));
                titulo.Substituir(usuarioID);
            });
        }

        internal void Substituir(int usuarioID)
        {
            if (!ValidaSubstituicao()) return;

            AtualizarSituacao(ESituacaoTitulo.SUBSTITUÍDO, usuarioID);

            foreach (var guia in Guias)
            {
                guia.Cancelar(usuarioID);
                if (guia.EhValido) continue;

                AdicionarQuebrasDeRegra(guia.ObterMensagens());
            }
        }

        public bool EstaComASituacao(ESituacaoTitulo situacaoTitulo)
        {
            return SituacaoValorID == situacaoTitulo;
        }

        internal bool ValidaCancelamento()
        {
            if (SituacaoValorID == ESituacaoTitulo.CANCELADO)
                AdicionarMensagem($"Título {EnumTipoCriterioCobrancaID.Descricao()} já foi cancelado!", ETipoMensagem.INFORMATIVO);

            if (!NaoPossuiPagamentoParaCancelamento())
                AdicionarQuebraDeRegra($"Já existe pagamento para este Título {EnumTipoCriterioCobrancaID.Descricao()} portanto não pode ser cancelado!");

            return EhValido;
        }

        internal bool ValidaSubstituicao()
        {
            if (SituacaoValorID == ESituacaoTitulo.SUBSTITUÍDO) AdicionarMensagem($"Título {EnumTipoCriterioCobrancaID.Descricao()}  já foi substituido!", ETipoMensagem.AVISO);

            if (!MovimentosComBaixaAutomatica.Any()) return EhValido;

            AdicionarQuebraDeRegra($"Já existe pagamento para este Título {EnumTipoCriterioCobrancaID.Descricao()} portanto não pode ser substituido!");
            return EhValido;
        }

        internal void VerificaSeTodosOsTitulosDeOrigemEstaoComASituacao(ESituacaoTitulo situacaoTitulo)
        {
            if (TodosOsTitulosDeOrigemEstaoComASituacao(situacaoTitulo)) return;

            AdicionarQuebraDeRegra($"Todos os titulos de origem devem estar com a situação de {situacaoTitulo.Descricao()}!");
        }

        internal void VerificaSeTodasAsGuiasDosTitulosDeOrigemEstaoComASituacaoDiferenteAtiva()
        {
            if (!TitulosOrigem.Any(to => to.GuiasAtivas.Any())) return;

            AdicionarQuebraDeRegra("Todos as guias dos titulos de origem devem estar com a situação de CANCELADA!");
        }

        public void VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas()
        {
            if (OValorDoTituloEIgualASomaDosValoresDasGuiasAtivas()) return;

            AdicionarQuebraDeRegra($"O valor de {Valor:C} não corresponde a somatória das guias {GuiasAtivas.Sum(g => g.Valor):C}!");
        }

        internal void VerificaSeTituloDeRenegociacaoPossuiTitulosDeOrigem()
        {
            if (!EhRenegociacao || TitulosOrigem.Any()) return;

            AdicionarQuebraDeRegra($"Título de {EnumTipoCriterioCobrancaID.Descricao()} não possui títulos de origem!");
        }

        public void VerificaSeTituloEstaComASituacao(ESituacaoTitulo situacaoTitulo)
        {
            if (EstaComASituacao(situacaoTitulo)) return;

            AdicionarQuebraDeRegra($"Título não está com a situação {situacaoTitulo.Descricao()}!");
        }

        internal void RecalcularDiferencaEntreGuiasEValorDoTitulo()
        {
            RecalcularDiferencaEntreGuiasEValorDoTitulo(Now);
        }

        internal void RecalcularDiferencaEntreGuiasEValorDoTitulo(DateTime dataAtual)
        {
            if (GuiasAtivas.Sum(g => g.Valor) > Valor)
            {
                var diferenca = GuiasAtivas.Sum(g => g.Valor) - Valor;

                var guia = GuiasAtivas.FirstOrDefault(g => g.NumeroParcela == parcelaUnica && g.Valor > diferenca && g.EhGuiaPrincipal);

                if (diferenca <= 0 || diferenca >= 5 || guia == null) return;

                guia.Valor -= diferenca;

                if (guia.EstadoValido(dataAtual)) return;
                AdicionarQuebrasDeRegra(guia.ObterMensagens());
            }
            else if (GuiasAtivas.Sum(g => g.Valor) < Valor)
            {
                var diferenca = Valor - GuiasAtivas.Sum(g => g.Valor);

                if (diferenca <= 0 || diferenca >= 5) return;

                GuiasAtivas.First(g => g.NumeroParcela == parcelaUnica && g.EhGuiaPrincipal).Valor += diferenca;
                if (GuiasAtivas.First(g => g.NumeroParcela == parcelaUnica && g.EhGuiaPrincipal).EstadoValido(dataAtual)) return;

                AdicionarQuebrasDeRegra(GuiasAtivas.First(g => g.NumeroParcela == parcelaUnica && g.EhGuiaPrincipal).ObterMensagens());
            }
        }

        public void RecalcularDiferencaEntreGuiasEValor(EAcrescimoDecrescimo tipoAcrescimoDecrescimo, decimal valor)
        {
            RecalcularDiferencaEntreGuiasEValor(GuiasAtivasPorTipoAcrescimoDecrescimo(tipoAcrescimoDecrescimo),valor);
        }

        internal void RecalcularDiferencaEntreGuiasEValorDesconto(IEnumerable<Guia> guias, decimal valor)
        {
            if (!guias.Any()) return;

            var parcela = guias.Min(x => x.NumeroParcela);

            if (guias.Sum(g => g.ValorDesconto) > valor)
            {
                var diferenca = guias.Sum(g => g.ValorDesconto) - valor;

                var guia = guias.FirstOrDefault(g => g.NumeroParcela == parcela && g.ValorDesconto > diferenca);

                if (diferenca <= 0 || diferenca >= 5 || guia == null) return;

                guia.ValorDesconto -= diferenca;

                if (guia.EstadoValido()) return;
                AdicionarQuebrasDeRegra(guia.ObterMensagens());
            }
            else if (guias.Sum(g => g.ValorDesconto) < valor)
            {
                var diferenca = valor - guias.Sum(g => g.ValorDesconto);

                if (diferenca <= 0 || diferenca >= 5) return;

                guias.First(g => g.NumeroParcela == parcela).ValorDesconto += diferenca;
                if (guias.First(g => g.NumeroParcela == parcela).EstadoValido()) return;

                AdicionarQuebrasDeRegra(guias.First(g => g.NumeroParcela == parcela).ObterMensagens());
            }
        }


        internal void RecalcularDiferencaEntreGuiasEValorDoTitulo(decimal valor, CriterioCobranca criterioCobranca)
        {
            var guias = GuiasAtivas.Where(x => x.CriterioCobrancaID == criterioCobranca.CriterioCobrancaID).OrderBy(t => t.NumeroParcela).ToList();

            RecalcularDiferencaEntreGuiasEValor(guias,valor);

            //if (!guias.Any()) return;

            //if (guias.Sum(g => g.Valor) > valor)
            //{
            //    var diferenca = guias.Sum(g => g.Valor) - valor;
            //    if (diferenca <= 0 || guias.First().Valor <= diferenca) return;

            //    guias.First().Valor -= diferenca;
            //    if (guias.First().EstadoValido()) return;

            //    AdicionarQuebrasDeRegra(guias.First().ObterMensagens());
            //}
            //else if (guias.Sum(g => g.Valor) < valor)
            //{
            //    var diferenca = valor - guias.Sum(g => g.Valor);
            //    if (diferenca <= 0) return;

            //    guias.First().Valor += diferenca;
            //    if (guias.First().EstadoValido()) return;

            //    AdicionarQuebrasDeRegra(guias.First().ObterMensagens());
            //}
        }

        private void RecalcularDiferencaEntreGuiasEValor(IEnumerable<Guia> guias, decimal valor)
        {
            if (!guias.Any()) return;

            var parcela = guias.Min(x => x.NumeroParcela);

            if (guias.Sum(g => g.Valor) > valor)
            {
                var diferenca = guias.Sum(g => g.Valor) - valor;

                var guia = guias.FirstOrDefault(g => g.NumeroParcela == parcela && g.Valor > diferenca);

                if (diferenca <= 0 || diferenca >= 5 || guia == null) return;

                guia.Valor -= diferenca;

                if (guia.EstadoValido()) return;
                AdicionarQuebrasDeRegra(guia.ObterMensagens());
            }
            else if (guias.Sum(g => g.Valor) < valor)
            {
                var diferenca = valor - guias.Sum(g => g.Valor);

                if (diferenca <= 0 || diferenca >= 5) return;

                guias.First(g => g.NumeroParcela == parcela).Valor += diferenca;
                if (guias.First(g => g.NumeroParcela == parcela).EstadoValido()) return;

                AdicionarQuebrasDeRegra(guias.First(g => g.NumeroParcela == parcela).ObterMensagens());
            }
        }

        public bool OValorDoTituloEIgualASomaDosValoresDasGuiasAtivas()
        {
            return Valor == GuiasAtivas.Sum(g => g.Valor);
        }

        internal bool PossuiGuiasAtivasVencidasSemPagamento()
        {
            return GuiasAtivas.Any(x => x.EstaVencidaSemPagamento());
        }

        internal bool PossuiGuiasAtivasVencidasSemPagamentoComBoletoVencido()
        {
            return GuiasAtivas.Any(x => x.EstaVencidaSemPagamento() && (x.Boleto == null || x.Boleto.EstaVencido()));
        }

        public int MenorParcelaSemPagamento()
        {
            return GuiasAtivas.Any(x => x.SaldoGuia > 0) ? GuiasAtivas.Where(x => x.SaldoGuia > 0).Min(x => x.NumeroParcela) : 0;
        }

        public override bool EstadoValido()
        {
            return EstadoValido(Today);
        }

        internal bool EstadoValido(DateTime dataAtual)
        {
            if (TipoTituloValorID == 0)
                AdicionarQuebraDeRegra("Informe o Tipo do Título!");

            if (PessoaID == 0)
                AdicionarQuebraDeRegra("Informe a Pessoa!");

            if (TipoCriterioCobrancaID == 0)
                AdicionarQuebraDeRegra("Informe o Tipo do Critério Cobrança!");

            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Informe a Situação do Título!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            if (UsuarioCadastroID == 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (TotalParcelas <= 0)
                AdicionarQuebraDeRegra("Informe o Total de parcelas!");

            if (DataVencimento == null || DataVencimento == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Vencimento!");

            if (DataVencimento < dataAtual.Date)
                AdicionarQuebraDeRegra($"A Data de Vencimento deve ser maior ou igual a {dataAtual.ToShortDateString()}!");

            if (Valor <= 0)
                AdicionarQuebraDeRegra("Informe o Valor!");

            return EhValido;
        }

        internal void AtualizarDataVencimentoComMaiorDataDeVencimentoDasGuiasComSituacao(ESituacaoGuia situacaoGuia)
        {
            DataVencimento = new Guia().ObterMaiorDataDeVencimento(GuiasComSituacao(situacaoGuia));
        }

        public IEnumerable<Guia> ObterGuiasAtivasPorParcela(int numeroParcela)
        {
            return GuiasAtivas.Where(g => g.NumeroParcela == numeroParcela);
        }

        public IEnumerable<Guia> ObterGuiasAtivasPorExercicioEParcela(int exercicio, int numeroParcela)
        {
            return GuiasAtivas.Where(g => g.NumeroParcela == numeroParcela && g.Exercicio == exercicio);
        }

        public IEnumerable<Guia> ObterGuiasAtivasPorExercicio(int exercicio)
        {
            return GuiasAtivas.Where(g => g.Exercicio == exercicio);
        }

        public IEnumerable<Guia> ObterGuiasAtivasComExercicioMaiorOuIgual(int exercicio)
        {
            return GuiasAtivas.Where(g => g.Exercicio >= exercicio);
        }

        public IEnumerable<Guia> ObterGuiasAtivasComExercicioMenorOuIgual(int exercicio)
        {
            return GuiasAtivas.Where(g => g.Exercicio <= exercicio);
        }

        private IEnumerable<Guia> ObterGuiasOriginaisSubstituidasPorParcela(int numeroParcela)
        {
            var guias = GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).Where(guia =>
                guia.NumeroParcela == numeroParcela && !guia.GuiaSubstituidaID.HasValue);

            return guias.Any(x => x.EhGuiaPrincipal && x.Boleto != null) ? guias.First(x => x.EhGuiaPrincipal && x.Boleto != null).Boleto.Guias : guias.Where(x => x.NaoEhSegundaVia());

        }

        internal void ConfigurarSaldoEValorDoTitulo()
        {
            Valor = GuiasAtivas.Sum(x => x.Valor);
            Saldo = Valor - ValorPagoComArquivoDeRetornoComDesconto;
        }

        internal bool TituloEstaQuitadoPorBaixaAutomatica()
        {
            return Saldo <= 0
                && ValorPagoComArquivoDeRetornoComDesconto >= Valor
                && MovimentosComBaixaAutomatica.All(g => g.Guia?.Boleto?.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                && GuiasAtivas.All(g => Movimentos.Any(m => m.GuiaID == g.GuiaID));
        }

        internal void SubtrairSaldo(decimal valor, int usuarioID)
        {
            DebitarSaldo(valor);
            AtribuirUsuarioDataDeAtualizacao(usuarioID);
        }

        internal void AdicionarSaldo(decimal valor, int usuarioID)
        {
            CreditarSaldo(valor);
            AtribuirUsuarioDataDeAtualizacao(usuarioID);
        }

        internal void CreditarSaldo(decimal valor)
        {
            Saldo += valor;
        }

        internal void DebitarSaldo(decimal valor)
        {
            Saldo -= valor;
        }

        public void AtribuirUsuarioDataDeAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        public void AtualizarSituacao(ESituacaoTitulo situacaoValorID, int usuarioID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            SituacaoValorID = situacaoValorID;
            AtribuirUsuarioDataDeAtualizacao(usuarioID);
        }

        internal decimal ObterValorPagoSemDescontoDasGuiasDeMulta()
        {
            var guias = GuiasAtivas.Where(guia => guia.EhMultaDeAnuidade || guia.AcrescimoDecrescimo != null && new[] { EAcrescimoDecrescimo.Multa, EAcrescimoDecrescimo.Multa_Moratória_2ª_Via }.Contains(guia.AcrescimoDecrescimo.AcrescimoDecrescimoValorID)).ToList();

            return !guias.Any() ? 0 : guias.Select(guia => guia.ValorPagoSemDesconto).Sum();
        }

        internal decimal ObterValorPagoSemDescontoDasGuiasQueNaoSejamDeMulta()
        {
            var guias = GuiasAtivas.Where(guia => !guia.EhMultaDeAnuidade && (guia.AcrescimoDecrescimo == null || !new[] { EAcrescimoDecrescimo.Multa, EAcrescimoDecrescimo.Multa_Moratória_2ª_Via }.Contains(guia.AcrescimoDecrescimo.AcrescimoDecrescimoValorID))).ToList();

            return !guias.Any() ? 0 : guias.Select(guia => guia.ValorPagoSemDesconto).Sum();
        }

        internal void AdicionarGuiasESubstituirAsAnterioresParaBoletoDeSegundaVia(Boleto.Boleto novoBoleto, int usuarioID)
        {
            var numeroParcelas = novoBoleto.Guias.Select(x => x.NumeroParcela).Distinct();

            foreach (var numero in numeroParcelas)
            {
                foreach (var guia in ObterGuiasAtivasPorParcela(numero))
                {
                    guia.AtribuirSituacao(ESituacaoGuia.SUBSTITUIDO, usuarioID);
                    guia.BoletoSubstituto = novoBoleto;
                    DebitarSaldo(guia.Valor);

                    if (guia.Boleto == null || guia.Boleto.SituacaoValorID == ESituacaoBoleto.SUBSTITUÍDO) continue;

                    guia.Boleto.AtribuirSituacao(ESituacaoBoleto.SUBSTITUÍDO, usuarioID);
                }
            }

            foreach (var guia in novoBoleto.Guias)
            {
                AdicionarGuia(guia, guia.DataVencimento);
                if (!EhValido) break;

                CreditarSaldo(guia.Valor);
            }

            if (!EhValido) return;

            AtribuirUsuarioDataDeAtualizacao(usuarioID);
        }

        public void VerificaSeValoresDasGuiasOriginaisEstaoPresentesNasNovasGuias(int numeroParcela)
        {
            var novasGuias = ObterGuiasAtivasPorParcela(numeroParcela);

            if (!novasGuias.Any())
            {
                AdicionarQuebraDeRegra($"Não foi encontrada guia ativa para parcela {numeroParcela}!");
                return;
            }

            if (!novasGuias.Any(x => x.GuiaSubstituidaID.HasValue))
            {
                AdicionarQuebraDeRegra($"Não foi encontrada guia substituida para parcela {numeroParcela}!");
                return;
            }

            var guiasOriginais = ObterGuiasOriginaisSubstituidasPorParcela(numeroParcela);
            var somaValorGuiaOriginal = guiasOriginais.Sum(guiaOriginal => guiaOriginal.Valor);
            var somaValorNovaGuia = novasGuias.Sum(novaGuia => novaGuia.Valor);

            if (novasGuias.Where(x => x.GuiaSubstituidaID.HasValue).Any(g => g.Valor < g.ObterPrimeiraGuiaSubstituida(g).Valor))
            {
                AdicionarQuebraDeRegra($"O valor da nova guia não pode ser menor que a original para parcela nº {numeroParcela}!");
                return;
            }

            if (somaValorNovaGuia < somaValorGuiaOriginal)
            {
                AdicionarQuebraDeRegra($"O valor da 2ª via {somaValorNovaGuia:C} não pode ser menor que {somaValorGuiaOriginal:C}!");
                return;
            }
            //var guiasOriginaisAusentes = guiasOriginais.Where(guiaOriginal => !novasGuias.Any(novaGuia => novaGuia.Valor == guiaOriginal.Valor)).ToList();

            //if (!guiasOriginaisAusentes.Any()) return;

            //AdicionarQuebraDeRegra($"O valor {guiasOriginaisAusentes.Sum(g=>g.Valor):C} não foi copiada para 2ª via!");
        }

        internal void AtribuirTotalDeParcelasDeAcordoComGuiasAtivas()
        {
            TotalParcelas = GuiasAtivas.GroupBy(g => g.NumeroParcela).Count();
        }


        internal void GerarParcelas(CriterioCobranca criterio, NaturezaFinanceira natureza, string mensagem, int usuarioID) 
        {
            var novaDataVencimento = DataVencimento.Value;

            for (var numeroParcela = 1; numeroParcela <= TotalParcelas; numeroParcela++)
            {
                var novoValor = Valor;
                novoValor = decimal.Round(novoValor / TotalParcelas, 2);
                
                novaDataVencimento = numeroParcela == 1 ? DataVencimento.Value : novaDataVencimento.NextMonth();                

                if (numeroParcela > 1 && TotalParcelas == numeroParcela) novoValor = decimal.Round(novoValor + (Valor - novoValor * numeroParcela), 2);

                var novaGuia = new Guia(usuarioID, novoValor, criterio.AnoReferencia, criterio, natureza, novaDataVencimento, numeroParcela, EFormaPagamento.Boleto_Bancário)
                {
                    Descricao = mensagem
                };
                AdicionarGuia(novaGuia);
            }

        }
    }
}