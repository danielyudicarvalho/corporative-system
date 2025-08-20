using System;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Cadastro;

namespace Test.Logic.Builders.Cadastro
{
    internal class MensagemValidacaoBuilder
    {
        private int mensagemValidacaoID;
        private string mensagem;
        private EGrupoMensagemValidacao grupoMensagemValorID;
        private int usuarioCadastroID;
        private ESituacao situacaoValorID;
        private DateTime dataCadastro;

        internal static MensagemValidacaoBuilder CriarNovaMensagemValidacaoBuilder()
        {
            return new MensagemValidacaoBuilder();
        }

        internal MensagemValidacaoBuilder ComEnumMensagemValidacao(EMensagemValidacao eMensagemValidacao)
        {
            mensagem = eMensagemValidacao.Descricao();
            mensagemValidacaoID = (int) eMensagemValidacao;
            return this;
        }

        internal MensagemValidacaoBuilder ComGrupoMensagemValorID(EGrupoMensagemValidacao eGrupoMensagemValidacao)
        {
            grupoMensagemValorID = eGrupoMensagemValidacao;
            return this;
        }

        internal MensagemValidacaoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal MensagemValidacaoBuilder ComSituacaoValorID(ESituacao situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal MensagemValidacaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal MensagemValidacao Criar()
        {
            return  new MensagemValidacao
            {
                MensagemValidacaoID = mensagemValidacaoID,
                Mensagem = mensagem,
                GrupoMensagemValorID = grupoMensagemValorID,
                UsuarioCadastroID = usuarioCadastroID,
                SituacaoValorID = situacaoValorID,
                DataCadastro = dataCadastro
            };
        }
    }
}
