using Application.ViewModel.Receituario.ConsultaPublica;

namespace Application.Interfaces.Modules.Receiturario
{
    public interface IConsultaPublicaReceitaAgronomicaApplication
    {
        ConsultaPublicaReceitaAgronomicaViewModel ConsultarReceita(ConsultaPublicaReceitaAgronomicaViewModel viewModel);
    }
}
