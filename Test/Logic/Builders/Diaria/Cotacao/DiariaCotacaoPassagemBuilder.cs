namespace Test.Logic.Builders.Diaria.Cotacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Diaria.Cotacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System;

    internal class DiariaCotacaoPassagemBuilder
    {
        private int _diariaCotacaoPassagemID;
        private int _diariaCotacaoID;
        private int _diariaSolicitacaoRoteiroID;
        private DateTime _dataPassagem;
        private decimal _valorPassagem;
        private string _codigoReserva;
        private string _eticket;
        private int? _sumarioAnexoID;
        private ESituacaoDiariaCotacaoPassagem _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private DiariaCotacao _cotacao;
        private DiariaSolicitacaoRoteiro _roteiro;
        private SumarioAnexo _passagem;

        private Anexo anexoPassagem;

        internal static DiariaCotacaoPassagemBuilder CriarUmaNovaDiariaCotacaoPassagem()
        {
            return new DiariaCotacaoPassagemBuilder();
        }

        internal DiariaCotacaoPassagemBuilder ComDiariaCotacaoPassagemID(int diariaCotacaoPassagemID)
        {
            _diariaCotacaoPassagemID = diariaCotacaoPassagemID;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComDiariaCotacaoID(int diariaCotacaoID)
        {
            _diariaCotacaoID = diariaCotacaoID;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComCotacao(DiariaCotacao cotacao)
        {
            _cotacao = cotacao;
            _diariaCotacaoID = cotacao.DiariaCotacaoID;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComDiariaSolicitacaoRoteiroID(int diariaSolicitacaoRoteiroID)
        {
            _diariaSolicitacaoRoteiroID = diariaSolicitacaoRoteiroID;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComRoteiro(DiariaSolicitacaoRoteiro roteiro)
        {
            _roteiro = roteiro;
            _diariaSolicitacaoRoteiroID = roteiro.DiariaSolicitacaoRoteiroID;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComDataPassagem(DateTime dataPassagem)
        {
            _dataPassagem = dataPassagem;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComValorPassagem(decimal valorPassagem)
        {
            _valorPassagem = valorPassagem;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComCodigoReserva(string codigoReserva)
        {
            _codigoReserva = codigoReserva;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComEticket(string eticket)
        {
            _eticket = eticket;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComSumarioAnexoID(int sumarioAnexoID)
        {
            _sumarioAnexoID = sumarioAnexoID;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComPassagem(SumarioAnexo passagem)
        {
            _passagem = passagem;
            _sumarioAnexoID = passagem.SumarioAnexoID;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComSituacao(ESituacaoDiariaCotacaoPassagem situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal DiariaCotacaoPassagemBuilder ComAnexoPassagem(Anexo anexo)
        {
            anexoPassagem = anexo;
            return this;
        }


        internal DiariaCotacaoPassagem Criar()
        {
            return new DiariaCotacaoPassagem
            {
                SituacaoValorID = _situacaoValorID,
                CodigoReserva = _codigoReserva,
                Cotacao = _cotacao,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                DataPassagem = _dataPassagem,
                DiariaCotacaoID = _diariaCotacaoID,
                DiariaCotacaoPassagemID = _diariaCotacaoPassagemID,
                DiariaSolicitacaoRoteiroID = _diariaSolicitacaoRoteiroID,
                Eticket = _eticket,
                Passagem = _passagem,
                Roteiro = _roteiro,
                SumarioAnexoID = _sumarioAnexoID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID,
                ValorPassagem = _valorPassagem,
                AnexoPassagem = anexoPassagem
            };
        }
    }
}