namespace Application.ViewModel.Fiscalizacao.Postagem
{
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using ViewModel.Postagem;

    public class InformarNumeroARViewModel : InformarNumeroARPostagemViewModel
    {
        public AutoInfracao AutoInfracao { get; set; }
    }
}