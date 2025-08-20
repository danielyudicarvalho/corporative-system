using System;
using Application.ViewModel.Autenticacao.Usuario;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Administracao;

namespace Application.ViewModel.Art.TOS
{
    public class VisualizarGrupoArtViewModel
    {
        public VisualizarGrupoArtViewModel()
        {
            //GrupoArtFilhas = new List<VisualizarGrupoArtViewModel>();
        }
        public int GrupoArtID { get; set; }
        public string Descricao { get; set; }
        public int? GrupoArtPaiID { get; set; }

        public ESituacaoGrupoArt SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public string NumeroDecisao { get; set; }
        public EAreaInstancia? AreaID { get; set; }

        public UsuarioViewModel UsuarioCadastro { get; set; }
        public UsuarioViewModel UsuarioAtualizacao { get; set; }
        public VisualizarGrupoArtViewModel GrupoArtPai { get; set; }

        //public List<VisualizarGrupoArtViewModel> GrupoArtFilhas { get; set; }
    }
}
