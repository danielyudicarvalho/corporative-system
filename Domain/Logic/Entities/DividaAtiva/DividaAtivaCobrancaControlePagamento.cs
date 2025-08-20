namespace Domain.Logic.Entities.DividaAtiva
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using Executiva;
    using Financeiro;
    using MemoriaCalculo;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    public class DividaAtivaCobrancaControlePagamento : BaseEntity
    {
        public DividaAtivaCobrancaControlePagamento() { }

        public DividaAtivaCobrancaControlePagamento(DividaAtivaCobranca cobranca, Titulo titulo, int usuarioID)
        {
            Cobranca = cobranca;
            DividaAtivaCobrancaID = cobranca.DividaAtivaCobrancaID;
            Pagamento = new DividaAtivaCobrancaPagamento(titulo, usuarioID);
            AtribuirUsuarioDataCadastroESituacao(usuarioID);
        }

        public DividaAtivaCobrancaControlePagamento(DividaAtivaCobranca cobranca, Titulo titulo, DividaAtivaPagamentoMemoriaCalculo memoriaCalculo, int usuarioID)
        {
            Cobranca = cobranca;
            DividaAtivaCobrancaID = cobranca.DividaAtivaCobrancaID;
            MemoriaCalculo = memoriaCalculo.MemoriaCalculo;
            Pagamento = new DividaAtivaCobrancaPagamento(titulo, null, new List<DividaAtivaPagamentoMemoriaCalculo> { memoriaCalculo }, usuarioID);
            AtribuirUsuarioDataCadastroESituacao(usuarioID);
        }

        public DividaAtivaCobrancaControlePagamento(DividaAtivaCobranca cobranca, DividaAtivaCobrancaExecFiscMemoriaPag memoriaPagamentoExecucaoFiscal, Titulo titulo, Titulo tituloHonorariosSucumbencia, int usuarioID)
        {
            Cobranca = cobranca;
            DividaAtivaCobrancaID = cobranca.DividaAtivaCobrancaID;
            MemoriaPagamentoExecucaoFiscal = memoriaPagamentoExecucaoFiscal;
            DividaAtivaCobrancaExecFiscMemoriaPagID = memoriaPagamentoExecucaoFiscal.DividaAtivaCobrancaExecFiscMemoriaPagID;
            Pagamento = new DividaAtivaCobrancaPagamento(titulo, tituloHonorariosSucumbencia, new List<DividaAtivaPagamentoMemoriaCalculo> { new DividaAtivaPagamentoMemoriaCalculo(memoriaPagamentoExecucaoFiscal.MemoriaCalculoFinal, usuarioID) }, usuarioID);
            AtribuirUsuarioDataCadastroESituacao(usuarioID);
        }

        public DividaAtivaCobrancaControlePagamento(DividaAtivaCobranca cobranca, DividaAtivaCobrancaPagamento pagamento, int usuarioID)
        {
            Cobranca = cobranca;
            DividaAtivaCobrancaID = cobranca.DividaAtivaCobrancaID;
            Pagamento = pagamento;
            AtribuirUsuarioDataCadastroESituacao(usuarioID);
        }

        public DividaAtivaCobrancaControlePagamento(DividaAtivaCobranca cobranca, DividaAtivaCobrancaPagamento pagamento, DividaAtivaMemoriaCalculo memoriaCalculo, int usuarioID)
        {
            Cobranca = cobranca;
            DividaAtivaCobrancaID = cobranca.DividaAtivaCobrancaID;
            Pagamento = pagamento;
            MemoriaCalculo = memoriaCalculo;
            AtribuirUsuarioDataCadastroESituacao(usuarioID);
        }

        public DividaAtivaCobrancaControlePagamento(DividaAtivaCobranca cobranca, DividaAtivaCobrancaPagamento pagamento, DividaAtivaCobrancaExecFiscMemoriaPag memoriaPagamentoExecucaoFiscal, int usuarioID)
        {
            Cobranca = cobranca;
            DividaAtivaCobrancaID = cobranca.DividaAtivaCobrancaID;
            Pagamento = pagamento;
            MemoriaPagamentoExecucaoFiscal = memoriaPagamentoExecucaoFiscal;
            AtribuirUsuarioDataCadastroESituacao(usuarioID);

        }

        public int DividaAtivaCobrancaControlePagamentoID { get; set; }
        public int DividaAtivaCobrancaID { get; set; }
        public int? DividaAtivaCobrancaExecFiscMemoriaPagID { get; set; }
        public int? DividaAtivaMemoriaCalculoID { get; set; }
        public int DividaAtivaCobrancaPagamentoID { get; set; }
        public ESituacaoDividaAtivaCobrancaControlePagamento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DividaAtivaCobranca Cobranca { get; set; }
        public virtual DividaAtivaMemoriaCalculo MemoriaCalculo { get; set; }
        public virtual DividaAtivaCobrancaExecFiscMemoriaPag MemoriaPagamentoExecucaoFiscal { get; set; }
        public virtual DividaAtivaCobrancaPagamento Pagamento { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (Cobranca == null)
                AdicionarQuebraDeRegra("Obrigatório informar a cobrança!");

            if (Pagamento == null)
                AdicionarQuebraDeRegra("Obrigatório informar o pagamento!");
            else
            {
                Pagamento.EstadoValido();
                if (!Pagamento.EhValido) AdicionarQuebrasDeRegra(Pagamento.ObterMensagens());
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            return EhValido;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O controle de pagamento não está {situacao.Descricao()}!");
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSePodeCancelar();
            if (!EhValido) return;

            if(Pagamento.SituacaoValorID != ESituacaoDividaAtivaCobrancaPagamento.CANCELADO)
                Pagamento.Cancelar(usuarioID);

            if (Pagamento.EhValido)
            {
                AtualizarSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.CANCELADO, usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(Pagamento.ObterMensagens());
        }

        internal void VerificaSePodeGerarMemoriaCalculoPagamento()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.CANCELADO);
            if (!EhValido) return;

            Pagamento.VerificaSeEstaComSituacao(ESituacaoDividaAtivaCobrancaPagamento.CANCELADO);
            if (!Pagamento.EhValido)
            {
                AdicionarQuebrasDeRegra(Pagamento.ObterMensagens());
                return;
            }

            if (Pagamento.Titulo.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO).HasValue)
            {
                AdicionarQuebraDeRegra("Não é permitido gerar memória de cálculo pois o processo possui pagamento de boleto de ação judicial!");
                return;
            }

            if (Pagamento.DividaAtivaTermoConfissao == null || Pagamento.DividaAtivaTermoConfissao.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.CANCELADO) return;

            AdicionarQuebraDeRegra($"Não é permitido gerar memória de cálculo pois o processo possui termo de confissão {Pagamento.DividaAtivaTermoConfissao.SituacaoValorID.Descricao()}!");
        }

        internal void AtualizarPagamento(int tituloID, int usuarioID)
        {
            Pagamento.AtualizarPagamento(tituloID, usuarioID);
            if (Pagamento.EhValido)
            {
                AtualizarUsuarioEDataDeAtualizacao(usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(Pagamento.ObterMensagens());
        }

        internal void VerificaSePodeSerCancelado()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO);
            if (!EhValido) return;


            if(Pagamento.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.CANCELADO) return;

            Pagamento.VerificaSePodeSerCancelado();
            if (Pagamento.EhValido) return;

            AdicionarQuebrasDeRegra(Pagamento.ObterMensagens());
        }

        private void AtualizarSituacao(ESituacaoDividaAtivaCobrancaControlePagamento situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }
        private void AtualizarUsuarioEDataDeAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private void VerificaSePodeCancelar()
        {
            if (SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO) return;

            AdicionarQuebraDeRegra("O pagamento já foi cancelado!");
        }
        private void AtribuirUsuarioDataCadastroESituacao(int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO;
            DataCadastro = Now;
        }
    }
}