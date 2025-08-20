using System;
using Application.ViewModel.Autenticacao.Usuario;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Administracao;

namespace Application.ViewModel.Art.TOS
{
    public class VisualizarTipoObraServicoArtViewModel
    {
        public VisualizarTipoObraServicoArtViewModel()
        {
           // TipoObraServicoArtFilhos = new List<VisualizarTipoObraServicoArtViewModel>();
        }

        public int TipoObraServicoArtID { get; set; }
        public int GrupoArtID { get; set; }
        public string Descricao { get; set; }
        public int? TipoObraServicoArtPaiID { get; set; }
        public ESituacaoGrupoArt SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string DescricaoCompleta { get; set; }

        public string NumeroDecisao { get; set; }
        public EAreaInstancia? AreaID { get; set; }
        public  UsuarioViewModel UsuarioCadastro { get; set; }
        public  UsuarioViewModel UsuarioAtualizacao { get; set; }
        public  VisualizarGrupoArtViewModel GrupoArt { get; set; }
        public  VisualizarTipoObraServicoArtViewModel TipoObraServicoArtPai { get; set; }
        //public  List<VisualizarTipoObraServicoArtViewModel> TipoObraServicoArtFilhos { get; set; }
    }
}
