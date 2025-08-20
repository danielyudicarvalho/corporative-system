namespace Application.ViewModel.GestaoDocumento.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using System;

    public class VisualizarGeDocNivelAcessoViewModel
    {
        public int GeDocNivelAcessoID { get; set; }
        public int GeDocID { get; set; }
        public int? PerfilID { get; set; }
        public EGrupoPerfil GrupoPerfilValorID { get; set; }
        public ESituacaoGeDocNivelAcesso SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public  string Perfil { get; set; }
        public  string GrupoAcesso { get; set; }
        public  string UsuarioCadastro { get; set; }
        public  string UsuarioAtualizacao { get; set; }
    }
}