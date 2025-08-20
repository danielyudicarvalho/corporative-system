namespace Test.Logic.Builders.Diaria.Solicitacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Diaria.EspeciePagamento;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System;

    internal class DiariaSolicitacaoRoteiroCalculoBuilder
    {
        private int _diariaSolicitacaoRoteiroCalculoID;
        private int _diariaSolicitacaoRoteiroID;
        private int _diariaEspeciePagamentoID;
        private bool _meiaDiaria;
        private decimal _valorTotal;
        private decimal _valorUnitario;
        private decimal _quantidade;
        private ESituacaoDiariaSolicitacaoRoteiroCalculo _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private DiariaSolicitacaoRoteiro _roteiro;
        private DiariaEspeciePagamento _especiePagamento;

        internal static DiariaSolicitacaoRoteiroCalculoBuilder CriarUmaNovaDiariaSolicitacaoRoteiroCalculo()
        {
            return new DiariaSolicitacaoRoteiroCalculoBuilder();
        }

        internal DiariaSolicitacaoRoteiroCalculoBuilder ComDiariaSolicitacaoRoteiroCalculoID(int diariaSolicitacaoRoteiroCalculoID)
        {
            _diariaSolicitacaoRoteiroCalculoID = diariaSolicitacaoRoteiroCalculoID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroCalculoBuilder ComDiariaSolicitacaoRoteiroID(int diariaSolicitacaoRoteiroID)
        {
            _diariaSolicitacaoRoteiroID = diariaSolicitacaoRoteiroID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroCalculoBuilder ComRoteiro(DiariaSolicitacaoRoteiro roteiro)
        {
            _roteiro = roteiro;
            _diariaSolicitacaoRoteiroID = roteiro.DiariaSolicitacaoRoteiroID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroCalculoBuilder ComDiariaEspeciePagamentoID(int diariaEspeciePagamentoID)
        {
            _diariaEspeciePagamentoID = diariaEspeciePagamentoID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroCalculoBuilder ComEspeciePagamento(DiariaEspeciePagamento especiePagamento)
        {
            _especiePagamento = especiePagamento;
            _diariaEspeciePagamentoID = especiePagamento.DiariaEspeciePagamentoID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroCalculoBuilder SendoMeiaDiaria()
        {
            _meiaDiaria = true;
            return this;
        }

        internal DiariaSolicitacaoRoteiroCalculoBuilder ComValorTotal(decimal valorTotal)
        {
            _valorTotal = valorTotal;
            return this;
        }

        internal DiariaSolicitacaoRoteiroCalculoBuilder ComValorUnitario(decimal valorUnitario)
        {
            _valorUnitario = valorUnitario;
            return this;
        }

        internal DiariaSolicitacaoRoteiroCalculoBuilder ComQuantidade(decimal quantidade)
        {
            _quantidade = quantidade;
            return this;
        }

        internal DiariaSolicitacaoRoteiroCalculoBuilder ComSituacao(ESituacaoDiariaSolicitacaoRoteiroCalculo situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroCalculoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroCalculoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaSolicitacaoRoteiroCalculo Criar()
        {
            return new DiariaSolicitacaoRoteiroCalculo
            {
                DataCadastro = _dataCadastro,
                DiariaEspeciePagamentoID = _diariaEspeciePagamentoID,
                DiariaSolicitacaoRoteiroCalculoID = _diariaSolicitacaoRoteiroCalculoID,
                DiariaSolicitacaoRoteiroID = _diariaSolicitacaoRoteiroID,
                EspeciePagamento = _especiePagamento,
                Roteiro = _roteiro,
                SituacaoValorID = _situacaoValorID,
                MeiaDiaria = _meiaDiaria,
                UsuarioCadastroID = _usuarioCadastroID,
                ValorTotal = _valorTotal,
                ValorUnitario = _valorUnitario,
                Quantidade = _quantidade
            };
        }
    }
}