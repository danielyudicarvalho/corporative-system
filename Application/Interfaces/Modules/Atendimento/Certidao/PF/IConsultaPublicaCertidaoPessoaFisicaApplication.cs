namespace Application.Interfaces.Modules.Atendimento.Certidao.PF
{
    using Application.ViewModel.Atendimento.Certidao;
    public interface IConsultaPublicaCertidaoPessoaFisicaApplication 
    {
        ConsultaPublicaCertidaoViewModel ConsultarCertidao(ConsultaPublicaCertidaoViewModel viewModel);
    }
}
