namespace Wcf.Receituario.Externa
{
    using Application.Interfaces.Modules.Receiturario.Externa;
    using Application.ViewModel.Receituario.Externa;

    public class ReceitaAgronomicaExternaService : IReceitaAgronomicaExternaService
    {
        private readonly IReceitaAgroExternaApplication _receitaAgroExternaApp;

        public ReceitaAgronomicaExternaService(IReceitaAgroExternaApplication receitaAgroExternaApp)
        {
            _receitaAgroExternaApp = receitaAgroExternaApp;
        }

        public RetornoReceitaAgroExternaViewModel TransmitirReceitaAgronomica(ReceitaAgroExternaRecebimentoViewModel receitaAgroExterna)
        {
            return _receitaAgroExternaApp.Inserir(receitaAgroExterna);
        }

        public RetornoConsultaReceitaAgroExternaViewModel ConsultarReceitaAgronomica(ConsultaReceitaAgroExternaWbsViewModel consultaReceitaAgroExterna)
        {
            return _receitaAgroExternaApp.ObterPorCpfNumeroReceitaExterna(consultaReceitaAgroExterna);
        }
    }
}