namespace Application.ViewModel.Art.ArtSubstituicao
{
    using Visualizar;
    using System.Collections.Generic;
    using Autenticacao.Usuario;
    using Domain.Logic.ConstantTypes.Art;
    using System;
    using Base;

    public class ArtSubstituicaoViewModel : BaseViewModel
    {
        public ArtSubstituicaoViewModel()
        {
            MotivosIndeferimento = new List<ArtMotivoIndeferimentoSubstituicaoViewModel>();
        }

        public int ArtSubstituicaoID { get; set; }
        public ESituacaoAprovacaoSubstituicaoART SituacaoAnaliseValorID { get; set; }
        public int? UsuarioAnaliseID { get; set; }
        public DateTime? DataAnalise { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public VisualizarArtViewModel Art { get; set; }
        public UsuarioViewModel UsuarioAnalise { get; set; }
        public UsuarioViewModel UsuarioCadastro { get; set; }

        public IEnumerable<ArtMotivoIndeferimentoSubstituicaoViewModel> MotivosIndeferimento { get; set; }

        public bool PodeDeferirIndeferir { get; set; }
    }
}