using System;
using Application.ViewModel.Art.Atividade;
using Application.ViewModel.Art.TOS;
using Application.ViewModel.Autenticacao.Usuario;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Art.Cub
{
    public class CubAtividadeTipoObraServicoArtViewModel
    {
        public int CubAtividadeTipoObraServicoArtID { get; set; }
        public int AtividadeArtID { get; set; }
        public int TipoObraServicoArtID { get; set; }
        public int? TipoObraServicoComplementoArtID { get; set; }
        public ESituacaoCubAtividadeTipoObraServicoArt SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool Selecionado { get; set; }

        public AtividadeArtViewModel AtividadeArt { get; set; }
        public VisualizarTipoObraServicoArtViewModel TipoObraServicoArt { get; set; }
        public VisualizarTipoObraServicoArtViewModel TipoObraServicoArtComplemento { get; set; }
        public UsuarioViewModel UsuarioCadastro { get; set; }
        public UsuarioViewModel UsuarioAtualizacao { get; set; }
    }
}
