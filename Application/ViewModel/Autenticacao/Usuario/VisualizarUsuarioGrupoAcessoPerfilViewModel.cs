namespace Application.ViewModel.Autenticacao.Usuario
{
    using Domain.Logic.ConstantTypes;

    public class VisualizarUsuarioGrupoAcessoPerfilViewModel
    {
        public int UsuarioID { get; set; }
        public string CpfUsuario { get; set; }
        public string NomeUsuario { get; set; }
        public ESituacao SituacaoID { get; set; }
        public ESituacao SituacaoUsuarioID { get; set; }
    }
}