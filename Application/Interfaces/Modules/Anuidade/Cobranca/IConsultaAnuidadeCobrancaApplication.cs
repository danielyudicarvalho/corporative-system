namespace Application.Interfaces.Modules.Anuidade.Cobranca
{
    using Architecture;
    using System.Collections.Generic;
    using ViewModel.Anuidade.Cobranca.Manutencao;

    public interface IConsultaAnuidadeCobrancaApplication : IBasePaginacaoApplication<ConsultaAnuidadeCobrancaViewModel>
    {
        List<int> ObterExerciciosUtilizados();
    }
}