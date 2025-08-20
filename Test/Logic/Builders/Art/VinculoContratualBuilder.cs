namespace Test.Logic.Builders.Art
{
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Art;
    using System;

    internal class VinculoContratualBuilder
    {
        private int _contratanteArtID;
        private DateTime _dataInicio;
        private DateTime? _previsaoTermino;
        private ETipoVinculo _tipoVinculoValorID;
        private string _designacaoCargoFuncao;
        private int _enderecoArtID;
        private int? _unidadeAdministrativaID;
        private bool _ehAposteriori;
        private EnderecoArt _enderecoArt;
        private UnidadeAdministrativa _unidadeAdministrativa;

        internal static VinculoContratualBuilder CriarUmaNovaArtDeCargoFuncao()
        {
            return new VinculoContratualBuilder();
        }

        internal VinculoContratualBuilder ComContratanteArtID(int contratanteArtID)
        {
            _contratanteArtID = contratanteArtID;
            return this;
        }

        internal VinculoContratualBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal VinculoContratualBuilder ComPrevisaoTermino(DateTime previsaoTermino)
        {
            _previsaoTermino = previsaoTermino;
            return this;
        }

        internal VinculoContratualBuilder ComTipoVinculo(ETipoVinculo tipoVinculoValorID)
        {
            _tipoVinculoValorID = tipoVinculoValorID;
            return this;
        }

        internal VinculoContratualBuilder ComDesignacaoCargoFuncao(string designacaoCargoFuncao)
        {
            _designacaoCargoFuncao = designacaoCargoFuncao;
            return this;
        }

        internal VinculoContratualBuilder ComEnderecoArt(EnderecoArt enderecoArt)
        {
            _enderecoArt = enderecoArt;
            _enderecoArtID = enderecoArt.EnderecoArtID;
            return this;
        }

        internal VinculoContratualBuilder ComUnidadeAdministrativaID(int unidadeAdministrativaID)
        {
            _unidadeAdministrativaID = unidadeAdministrativaID;
            return this;
        }

        internal VinculoContratualBuilder ComUnidadeAdministrativa(UnidadeAdministrativa unidadeAdministrativa)
        {
            _unidadeAdministrativa = unidadeAdministrativa;
            _unidadeAdministrativaID = unidadeAdministrativa.UnidadeAdministrativaID;
            return this;
        }

        internal VinculoContratualBuilder SendoAposteriori()
        {
            _ehAposteriori = true;
            return this;
        }

        internal VinculoContratual Criar()
        {
            return new VinculoContratual
            {
                ContratanteArtID = _contratanteArtID,
                DataInicio = _dataInicio,
                DesignacaoCargoFuncao = _designacaoCargoFuncao,
                EnderecoArt = _enderecoArt,
                EnderecoArtID = _enderecoArtID,
                PrevisaoTermino = _previsaoTermino,
                TipoVinculoValorID = _tipoVinculoValorID,
                UnidadeAdministrativaID = _unidadeAdministrativaID,
                UnidadeAdministrativa = _unidadeAdministrativa,
                EhAposteriori = _ehAposteriori
            };
        }
    }
}