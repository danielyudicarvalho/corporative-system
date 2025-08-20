namespace Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System;

    internal class ProfissionalSistemaSituacaoConfeaLogTransmissaoBuilder
    {
        //private int profissionalSistemaSituacaoConfeaLogTransmissaoID;
        private int profissionalPessoaID;
        private ESituacaoProfissionalSistemaCONFEA? situacaoProfissionalConfeaID;
        private string mensagemRetorno;
        private DateTime data;
        private int usuarioID;

        internal static ProfissionalSistemaSituacaoConfeaLogTransmissaoBuilder CriarUmNovoSituacaoConfeaLogTransmissaoBuilder()
        {
            return new ProfissionalSistemaSituacaoConfeaLogTransmissaoBuilder();
        }

        internal ProfissionalSistemaSituacaoConfeaLogTransmissaoBuilder ComProfissionalPessoaID(int profissionalPessoaID)
        {
            this.profissionalPessoaID = profissionalPessoaID;
            return this;
        }

        internal ProfissionalSistemaSituacaoConfeaLogTransmissaoBuilder ComSituacaoProfissionalConfeaID(ESituacaoProfissionalSistemaCONFEA situacaoProfissionalConfeaID)
        {
            this.situacaoProfissionalConfeaID = situacaoProfissionalConfeaID;
            return this;
        }

        internal ProfissionalSistemaSituacaoConfeaLogTransmissaoBuilder ComData(DateTime data)
        {
            this.data = data;
            return this;
        }
      

        internal ProfissionalSistemaSituacaoConfeaLogTransmissaoBuilder ComMensagemRetorno(string mensagemRetorno)
        {
            this.mensagemRetorno = mensagemRetorno;
            return this;
        }


        internal ProfissionalSistemaSituacaoConfeaLogTransmissaoBuilder ComUsuarioID(int usuarioID)
        {
            this.usuarioID = usuarioID;
            return this;
        }
     

        internal ProfissionalSistemaSituacaoConfeaLogTransmissao Criar()
        {
            return new ProfissionalSistemaSituacaoConfeaLogTransmissao
            {
                UsuarioID = usuarioID,
                Data = data,
                SituacaoProfissionalConfeaID = situacaoProfissionalConfeaID,
                ProfissionalPessoaID = profissionalPessoaID,
                MensagemRetorno = mensagemRetorno
            };
        }
    }
}
