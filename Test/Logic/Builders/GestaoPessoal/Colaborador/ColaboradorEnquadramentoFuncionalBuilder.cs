namespace Test.Logic.Builders.GestaoPessoal.Colaborador
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using System;

    internal class ColaboradorEnquadramentoFuncionalBuilder
    {
        private int _colaboradorEnquadramentoFuncionalID;
        private int _colaboradorID;
        private int _cargoID;
        private DateTime _dataInicio;
        private DateTime? _dataFinal;
        private ESituacaoColaboradorEnquadramentoFuncional _situacaoValorID;
        private int _usuarioCadastroID;
        private Colaborador _colaborador;
        private Cargo _cargo;

        internal static ColaboradorEnquadramentoFuncionalBuilder CriarUmNovaColaboradorEnquadramentoFuncional()
        {
            return new ColaboradorEnquadramentoFuncionalBuilder();
        }

        internal ColaboradorEnquadramentoFuncionalBuilder ComColaboradorEnquadramentoFuncionalID(int colaboradorEnquadramentoFuncionalID)
        {
            _colaboradorEnquadramentoFuncionalID = colaboradorEnquadramentoFuncionalID;
            return this;
        }

        internal ColaboradorEnquadramentoFuncionalBuilder ComColaboradorID(int colaboradorID)
        {
            _colaboradorID = colaboradorID;
            return this;
        }

        internal ColaboradorEnquadramentoFuncionalBuilder ComColaborador(Colaborador colaborador)
        {
            _colaborador = colaborador;
            _colaboradorID = colaborador.ColaboradorID;
            return this;
        }

        internal ColaboradorEnquadramentoFuncionalBuilder ComCargoID(int cargoID)
        {
            _cargoID = cargoID;
            return this;
        }

        internal ColaboradorEnquadramentoFuncionalBuilder ComCargo(Cargo cargo)
        {
            _cargo = cargo;
            _cargoID = cargo.CargoID;
            return this;
        }

        internal ColaboradorEnquadramentoFuncionalBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal ColaboradorEnquadramentoFuncionalBuilder ComDataFinal(DateTime dataFinal)
        {
            _dataFinal = dataFinal;
            return this;
        }

        internal ColaboradorEnquadramentoFuncionalBuilder ComSituacao(ESituacaoColaboradorEnquadramentoFuncional situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ColaboradorEnquadramentoFuncionalBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ColaboradorEnquadramentoFuncional Criar()
        {
            return new ColaboradorEnquadramentoFuncional
            {
                CargoID = _cargoID,
                Colaborador = _colaborador,
                ColaboradorEnquadramentoFuncionalID = _colaboradorEnquadramentoFuncionalID,
                ColaboradorID = _colaboradorID,
                DataFinal = _dataFinal,
                DataInicio = _dataInicio,
                Cargo = _cargo,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}