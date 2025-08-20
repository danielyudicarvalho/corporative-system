namespace Application.Interfaces.Modules.Atendimento.Certidao.PJ
{
    using ViewModel.Atendimento.Certidao;

    public interface IConsultaPublicaCertidaoPessoaJuridicaApplication
    {
        ConsultaPublicaCertidaoViewModel ConsultarCertidao(ConsultaPublicaCertidaoViewModel viewModel);
    }
}