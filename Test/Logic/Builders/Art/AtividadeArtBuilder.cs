namespace Test.Logic.Builders.Art
{
    using Castle.Components.DictionaryAdapter;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art.Tos;
    using Domain.Logic.Entities.Cadastro;
    using System.Collections.Generic;
    internal class AtividadeArtBuilder
    {
        private int _atividadeArtID;
        private string _descricao;
        private EGrupoAtividadeArt? _grupoAtividadeArtID;
        private int? codigoCONFEA;
        private int? novaAtividadeArtID;
        private readonly List<Valor> _tiposArt = new EditableList<Valor>();

        internal static AtividadeArtBuilder CriarUmaNovaAtividadeArt()
        {
            return new AtividadeArtBuilder();
        }

        internal AtividadeArtBuilder ComAtividadeArtID(int atividadeArtID)
        {
            _atividadeArtID = atividadeArtID;
            return this;
        }

        internal AtividadeArtBuilder ComCodigoCONFEA(int codigoCONFEA)
        {
            this.codigoCONFEA = codigoCONFEA;
            return this;
        }
        internal AtividadeArtBuilder ComNovaAtividadeArtID(int novaAtividadeArtID)
        {
            this.novaAtividadeArtID = novaAtividadeArtID;
            return this;
        }

        internal AtividadeArtBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal AtividadeArtBuilder ComGrupoAtividadeArtID(EGrupoAtividadeArt grupoAtividadeArtID)
        {
            _grupoAtividadeArtID = grupoAtividadeArtID;
            return this;
        }

        internal AtividadeArtBuilder ComTiposArt(Valor valor)
        {
            _tiposArt.Add(valor);
            return this;
        }

        internal AtividadeArt Criar()
        {
            return new AtividadeArt
            {
                AtividadeArtID =  _atividadeArtID,
                CodigoCONFEA = codigoCONFEA,
                NovaAtividadeArtID = novaAtividadeArtID,
                Descricao = _descricao,
                GrupoAtividadeArtID = _grupoAtividadeArtID,
                TiposArt =  _tiposArt
            };
        }
    }
}