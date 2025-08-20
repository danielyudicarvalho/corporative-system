namespace Domain.Logic.Entities.DividaAtiva
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using Financeiro;
    using Financeiro.Boleto;
    using MemoriaCalculo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using TermoConfissao;
    using static System.DateTime;

    public class DividaAtivaCobrancaPagamento : BaseEntity
    {
        public DividaAtivaCobrancaPagamento() { }

        public DividaAtivaCobrancaPagamento(Titulo titulo, int usuarioID)
        {
            Titulo = titulo;
            TituloID = titulo.TituloID;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoDividaAtivaCobrancaPagamento.ATIVO;
            DataCadastro = Now;
        }

        public DividaAtivaCobrancaPagamento(DividaAtivaTermoConfissao dividaAtivaTermoConfissao, Titulo titulo, int usuarioID)
        {
            Titulo = titulo;
            TituloID = titulo.TituloID;
            DividaAtivaTermoConfissao = dividaAtivaTermoConfissao;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoDividaAtivaCobrancaPagamento.ATIVO;
            DataCadastro = Now;
        }

        public DividaAtivaCobrancaPagamento(DividaAtivaTermoConfissao dividaAtivaTermoConfissao, int usuarioID)
        {
            DividaAtivaTermoConfissao = dividaAtivaTermoConfissao;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoDividaAtivaCobrancaPagamento.ATIVO;
            DataCadastro = Now;
        }

        public DividaAtivaCobrancaPagamento(Titulo titulo, Titulo tituloHonorariosSucumbencia, List<DividaAtivaPagamentoMemoriaCalculo> memoriasCalculo, int usuarioID)
        {
            Titulo = titulo;
            TituloID = titulo.TituloID;
            ConfiguraTituloFinanceiroHonorariosSucumbencia(tituloHonorariosSucumbencia);
            MemoriasDeCalculos = memoriasCalculo;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoDividaAtivaCobrancaPagamento.ATIVO;
            DataCadastro = Now;
        }

        public int DividaAtivaCobrancaPagamentoID { get; set; }
        public int? TituloID { get; set; }
        public int? TituloHonorariosSucumbenciaID { get; set; }
        public int? DividaAtivaTermoConfissaoID { get; set; }
        public ESituacaoDividaAtivaCobrancaPagamento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Titulo Titulo { get; set; }
        public virtual Titulo TituloHonorariosSucumbencia { get; set; }
        public virtual DividaAtivaTermoConfissao DividaAtivaTermoConfissao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<DividaAtivaCobrancaControlePagamento> ControlesDePagamentos { get; set; } = new List<DividaAtivaCobrancaControlePagamento>();
        public virtual ICollection<DividaAtivaPagamentoMemoriaCalculo> MemoriasDeCalculos { get; set; } = new List<DividaAtivaPagamentoMemoriaCalculo>();

        public IEnumerable<DividaAtivaCobrancaControlePagamento> ControlesDePagamentosAtivos => ControlesDePagamentos.Where(c => c.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO);
        public IEnumerable<DividaAtivaCobrancaControlePagamento> ControlesDePagamentosCancelados => ControlesDePagamentos.Where(c => c.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.CANCELADO);

        internal void InformarMemoriaCalculo2Via(DividaAtivaMemoriaCalculo memoriaCalculo, Boleto boleto, int usuarioID)
        {
            var memoria = new DividaAtivaPagamentoMemoriaCalculo(memoriaCalculo, usuarioID) { Boleto = boleto };
            if (memoria.EstadoValido())
            {
                MemoriasDeCalculos.Add(memoria);
                AtualizarUsuarioEDataDeAtualizacao(usuarioID);
            }
            else
                AdicionarQuebrasDeRegra(memoria.ObterMensagens());
        }

        internal void AtualizarPagamento(int tituloID, int usuarioID)
        {
            TituloID = tituloID;
            AtualizarSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO, usuarioID);
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSePodeSerCancelado();
            if (!EhValido) return;

            if (Titulo != null)
            {
                if (!Titulo.GeradoManual) Titulo.Cancelar(usuarioID);

                if (!Titulo.EhValido)
                {
                    AdicionarQuebrasDeRegra(Titulo.ObterMensagens());
                    return;
                }
            }

            if (DividaAtivaTermoConfissao != null)
            {
                DividaAtivaTermoConfissao.Cancelar(usuarioID);
                if (!DividaAtivaTermoConfissao.EhValido)
                {
                    AdicionarQuebrasDeRegra(DividaAtivaTermoConfissao.ObterMensagens());
                    return;
                }
            }

            if (TituloHonorariosSucumbencia != null && !TituloHonorariosSucumbencia.GeradoManual && !TituloHonorariosSucumbencia.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO).HasValue && !TituloHonorariosSucumbencia.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE).HasValue)
            {
                TituloHonorariosSucumbencia.Cancelar(usuarioID);
                if (!TituloHonorariosSucumbencia.EhValido)
                {
                    AdicionarQuebrasDeRegra(TituloHonorariosSucumbencia.ObterMensagens());
                    return;
                }
            }

            AtualizarSituacao(ESituacaoDividaAtivaCobrancaPagamento.CANCELADO, usuarioID);
        }

        internal void VerificaSePodeSerCancelado()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO);
            if (!EhValido) return;

            if (Titulo?.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) != null)
            {
                AdicionarQuebraDeRegra("Não é permitido cancelar o pagamento pois o boleto de ação judicial possui pagamento!");
                return;
            }

            if (DividaAtivaTermoConfissao == null || !new[] { ESituacaoDividaAtivaTermoConfissao.CANCELADO, ESituacaoDividaAtivaTermoConfissao.RESCINDIDO }.Contains(DividaAtivaTermoConfissao.SituacaoValorID)) return;

            AdicionarQuebraDeRegra($"Não é permitido cancelar pagamento de termo de confissão {DividaAtivaTermoConfissao.SituacaoValorID.Descricao()}!");
        }

        internal bool PossuiPagamentoEmAtraso()
        {
            return DividaAtivaTermoConfissao != null && DividaAtivaTermoConfissao.PossuiParcelaEmAtraso() || Titulo != null && !Titulo.TituloEstaQuitado && Titulo.PossuiGuiasAtivasVencidasSemPagamento();
        }

        public bool PossuiBoletoVencido()
        {
            return Titulo?.PossuiGuiasAtivasVencidasSemPagamentoComBoletoVencido() ?? false;
        }

        public override bool EstadoValido()
        {
            if (Titulo == null && DividaAtivaTermoConfissao == null)
                AdicionarQuebraDeRegra("Obrigatório informar uma forma de pagamento!");
            else if (DividaAtivaTermoConfissao != null && !DividaAtivaTermoConfissao.EhTermoFisico && Titulo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o título financeiro!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            foreach (var memoriaCalculo in MemoriasDeCalculos)
            {
                memoriaCalculo.EstadoValido();
                if (memoriaCalculo.EhValido) continue;

                AdicionarQuebrasDeRegra(memoriaCalculo.ObterMensagens());
            }

            return EhValido;
        }

        public bool PodeImprimirBoleto()
        {
            return Titulo != null
                   && Titulo.SituacaoValorID == ESituacaoTitulo.ATIVO
                   && Titulo.GuiasAtivas.Any(g => !g.EhEmolumentoCartorio)
                   && PodeImprimirBoleto(Titulo.GuiasAtivas.First(g => !g.EhEmolumentoCartorio));
        }

        public bool PodeImprimirBoletoEmolumentoCartorio()
        {
            return Titulo != null
                   && Titulo.SituacaoValorID == ESituacaoTitulo.ATIVO
                   && Titulo.GuiasAtivas.Any(g => g.EhEmolumentoCartorio)
                   && PodeImprimirBoleto(Titulo.GuiasAtivas.First(g => g.EhEmolumentoCartorio));
        }

        internal bool TituloEstaQuitadoPorBaixaAutomatica()
        {
            return Titulo?.TituloEstaQuitadoPorBaixaAutomatica() ?? false;
        }

        internal bool TituloPossuiPagamentoComBaixaAutomatica()
        {
            return Titulo?.PossuiPagamentoComBaixaAutomatica() ?? false;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoDividaAtivaCobrancaPagamento situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O pagamento não está {situacao.Descricao()}!");
        }

        internal void AtualizarUsuarioEDataDeAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        internal void ConfiguraTituloFinanceiroHonorariosSucumbencia(Titulo tituloHonorariosSucumbencia)
        {
            if (TituloHonorariosSucumbenciaID.HasValue) return;

            TituloHonorariosSucumbencia = tituloHonorariosSucumbencia;
            TituloHonorariosSucumbenciaID = tituloHonorariosSucumbencia?.TituloID;
        }

        public DateTime? ObterDataPagamentoAVista()
        {
            if (Titulo == null || !Titulo.PossuiGuiasComASituacao(ESituacaoGuia.ATIVO) || Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Any(x => x.Boleto == null))
                return null;
            return Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).First().ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) ?? Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).First().ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE);
        }

        private void AtualizarSituacao(ESituacaoDividaAtivaCobrancaPagamento situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }
        private bool PodeImprimirBoleto(Guia guia)
        {
            return guia.Boleto != null && guia.Boleto.DataVencimento.Date >= Today && guia.Boleto.SituacaoValorID == ESituacaoBoleto.PENDENTE && SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.ATIVO;
        }
    }
}