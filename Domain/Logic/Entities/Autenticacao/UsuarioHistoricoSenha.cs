namespace Domain.Logic.Entities.Autenticacao
{
    using System;
    using Architecture;
    public class UsuarioHistoricoSenha : BaseEntity
    {
        public UsuarioHistoricoSenha() {}

        public UsuarioHistoricoSenha(string senha, int usuarioID, int? usuarioHistoricoRedefinirSenhaID)
        {
            Senha = senha;
            DataCadastro = DateTime.Now;
            UsuarioCadastroID = usuarioID;
            UsuarioHistoricoRedefinirSenhaID = usuarioHistoricoRedefinirSenhaID;
        }

        public int UsuarioHistoricoSenhaID { get; set; }
        public int UsuarioID { get; set; }
        public string Senha { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioHistoricoRedefinirSenhaID { get; set; }

        public virtual Usuario Usuario { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual UsuarioHistoricoRedefinirSenha HistoricoRedefinirSenha  { get; set; }
        
        public override bool EstadoValido()
        {
            if(string.IsNullOrEmpty(Senha))
                AdicionarQuebraDeRegra("A senha não foi informada!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Data de cadastro não foi informada!");

            if(UsuarioCadastroID <=0)
                AdicionarQuebraDeRegra("Usuário de cadastro não foi informado!");

            return EhValido;
        }
    }
}
