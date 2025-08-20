using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Processo.Administrativo.Classificacao;

namespace Test.Logic.Builders.Processo.Administrativo.Classificacao
{
    internal class ClassificacaoProcessoAdmBuilder
    {
        private int classificacaoProcessoAdmID;
        private int servicoID;
        private string descricao;
        private ESituacaoClassificacaoProcessoAdm situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        //private int? usuarioAtualizacaoID;
        //private DateTime? dataAtualizacao;

        internal static ClassificacaoProcessoAdmBuilder CriarUmaNovaClassificacaoProcessoAdmBuilder()
        {
            return new ClassificacaoProcessoAdmBuilder();
        }

        internal ClassificacaoProcessoAdmBuilder ComClassificacaoProcessoAdmID(int classificacaoProcessoAdmID)
        {
            this.classificacaoProcessoAdmID = classificacaoProcessoAdmID;
            return this;
        }

        internal ClassificacaoProcessoAdmBuilder ComServicoID(int servicoID)
        {
            this.servicoID = servicoID;
            return this;
        }

        internal ClassificacaoProcessoAdmBuilder ComDescricao(string descricao)
        {
            this.descricao = descricao;
            return this;
        }

        internal ClassificacaoProcessoAdmBuilder ComSituacaoValorID(ESituacaoClassificacaoProcessoAdm situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ClassificacaoProcessoAdmBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ClassificacaoProcessoAdmBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal ClassificacaoProcessoAdm Criar()
        {
            return new ClassificacaoProcessoAdm
            {
                ClassificacaoProcessoAdmID = classificacaoProcessoAdmID,
                ServicoID = servicoID,
                Descricao = descricao,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
            };
        }
    }
}
