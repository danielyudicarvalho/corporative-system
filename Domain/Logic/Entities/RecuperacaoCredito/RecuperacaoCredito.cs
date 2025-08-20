namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.PF;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo.AutoInfracao;
    using Financeiro;
    using Fiscalizacao;
    using Processo.Administrativo;
    using Processo.Administrativo.Documento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class RecuperacaoCredito : BaseEntity
    {
        public RecuperacaoCredito() { }

        public int RecuperacaoCreditoID { get; set; }
        public int RecuperacaoCreditoCalendarioID { get; set; }
        public ETipoDividaRecuperacaoCredito TipoDividaRecuperacaoCreditoValorID { get; set; }
        public int PessoaID { get; set; }
        public string Nome { get; set; }
        public string RazaoSocial { get; set; }
        public string CpfCnpj { get; set; }
        public string ProcessoAINumero { get; set; }
        public DateTime? ProcessoAIDataUltimoJulgamento { get; set; }
        public int? ProcessoAIPenalidadeID { get; set; }
        public ESituacaoPenalidadeRecuperacaoCreditoProcessoAI? ProcessoAISituacaoPenalidadeValorID { get; set; }
        public int? ProcessoAIAno { get; set; }
        public string NumeroTermo { get; set; }
        public decimal? ValorTermoCelebrado { get; set; }
        public DateTime? DataCelebracaoTermo { get; set; }
        public int? QuantidadeTotalParcelasTermo { get; set; }
        public int? QuantidadeTotalParcelasPagasTermo { get; set; }
        public decimal? ValorTotalJurosTermo { get; set; }
        public decimal? ValorParcelaTermo { get; set; }
        public int? TituloID { get; set; }
        public decimal? ValorDevido { get; set; }
        public decimal? ValorTotalJuros { get; set; }
        public decimal? ValorTotalJurosComDesconto { get; set; }
        public decimal? ValorTotalDevido { get; set; }
        public decimal? ValorTotalDevidoComDesconto { get; set; }
        public int? TotalParcelas { get; set; }
        public decimal? PorcentagemDescontoJuros { get; set; }
        public int? TotalParcelasPagas { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public int? UsuarioColaboradorCREAID { get; set; }
        public int? UsuarioDevedorID { get; set; }
        public int? UsuarioRepresentanteLegalID { get; set; }
        public string IdentificacaoRepresentanteLegal { get; set; }
        public int? UsuarioPrimeiraTestemunhaID { get; set; }
        public int? UsuarioSegundaTestemunhaID { get; set; }
        public DateTime? DataVencimentoPrimeiraParcela { get; set; }
        public EPassoRecuperacaoCredito PassoValorID { get; set; }
        public ESituacaoRecuperacaoCredito SituacaoValorID { get; set; }
        public ESituacaoPagamentoRecuperacaoCredito? SituacaoPagamentoValorID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual RecuperacaoCreditoCalendario Calendario { get; set; }
        public virtual Pessoa Pessoa { get; set; }
        public virtual Titulo Titulo { get; set; }
        public virtual Penalidade ProcessoAIPenalidade { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual Usuario UsuarioColaboradorCREA { get; set; }
        public virtual Usuario UsuarioDevedor { get; set; }
        public virtual Usuario UsuarioRepresentanteLegal { get; set; }
        public virtual Usuario UsuarioPrimeiraTestemunha { get; set; }
        public virtual Usuario UsuarioSegundaTestemunha { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<RecuperacaoCreditoParcela> Parcelas { get; set; } = new List<RecuperacaoCreditoParcela>();
        public virtual ICollection<RecuperacaoCreditoParcelaTermo> ParcelasTermoConfissao { get; set; } = new List<RecuperacaoCreditoParcelaTermo>();
        public virtual ICollection<RecuperacaoCreditoAnuidade> Anuidades { get; set; } = new List<RecuperacaoCreditoAnuidade>();
        public virtual ICollection<RecuperacaoCreditoDividaAtiva> DividasAtivas { get; set; } = new List<RecuperacaoCreditoDividaAtiva>();
        public virtual ICollection<RecuperacaoCreditoSituacao> Situacoes { get; set; } = new List<RecuperacaoCreditoSituacao>();

        public IEnumerable<RecuperacaoCreditoDividaAtiva> DividasAtivasValidas => DividasAtivas.Where(d => d.SituacaoValorID == ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA);
        public IEnumerable<RecuperacaoCreditoAnuidade> AnuidadesAtivas => Anuidades.Where(d => d.SituacaoValorID == ESituacaoRecuperacaoCreditoAnuidade.ATIVA);
        public IEnumerable<RecuperacaoCreditoParcela> ParcelasAtivas => Parcelas.Where(p => p.SituacaoValorID == ESituacaoRecuperacaoCreditoParcela.ATIVA);
        public IEnumerable<RecuperacaoCreditoParcelaTermo> ParcelasTermoConfissaoAtivas => ParcelasTermoConfissao.Where(p => p.SituacaoValorID == ESituacaoRecuperacaoCreditoParcelaTermo.ATIVA);

        public IList<RecuperacaoCreditoParcela> ObterParcelasAtivasSemPagamento()
        {
            return ParcelasAtivas.Where(x => !x.ParcelaEstaPaga).ToList();
        }

        private RecuperacaoCreditoParcela ObterParcelaAtivaPorNumero(int numeroParcela)
        {
            return ParcelasAtivas.FirstOrDefault(x => x.NumeroParcela == numeroParcela);
        }

        public bool ExisteParcelamentoEmAtraso => !ParcelasAtivas.Any() || ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada);
        public bool ExisteParcelamentoComBaixaManual => ParcelasAtivas.Any(p => p.PagouPorBaixaManual);
        public bool QuitouTodasAsParcelas => ParcelasAtivas.Any() && ParcelasAtivas.All(p => p.ParcelaEstaPaga);
        public bool NaoQuitouNenhumaParcela => ParcelasAtivas.All(p => !p.ParcelaEstaPaga);
        public bool EmAbertoSemPagamento => SituacaoValorID == ESituacaoRecuperacaoCredito.ATIVA && !QuitouTodasAsParcelas;

        public void VerificaSePodeSalvarDadosDoPasso(EPassoRecuperacaoCredito passo)
        {
            VerificaSeEstaComSituacao(ESituacaoRecuperacaoCredito.PENDENTE);
            VerificaSeEstaComPasso(passo);
        }

        public override bool EstadoValido()
        {
            ValidarPasso1();
            ValidarPasso2();
            ValidarPasso3();
            ValidarPasso4();
            ValidarPasso5();

            return EhValido;
        }

        internal void VerificaSeDividaDoTipo(ETipoDividaRecuperacaoCredito tipoDivida)
        {
            if (TipoDividaRecuperacaoCreditoValorID == tipoDivida) return;

            AdicionarQuebraDeRegra($"A recuperação de crédito não é {tipoDivida.Descricao()}");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoRecuperacaoCredito situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A recuperação de crédito não está {situacaoValorID.Descricao()}");
        }

        internal void VerificaSeEstaComSituacaoDoPagamento(ESituacaoPagamentoRecuperacaoCredito situacaoValorID)
        {
            if (SituacaoPagamentoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A recuperação de crédito não está {situacaoValorID.Descricao()}");
        }

        internal void AtribuirSituacaoPagamento(ESituacaoPagamentoRecuperacaoCredito situacaoPagamentoValorID)
        {
            if (SituacaoPagamentoValorID == situacaoPagamentoValorID) return;

            SituacaoPagamentoValorID = situacaoPagamentoValorID;
        }

        private void AtribuirSituacao(ESituacaoRecuperacaoCredito situacaoValorID, int usuarioID)
        {
            var situacao = new RecuperacaoCreditoSituacao(situacaoValorID, usuarioID);
            situacao.EstadoValido();
            if (!situacao.EhValido) return;

            Situacoes.Add(situacao);
            SituacaoValorID = situacaoValorID;
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        private void AtribuirProximoPasso(EPassoRecuperacaoCredito passo)
        {
            PassoValorID = passo;
        }

        private void AtribuirProximoPasso(EPassoRecuperacaoCredito passo, int usuarioID)
        {
            AtribuirProximoPasso(passo);
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        private void InformarTipoDividaSituacaoUsuarioCadastro(ETipoDividaRecuperacaoCredito tipoDivida, int usuarioID)
        {
            TipoDividaRecuperacaoCreditoValorID = tipoDivida;
            UsuarioCadastroID = usuarioID;
            AtribuirSituacao(ESituacaoRecuperacaoCredito.PENDENTE, usuarioID);
            DataCadastro = Now;
        }

        private void VerificaSeEstaComPasso(EPassoRecuperacaoCredito passoValorID)
        {
            if (PassoValorID == passoValorID) return;

            AdicionarQuebraDeRegra($"O passo da recuperação de crédito não é {passoValorID.Descricao()}");
        }

        internal void AtribuirDataEUsuarioDeAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        internal bool DevedorEhPessoaFisica()
        {
            return Pessoa is PessoaFisica;
        }

        internal void VerificaSeEstaAtivaComParcelaVencidaSemPagamento()
        {
            VerificaSeEstaComSituacao(ESituacaoRecuperacaoCredito.ATIVA);
            if (!EhValido) return;

            if (!ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada))
                AdicionarQuebraDeRegra("A recuperação de crédito não possui parcelas vencidas sem pagamento!");
        }

        public bool DeveAssinarTermoConfissao()
        {
            return ProcessoAdmDocumento != null && !ProcessoAdmDocumento.FoiAssinadoPorTodosUsuarios();
        }

        internal ENaturezaTermoRescindido ObterNaturezaDoTermo()
        {
            switch (TipoDividaRecuperacaoCreditoValorID)
            {
                case ETipoDividaRecuperacaoCredito.Anuidade:
                    return ENaturezaTermoRescindido.Anuidade;
                case ETipoDividaRecuperacaoCredito.Dívida_Ativa:
                    if (DividasAtivasValidas.Any(a => a.TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade))
                        return ENaturezaTermoRescindido.Anuidade;
                    if (DividasAtivasValidas.Any(a => a.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração))
                        return ENaturezaTermoRescindido.Auto_de_Infração;
                    throw new ArgumentOutOfRangeException();

                case ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração:
                    return ENaturezaTermoRescindido.Auto_de_Infração;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}