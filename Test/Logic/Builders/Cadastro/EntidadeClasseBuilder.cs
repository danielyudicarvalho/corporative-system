namespace Test.Logic.Builders.Cadastro
{
    using Domain.Logic.Entities.Cadastro;

    public class EntidadeClasseBuilder
    {
        private int _pessoaID;
        private string _nome;
        private string _cpfCnpj;
        private string _email;
        private string _razaoSocial;
        private Domain.Logic.Entities.Cadastro.PJ.PessoaJuridica _pessoaJuridica;

        internal static EntidadeClasseBuilder CriarUmaNovaEntidadeClass()
        {
            return new EntidadeClasseBuilder();
        }

        internal EntidadeClasseBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal EntidadeClasseBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal EntidadeClasseBuilder ComCnpj(string cpfCnpj)
        {
            _cpfCnpj = cpfCnpj;
            return this;
        }

        internal EntidadeClasseBuilder ComEmail(string email)
        {
            _email = email;
            return this;
        }

        internal EntidadeClasseBuilder ComRazaoSocial(string razaoSocial)
        {
            _razaoSocial = razaoSocial;
            return this;
        }

        internal EntidadeClasseBuilder ComPessoaJuridica(Domain.Logic.Entities.Cadastro.PJ.PessoaJuridica pessoaJuridica)
        {
            _pessoaJuridica = pessoaJuridica;
            return this;
        }

        internal EntidadeClasse Criar()
        {
            var entidadeClasse = new EntidadeClasse();
            if (_pessoaJuridica != null)
            {
                entidadeClasse.PessoaID = _pessoaJuridica.PessoaID;
                entidadeClasse.Nome = _pessoaJuridica.Nome;
                entidadeClasse.RazaoSocial = _pessoaJuridica.RazaoSocial;
                entidadeClasse.CpfCnpj = _pessoaJuridica.CpfCnpj;
                entidadeClasse.Email = _pessoaJuridica.Email;
            }
            else
            {
                entidadeClasse.PessoaID = _pessoaID;
                entidadeClasse.Nome = _nome;
                entidadeClasse.CpfCnpj = _cpfCnpj;
                entidadeClasse.Email = _email;
                entidadeClasse.RazaoSocial = _razaoSocial;
            }

            return entidadeClasse;
        }
    }
}