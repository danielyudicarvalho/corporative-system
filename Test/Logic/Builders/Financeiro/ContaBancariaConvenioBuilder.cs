namespace Test.Logic.Builders.Financeiro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Financeiro;
    using System;

    public class ContaBancariaConvenioBuilder
    {
        private int _contaBancariaConvenioID;
        private int _grupoParticionamentoID;
        private int _contaBancariaID;
        private int _codigo;
        private int? _digito;
        private ESituacaoContaBancaria _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private ContaBancaria _contaBancaria;
        private GrupoParticionamento _grupoParticionamento;

        public static ContaBancariaConvenioBuilder CriarUmNovoConvenio()
        {
            return new ContaBancariaConvenioBuilder();
        }

        internal ContaBancariaConvenioBuilder ComContaBancariaConvenioID(int contaBancariaConvenioID)
        {
            _contaBancariaConvenioID = contaBancariaConvenioID;
            return this;
        }

        internal ContaBancariaConvenioBuilder ComContacaBancariaID(int contaBancariaID)
        {
            _contaBancariaID = contaBancariaID;
            return this;
        }

        internal ContaBancariaConvenioBuilder ComContacaBancaria(ContaBancaria contaBancaria)
        {
            _contaBancariaID = contaBancaria.ContaBancariaID;
            _contaBancaria = contaBancaria;
            return this;
        }

        internal ContaBancariaConvenioBuilder ComCodigo(int codigo)
        {
            _codigo = codigo;
            return this;
        }

        internal ContaBancariaConvenioBuilder ComDigito(int digito)
        {
            _digito = digito;
            return this;
        }

        internal ContaBancariaConvenioBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ContaBancariaConvenioBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ContaBancariaConvenioBuilder ComSituacao(ESituacaoContaBancaria situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ContaBancariaConvenioBuilder ComContacaGrupoParticionamentoID(int grupoParticionamentoID)
        {
            _grupoParticionamentoID = grupoParticionamentoID;
            return this;
        }

        internal ContaBancariaConvenioBuilder ComContacaGrupoParticionamento(GrupoParticionamento grupoParticionamento)
        {
            _grupoParticionamentoID = grupoParticionamento.GrupoParticionamentoID;
            _grupoParticionamento = grupoParticionamento;
            return this;
        }

        public ContaBancariaConvenio Criar()
        {
            return new ContaBancariaConvenio
            {
                ContaBancariaConvenioID = _contaBancariaConvenioID,
                ContaBancariaID = _contaBancariaID,
                ContaBancaria = _contaBancaria,
                GrupoParticionamentoID = _grupoParticionamentoID,
                GrupoParticionamento = _grupoParticionamento,
                Codigo = _codigo,
                Digito = _digito,
                SituacaoValorID = _situacaoValorID,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}
