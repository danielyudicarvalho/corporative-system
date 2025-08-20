namespace Application.ViewModel.Reuniao.Convocacao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.Linq;

    public class AdicionarConvocadoConvocacaoGeradaViewModel : BaseViewModel
    {
        public int ReuniaoConvocacaoID { get; set; }
        public int ReuniaoPautaID { get; set; }
        public EFinalidadeReuniao FinalidadeValorID { get; set; }
        public int AreaID { get; set; }
        public AdicionarConvocadoViewModel Convocado { get; set; }
        public AdicionarConvocadoIntegranteViewModel Presidente { get; set; }

        public List<AdicionarConvocadoConselheiroViewModel> Conselheiros { get; set; } = new List<AdicionarConvocadoConselheiroViewModel>();
        public List<AdicionarConvocadoIntegranteViewModel> Integrantes { get; set; } = new List<AdicionarConvocadoIntegranteViewModel>();

        public List<int> ObterListaConselheirosOuIntegrantesSelecionados()
        {
            var conselheirosOuIntegrantes = new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Câmara_especializada }.Contains(FinalidadeValorID) ?
                Conselheiros.Where(c => c.ConselheiroSelecionado || c.ConselheiroSuplenteSelecionado).Select(conselheiro => conselheiro.ConselheiroSelecionado ? conselheiro.ProfissionalSistemaConselheiroID : conselheiro.ProfissionalSistemaConselheiroSuplenteID ?? 0).ToList() :
                new[] { EFinalidadeReuniao.Diretoria, EFinalidadeReuniao.Comissão }.Contains(FinalidadeValorID) ?
                Integrantes.Where(c => c.Selecionado).Select(integrante => integrante.PessoaAreaID).ToList() : new List<int>();

            return conselheirosOuIntegrantes;
        }
    }
}