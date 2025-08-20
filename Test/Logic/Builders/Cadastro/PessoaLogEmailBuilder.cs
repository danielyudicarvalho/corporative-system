namespace Test.Logic.Builders.Cadastro
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;

    internal class PessoaLogEmailBuilder
    {
        private int PessoaLogEmailID { get; set; }
        private string EmailAntigo { get; set; }
        private string EmailNovo { get; set; }
        private int PessoaID { get; set; }
        private Guid Chave { get; set; }
        private ESituacaoEmail SituacaoEmailValorID { get; set; }
        private DateTime DataCadastro { get; set; }
        private int UsuarioCadastroID { get; set; }
        private DateTime? DataConfirmacao { get; set; }

        internal static PessoaLogEmailBuilder CriaUmNovoLog()
        {
            return new PessoaLogEmailBuilder();
        }

        internal PessoaLogEmailBuilder ComPessoaLogEmailID(int pessoaLogEmailID)
        {
            PessoaLogEmailID = pessoaLogEmailID;
            return this;
        }

        internal PessoaLogEmailBuilder ComEmailAntigo(string emailAntigo)
        {
            EmailAntigo = emailAntigo;
            return this;
        }

        internal PessoaLogEmailBuilder ComEmailNovo(string emailNovo)
        {
            EmailNovo = emailNovo;
            return this;
        }

        internal PessoaLogEmailBuilder ComPessoaID(int pessoaID)
        {
            PessoaID = pessoaID;
            return this;
        }

        internal PessoaLogEmailBuilder ComChave(Guid chave)
        {
            Chave = chave;
            return this;
        }

        internal PessoaLogEmailBuilder ComSituacaoEmail(ESituacaoEmail situacaoEmailValorID)
        {
            SituacaoEmailValorID = situacaoEmailValorID;
            return this;
        }

        internal PessoaLogEmailBuilder ComDataCadastro(DateTime dataCadastro)
        {
            DataCadastro = dataCadastro;
            return this;
        }

        internal PessoaLogEmailBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            UsuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal PessoaLogEmailBuilder ComDataConfirmacao(DateTime dataConfirmacao)
        {
            DataConfirmacao = dataConfirmacao;
            return this;
        }

        internal PessoaLogEmail Criar()
        {
            return new PessoaLogEmail
            {
                PessoaLogEmailID = PessoaLogEmailID,
                EmailAntigo = EmailAntigo,
                EmailNovo = EmailNovo,
                PessoaID = PessoaID,
                Chave = Chave,
                SituacaoEmailValorID = SituacaoEmailValorID,
                DataCadastro = DataCadastro,
                UsuarioCadastroID = UsuarioCadastroID,
                DataConfirmacao = DataConfirmacao
            };
        }
    }
}