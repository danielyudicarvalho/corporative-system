namespace Domain.Logic.Entities.Autenticacao
{
    using Architecture;
    using System;
    using static System.DateTime;
    public class UsuarioHistoricoRedefinirSenha : BaseEntity
    {
        public UsuarioHistoricoRedefinirSenha() { }
        public UsuarioHistoricoRedefinirSenha(int usuarioID,string ip, string email)
        {
            UsuarioID = usuarioID;
            Ip = ip;
            Email = email;
            Codigo = Guid.NewGuid();
            DataCadastro = Now;
            DataValidade = Now.AddHours(1);
        }

        public int UsuarioHistoricoRedefinirSenhaID { get; set; }
        public int UsuarioID { get; set; }
        public string Ip { get; set; }
        public string Email { get; set; }
        public Guid Codigo { get; set; }
        public DateTime DataValidade { get; set; }
        public DateTime DataCadastro { get; set; }
        public virtual Usuario Usuario { get; set; }
        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Ip))
                AdicionarQuebraDeRegra("Número do IP não foi informado!");

            if (string.IsNullOrEmpty(Email))
                AdicionarQuebraDeRegra("E-mail não foi informado!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data de cadastro não informada!");

            if (DataValidade == MinValue)
                AdicionarQuebraDeRegra("Data de validade não informada!");

            if (DataCadastro > DataValidade)
                AdicionarQuebraDeRegra("Data de validade inválida!");

            if (Codigo == Guid.Empty)
                AdicionarQuebraDeRegra("Código não informado!");

            return EhValido;
        }

        internal void ValidarRecuperacaoDeSenha(Guid codigo)
        {
            if (codigo == Guid.Empty || codigo != Codigo)
                AdicionarQuebraDeRegra("Código informado não é válido!");

            if(DataValidade < Now || Email != Usuario?.Email)
                AdicionarQuebraDeRegra("O prazo da solicitação da recuperação de senha expirou. Faça a solicitação novamente!");

        }
    }
}
