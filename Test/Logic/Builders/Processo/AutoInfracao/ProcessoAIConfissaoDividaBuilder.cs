namespace Test.Logic.Builders.Processo.AutoInfracao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.AutoInfracao.Confissao;
    using System;
    using System.Collections.Generic;

    internal class ProcessoAIConfissaoDividaBuilder
    {
        private int _processoAIConfissaoDividaID;
        private int _processoAutoInfracaoID;
        private int _processoAdmDocumentoID;
        private int _quantidadeParcela;
        private int _totalParcelaPaga;
        private decimal _valor;
        private DateTime _dataGeracao;
        private ESituacaoProcessoAIConfissaoDivida _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private Anexo _anexo;
        private ProcessoAdmDocumento _processoAdmDocumento;
        private readonly List<ProcessoAIConfissaoDividaParcela> _parcelas = new List<ProcessoAIConfissaoDividaParcela>();

        internal static ProcessoAIConfissaoDividaBuilder CriarUmNovoProcessoAIConfissaoDivida()
        {
            return new ProcessoAIConfissaoDividaBuilder();
        }

        internal ProcessoAIConfissaoDividaBuilder ComProcessoAIConfissaoDividaID(int processoAIConfissaoDividaID)
        {
            _processoAIConfissaoDividaID = processoAIConfissaoDividaID;
            return this;
        }

        internal ProcessoAIConfissaoDividaBuilder ComProcessoAutoInfracaoID(int processoAutoInfracaoID)
        {
            _processoAutoInfracaoID = processoAutoInfracaoID;
            return this;
        }

        internal ProcessoAIConfissaoDividaBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal ProcessoAIConfissaoDividaBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            _processoAdmDocumento = processoAdmDocumento;
            _processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            return this;
        }

        internal ProcessoAIConfissaoDividaBuilder ComQuantidadeParcela(int quantidadeParcela)
        {
            _quantidadeParcela = quantidadeParcela;
            return this;
        }

        internal ProcessoAIConfissaoDividaBuilder ComTotalParcelaPaga(int totalParcelaPaga)
        {
            _totalParcelaPaga = totalParcelaPaga;
            return this;
        }

        internal ProcessoAIConfissaoDividaBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal ProcessoAIConfissaoDividaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAIConfissaoDividaBuilder ComDataGeracao(DateTime dataGeracao)
        {
            _dataGeracao = dataGeracao;
            return this;
        }

        internal ProcessoAIConfissaoDividaBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal ProcessoAIConfissaoDividaBuilder ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAIConfissaoDividaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAIConfissaoDividaBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal ProcessoAIConfissaoDividaBuilder AdicionarParcela(ProcessoAIConfissaoDividaParcela parcela)
        {
            _parcelas.Add(parcela);
            return this;
        }

        internal ProcessoAIConfissaoDividaBuilder ComAnexo(Anexo anexo)
        {
            _anexo = anexo;
            return this;
        }

        internal ProcessoAIConfissaoDivida Criar()
        {
            return new ProcessoAIConfissaoDivida
            {
                ProcessoAIConfissaoDividaID = _processoAIConfissaoDividaID,
                ProcessoAutoInfracaoID = _processoAutoInfracaoID,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID,
                ProcessoAdmDocumento = _processoAdmDocumento,
                QuantidadeParcela = _quantidadeParcela,
                TotalParcelaPaga = _totalParcelaPaga,
                Valor = _valor,
                DataCadastro = _dataCadastro,
                DataGeracao = _dataGeracao,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                DataAtualizacao = _dataAtualizacao,
                Parcelas = _parcelas,
                Anexo = _anexo
            };
        }
    }
}