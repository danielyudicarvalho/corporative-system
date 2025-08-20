using System;

namespace Application.ViewModel.Autenticacao.Usuario
{
    public class AdicionarUsuarioHistoricoLoginViewModel
    {
        public int UsuarioID { get; set; }
        public int GrupoAcessoPerfilID { get; set; }
        public string Ip { get; set; }
        public Guid? UsuarioAcessoGovBrID { get; set; }
    }
}