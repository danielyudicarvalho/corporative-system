namespace Test.Logic.Builders.Receituario.Externa
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Receituario.Externa;

    internal class ReceitaAgroExternaSituacaoBuilder
    {
        private ESituacaoReceitaAgroExterna situacaoValorID;
        private DateTime dataCadastro;
        private int usuarioCadastroID;
        private readonly List<ReceitaAgroExternaSituacaoMensagem> mensagens = new List<ReceitaAgroExternaSituacaoMensagem>();

        internal static ReceitaAgroExternaSituacaoBuilder CriarUmaNovaReceitaAgroExternaSituacaoBuilder()
        {
            return new ReceitaAgroExternaSituacaoBuilder();
        }

        internal ReceitaAgroExternaSituacaoBuilder ComSituacaoValorID(ESituacaoReceitaAgroExterna situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReceitaAgroExternaSituacaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal ReceitaAgroExternaSituacaoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ReceitaAgroExternaSituacaoBuilder AdicionarMensagem(ReceitaAgroExternaSituacaoMensagem mensagem)
        {
            mensagens.Add(mensagem);
            return this;
        }

        internal ReceitaAgroExternaSituacao Criar()
        {
            return new ReceitaAgroExternaSituacao
            {
                SituacaoValorID =  situacaoValorID,
                DataCadastro = dataCadastro,
                UsuarioCadastroID = usuarioCadastroID,
                Mensagens = mensagens
            };
        }


    }
}
