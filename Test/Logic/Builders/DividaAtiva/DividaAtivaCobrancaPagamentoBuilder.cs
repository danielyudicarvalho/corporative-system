namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Entities.Financeiro;
    using System;
    using System.Collections.Generic;

    internal class DividaAtivaCobrancaPagamentoBuilder
    {
        private int _dividaAtivaCobrancaPagamentoID;
        private int _tituloID;
        private int? _tituloHonorariosSucumbenciaID;
        private int? _dividaAtivaTermoConfissaoID;
        private ESituacaoDividaAtivaCobrancaPagamento _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private Titulo _titulo;
        private Titulo _tituloHonorariosSucumbencia;
        private DividaAtivaTermoConfissao _dividaAtivaTermoConfissao;
        private readonly List<DividaAtivaCobrancaControlePagamento> _controlesDePagamentos = new List<DividaAtivaCobrancaControlePagamento>();

        internal static DividaAtivaCobrancaPagamentoBuilder CriarUmaNovaDividaAtivaCobrancaPagamento()
        {
            return new DividaAtivaCobrancaPagamentoBuilder();
        }

        internal DividaAtivaCobrancaPagamentoBuilder ComDividaAtivaCobrancaPagamentoID(int dividaAtivaCobrancaPagamentoID)
        {
            _dividaAtivaCobrancaPagamentoID = dividaAtivaCobrancaPagamentoID;
            return this;
        }

        internal DividaAtivaCobrancaPagamentoBuilder ComTituloHonorariosSucumbenciaID(int tituloHonorariosSucumbenciaID)
        {
            _tituloHonorariosSucumbenciaID = tituloHonorariosSucumbenciaID;
            return this;
        }

        internal DividaAtivaCobrancaPagamentoBuilder ComTituloHonorariosSucumbencia(Titulo tituloHonorariosSucumbencia)
        {
            _tituloHonorariosSucumbencia = tituloHonorariosSucumbencia;
            _tituloHonorariosSucumbenciaID = tituloHonorariosSucumbencia.TituloID;
            return this;
        }

        internal DividaAtivaCobrancaPagamentoBuilder ComTituloID(int tituloID)
        {
            _tituloID = tituloID;
            return this;
        }

        internal DividaAtivaCobrancaPagamentoBuilder ComTitulo(Titulo titulo)
        {
            _titulo = titulo;
            _tituloID = titulo.TituloID;
            return this;
        }

        internal DividaAtivaCobrancaPagamentoBuilder ComDividaAtivaTermoConfissaoID(int dividaAtivaTermoConfissaoID)
        {
            _dividaAtivaTermoConfissaoID = dividaAtivaTermoConfissaoID;
            return this;
        }

        internal DividaAtivaCobrancaPagamentoBuilder ComDividaAtivaTermoConfissao(DividaAtivaTermoConfissao dividaAtivaTermoConfissao)
        {
            _dividaAtivaTermoConfissao = dividaAtivaTermoConfissao;
            _dividaAtivaTermoConfissaoID = dividaAtivaTermoConfissao.DividaAtivaTermoConfissaoID;
            return this;
        }

        internal DividaAtivaCobrancaPagamentoBuilder ComSituacao(ESituacaoDividaAtivaCobrancaPagamento situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DividaAtivaCobrancaPagamentoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DividaAtivaCobrancaPagamentoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DividaAtivaCobrancaPagamentoBuilder AdicionarControlePagamento(DividaAtivaCobrancaControlePagamento controlePagamento)
        {
            _controlesDePagamentos.Add(controlePagamento);
            return this;
        }

        internal DividaAtivaCobrancaPagamento Criar()
        {
            return new DividaAtivaCobrancaPagamento
            {
                DividaAtivaCobrancaPagamentoID = _dividaAtivaCobrancaPagamentoID,
                Titulo = _titulo,
                TituloID = _tituloID,
                TituloHonorariosSucumbencia = _tituloHonorariosSucumbencia,
                TituloHonorariosSucumbenciaID = _tituloHonorariosSucumbenciaID,
                DividaAtivaTermoConfissaoID = _dividaAtivaTermoConfissaoID,
                DividaAtivaTermoConfissao = _dividaAtivaTermoConfissao,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                ControlesDePagamentos = _controlesDePagamentos
            };
        }
    }
}