namespace Test.Logic.Builders.Art
{
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Cadastro;
    using System.Collections.Generic;

    internal class UnidadeAtividadeArtBuilder
    {
        private int _unidadeAtividadeArtID;
        private string _descricao;
        private int? _galeraCodigo;
        private int? codigoCONFEA;
        private int? novaUnidadeAtividadeArtID;
        internal readonly List<Valor> _tiposArt = new List<Valor>();

        internal static UnidadeAtividadeArtBuilder CriarUmaNovaUnidadeAtividadeArt()
        {
            return new UnidadeAtividadeArtBuilder();
        }

        internal UnidadeAtividadeArtBuilder ComUnidadeAtividadeArtID(int unidadeAtividadeArtID)
        {
            _unidadeAtividadeArtID = unidadeAtividadeArtID;
            return this;
        }

        internal UnidadeAtividadeArtBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal UnidadeAtividadeArtBuilder ComGaleraCodigo(int galeraCodigo)
        {
            _galeraCodigo = galeraCodigo;
            return this;
        }

        internal UnidadeAtividadeArtBuilder ComCodigoCONFEA(int codigoCONFEA)
        {
            this.codigoCONFEA = codigoCONFEA;
            return this;
        }
        internal UnidadeAtividadeArtBuilder ComNovaUnidadeAtividadeArtID(int novaUnidadeAtividadeArtID)
        {
            this.novaUnidadeAtividadeArtID = novaUnidadeAtividadeArtID;
            return this;
        }


        internal UnidadeAtividadeArtBuilder AdicionarTipo(Valor tipo)
        {
            _tiposArt.Add(tipo);
            return this;
        }

        internal UnidadeAtividadeArt Criar()
        {
            return new UnidadeAtividadeArt
            {
                Descricao = _descricao,
                GaleraCodigo = _galeraCodigo,
                CodigoCONFEA = codigoCONFEA,
                TiposArt = _tiposArt,
                NovaUnidadeAtividadeArtID = novaUnidadeAtividadeArtID,
                UnidadeAtividadeArtID = _unidadeAtividadeArtID
            };
        }
    }
}