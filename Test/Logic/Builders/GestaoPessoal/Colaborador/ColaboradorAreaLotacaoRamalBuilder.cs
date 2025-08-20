namespace Test.Logic.Builders.GestaoPessoal.Colaborador
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using System;

    internal class ColaboradorAreaLotacaoRamalBuilder
    {
        private int _colaboradorAreaLotacaoRamalID;
        private int _ramal;
        private ESituacaoColaboradorAreaLotacaoRamal _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private int _pessoaAreaID;

        internal static ColaboradorAreaLotacaoRamalBuilder CriarUmNovaColaboradorAreaLotacaoRamal()
        {
            return new ColaboradorAreaLotacaoRamalBuilder();
        }

        internal ColaboradorAreaLotacaoRamalBuilder ComColaboradorAreaLotacaoRamalID(int colaboradorAreaLotacaoRamalID)
        {
            _colaboradorAreaLotacaoRamalID = colaboradorAreaLotacaoRamalID;
            return this;
        }

        internal ColaboradorAreaLotacaoRamalBuilder ComRamal(int ramal)
        {
            _ramal = ramal;
            return this;
        }

        internal ColaboradorAreaLotacaoRamalBuilder ComSituacao(ESituacaoColaboradorAreaLotacaoRamal situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ColaboradorAreaLotacaoRamalBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ColaboradorAreaLotacaoRamalBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ColaboradorAreaLotacaoRamalBuilder ComPessoaAreaID(int pessoaAreaID)
        {
            this._pessoaAreaID = pessoaAreaID;
            return this;
        }

        internal ColaboradorAreaLotacaoRamal Criar()
        {
            return new ColaboradorAreaLotacaoRamal
            {
                SituacaoValorID = _situacaoValorID,
                ColaboradorAreaLotacaoRamalID = _colaboradorAreaLotacaoRamalID,
                Ramal = _ramal,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID,
                PessoaAreaID = _pessoaAreaID
            };
        }
    }
}