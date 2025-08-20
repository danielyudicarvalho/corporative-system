namespace Test.Logic.Builders.Autenticacao.Usuario
{
    using Domain.Logic.Entities.Autenticacao;
    using System;
    public class UsuarioHistoricoRedefinirSenhaBuilder
    {
        private int usuarioHistoricoRedefinirSenhaID;
        private int usuarioID;
        private string ip;
        private string email;
        private Guid codigo;
        private DateTime dataValidade;
        private DateTime dataCadastro;
        private Usuario usuario;

        public static UsuarioHistoricoRedefinirSenhaBuilder CriarUmNoovoHistoricoRedefinirSenhaBuilder()
        {
            return new UsuarioHistoricoRedefinirSenhaBuilder();
        }

        public UsuarioHistoricoRedefinirSenhaBuilder ComUsuarioHistoricoRedefinirSenhaID(int usuarioHistoricoRedefinirSenhaID)
        {
            this.usuarioHistoricoRedefinirSenhaID = usuarioHistoricoRedefinirSenhaID;
            return this;
        }

        public UsuarioHistoricoRedefinirSenhaBuilder ComUsuarioID(int usuarioID)
        {
            this.usuarioID = usuarioID;
            return this;
        }

        public UsuarioHistoricoRedefinirSenhaBuilder ComUsuario(Usuario usuario)
        {
            usuarioID = usuario.UsuarioID;
            this.usuario = usuario;
            return this;
        }


        public UsuarioHistoricoRedefinirSenhaBuilder ComIp(string ip)
        {
            this.ip = ip;
            return this;
        }

        public UsuarioHistoricoRedefinirSenhaBuilder ComEmail(string email)
        {
            this.email = email;
            return this;
        }

        public UsuarioHistoricoRedefinirSenhaBuilder ComCodigo(Guid codigo)
        {
            this.codigo = codigo;
            return this;
        }

        public UsuarioHistoricoRedefinirSenhaBuilder ComDataValidade(DateTime dataValidade)
        {
            this.dataValidade = dataValidade;
            return this;
        }

        public UsuarioHistoricoRedefinirSenhaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }


        public UsuarioHistoricoRedefinirSenha Criar()
        {
            return new UsuarioHistoricoRedefinirSenha
            {
                UsuarioHistoricoRedefinirSenhaID = usuarioHistoricoRedefinirSenhaID,
                UsuarioID = usuarioID,
                Codigo = codigo,
                Ip = ip,
                Email = email,
                DataValidade = dataValidade,
                DataCadastro = dataCadastro,
                Usuario =  usuario
            };
        }
    }
}
