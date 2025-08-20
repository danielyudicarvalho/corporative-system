namespace Test.Logic.Builders.Reuniao.Votacao
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Reuniao.Votacao;
    public class ReuniaoSituacaoBuilder
    {
        private int reuniaoSituacaoID;
        private int reuniaoID;
        private ESituacaoReuniao situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;

        internal static ReuniaoSituacaoBuilder CriarUmaNovaSituacao()
        {
            return new ReuniaoSituacaoBuilder();
        }

        internal ReuniaoSituacaoBuilder ComSituacao(ESituacaoReuniao situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReuniaoSituacaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal ReuniaoSituacaoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ReuniaoSituacao Criar()
        {
            return new ReuniaoSituacao
            {
                ReuniaoSituacaoID =  reuniaoSituacaoID,
                ReuniaoID = reuniaoID,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID =  usuarioCadastroID,
                DataCadastro = dataCadastro
            };
        }

    }
}
