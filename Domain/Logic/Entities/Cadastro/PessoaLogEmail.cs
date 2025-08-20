namespace Domain.Logic.Entities.Cadastro
{
    using Architecture;
    using System;
    using ConstantTypes;
    using Autenticacao;
    using static System.DateTime;
    public class PessoaLogEmail : BaseEntity
    {
        public PessoaLogEmail() { }
        public PessoaLogEmail(Pessoa pessoa,string email, int usuarioID)
        {
            Chave = Guid.NewGuid();
            PessoaID = pessoa.PessoaID;
            EmailNovo = email;
            EmailAntigo = pessoa.Email ?? "Não possui nenhum e-mail cadastrado";

            DataCadastro = Now;
            SituacaoEmailValorID = ESituacaoEmail.PENDENTE;
            UsuarioCadastroID = usuarioID;
        }

        public int PessoaLogEmailID { get; set; }
        public string EmailAntigo { get; set; }
        public string EmailNovo { get; set; }
        public int PessoaID { get; set; }
        public Guid Chave { get; set; }
        public ESituacaoEmail SituacaoEmailValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataConfirmacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Pessoa Pessoa { get; set; }

        public override bool EstadoValido()
        {
            if(Chave == Guid.Empty)
                AdicionarQuebraDeRegra("Chave não foi informada!");

            if(string.IsNullOrEmpty(EmailNovo))
                AdicionarQuebraDeRegra("E-mail não foi informado!");

            if(SituacaoEmailValorID == 0)
                AdicionarQuebraDeRegra("Situação não foi informada!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Usuário de cadastro não informado!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data de cadastro não informada!");

            return EhValido;
        }
    }
}