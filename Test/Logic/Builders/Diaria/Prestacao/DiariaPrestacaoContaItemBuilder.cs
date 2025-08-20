namespace Test.Logic.Builders.Diaria.Prestacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Diaria.PrestacaoConta;
    using System;

    internal class DiariaPrestacaoContaItemBuilder
    {
        private int diariaPrestacaoContaItemID;
        private int diariaPrestacaoContaID;
        private int diariaSolicitacaoRoteiroID;
        private string placa;
        private string modelo;
        private string marca;
        private ESituacaoDiariaPrestacaoContaItem situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private int? usuarioAtualizacaoID;
        private DateTime? dataAtualizacao;

        internal static DiariaPrestacaoContaItemBuilder CriarUmNovoItem()
        {
            return new DiariaPrestacaoContaItemBuilder();
        }

        internal DiariaPrestacaoContaItemBuilder ComDiariaPrestacaoContaID(int diariaPrestacaoContaID)
        {
            this.diariaPrestacaoContaID = diariaPrestacaoContaID;
            return this;
        }

        internal DiariaPrestacaoContaItemBuilder ComDiariaPrestacaoContaItemID(int diariaPrestacaoContaItemID)
        {
            this.diariaPrestacaoContaItemID = diariaPrestacaoContaItemID;
            return this;
        }

        internal DiariaPrestacaoContaItemBuilder ComDiariaSolicitacaoRoteiroID(int diariaSolicitacaoRoteiroID)
        {
            this.diariaSolicitacaoRoteiroID = diariaSolicitacaoRoteiroID;
            return this;
        }

        internal DiariaPrestacaoContaItemBuilder ComPlaca(string placa)
        {
            this.placa = placa;
            return this;
        }

        internal DiariaPrestacaoContaItemBuilder ComModelo(string modelo)
        {
            this.modelo = modelo;
            return this;
        }

        internal DiariaPrestacaoContaItemBuilder ComMarca(string marca)
        {
            this.marca = marca;
            return this;
        }

        internal DiariaPrestacaoContaItemBuilder ComSituacaoValorID(ESituacaoDiariaPrestacaoContaItem situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaPrestacaoContaItemBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaPrestacaoContaItemBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaPrestacaoContaItemBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            this.usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal DiariaPrestacaoContaItemBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            this.dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal DiariaPrestacaoContaItem Criar()
        {
            return new DiariaPrestacaoContaItem
            {
                DiariaPrestacaoContaItemID = diariaPrestacaoContaItemID,
                DiariaPrestacaoContaID = diariaPrestacaoContaID,
                DiariaSolicitacaoRoteiroID = diariaSolicitacaoRoteiroID,
                Placa = placa,
                Modelo = modelo,
                Marca = marca,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                UsuarioAtualizacaoID = usuarioAtualizacaoID,
                DataAtualizacao = dataAtualizacao


            };
        }
    }
}