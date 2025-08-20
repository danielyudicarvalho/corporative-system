namespace Application.ViewModel.Art.ArtSubstituicao
{
    using Base;
    using Domain.Logic.ConstantTypes.Art;
    using Autenticacao.Usuario;

    public class ResultadoPesquisaArtSubstituicaoViewModel : BaseViewModel
    {
        public int ArtSubstituicaoID { get; set; }
        public ESituacaoAprovacaoSubstituicaoART SituacaoAnaliseValorID { get; set; }
        public int UsuarioCadastroID { get; set; }

        public ResultadoPesquisaARTViewModel Art { get; set; }
        public UsuarioViewModel UsuarioCadastro { get; set; }

        public bool PodeDeferirIndeferir { get; set; }
    }
}