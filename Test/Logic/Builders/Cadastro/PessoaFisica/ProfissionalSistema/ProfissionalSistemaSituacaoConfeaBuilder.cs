namespace Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;

    internal class ProfissionalSistemaSituacaoConfeaBuilder
    {
        private int profissionalSistemaSituacaoConfeaID;
        private int profissionalPessoaID;
        private ESituacaoProfissionalSistemaCONFEA situacaoProfissionalConfeaID;
        private DateTime dataInicio;
        private DateTime? dataFinal;
        private string usuario;
        private int usuarioCadastroID;
        private DateTime dataCadastro;

        internal static ProfissionalSistemaSituacaoConfeaBuilder CriarUmNovoProfissionalSistemaSituacaoConfeaBuilder()
        {
            return new ProfissionalSistemaSituacaoConfeaBuilder();
        }

        internal ProfissionalSistemaSituacaoConfeaBuilder ComProfissionalSistemaSituacaoConfeaID(int profissionalSistemaSituacaoConfeaID)
        {
            this.profissionalSistemaSituacaoConfeaID = profissionalSistemaSituacaoConfeaID;
            return this;
        }

        internal ProfissionalSistemaSituacaoConfeaBuilder ComProfissionalPessoaID(int profissionalPessoaID)
        {
            this.profissionalPessoaID = profissionalPessoaID;
            return this;
        }

        internal ProfissionalSistemaSituacaoConfeaBuilder ComSituacaoProfissionalConfeaID(ESituacaoProfissionalSistemaCONFEA situacaoProfissionalConfeaID)
        {
            this.situacaoProfissionalConfeaID = situacaoProfissionalConfeaID;
            return this;
        }

        internal ProfissionalSistemaSituacaoConfeaBuilder ComDataInicio(DateTime dataInicio)
        {
            this.dataInicio = dataInicio;
            return this;
        }

        internal ProfissionalSistemaSituacaoConfeaBuilder ComDataFinal(DateTime dataFinal)
        {
            this.dataFinal = dataFinal;
            return this;
        }

        internal ProfissionalSistemaSituacaoConfeaBuilder ComUsuario(string usuario)
        {
            this.usuario = usuario;
            return this;
        }


        internal ProfissionalSistemaSituacaoConfeaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProfissionalSistemaSituacaoConfeaBuilder ComUsuarioCadastroID(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal ProfissionalSistemaSituacaoConfea Criar()
        {
            return new ProfissionalSistemaSituacaoConfea
            {
                DataFinal = dataFinal,
                DataCadastro = dataCadastro,
                DataInicio = dataInicio,
                UsuarioCadastroID = usuarioCadastroID,
                Usuario = usuario,
                ProfissionalSistemaSituacaoConfeaID = profissionalSistemaSituacaoConfeaID,
                ProfissionalPessoaID = profissionalPessoaID,
                SituacaoProfissionalConfeaID = situacaoProfissionalConfeaID
            };
        }

    }
}
