namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    using System.Collections.Generic;
    using System.Linq;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;

    public class AreaResponsavelProcessoViewModel : BaseViewModel
    {
        public AreaResponsavelProcessoViewModel()
        {
            Historico = new List<HistoricoRelato>();
        }

        public int AreaResponsavelProcessoID { get; set; }
        public int ProcessoID { get; set; }
        public int AreaID { get; set; }
        public ESituacaoAreaResponsavelProcessoAtendimento? SituacaoValorID { get; set; }
        public string Relato { get; set; }
        public int? TituloProfissionalID { get; set; }
        public int? AreaResponsavelProcessoPaiID { get; set; }

        public AreaResponsavelProcesso AreaResponsavelProcessoPai { get; set; }
        public TituloProfissional TituloProfissional { get; set; }
        public Area Area { get; set; }
        public ProcessoViewModel Processo { get; set; }
        public UsuarioLogado Usuario { get; set; }

        public List<HistoricoRelato> Historico { get; set; }
        public List<int> ObterAreasAnteriores(List<int> areas = null, AreaResponsavelProcesso area = null)
        {
            areas = areas ?? new List<int>();
            if (new[] { ESituacaoAreaResponsavelProcessoAtendimento.SUBSTITUÍDO, ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO }.Contains(SituacaoValorID.Value) && areas.All(a => a != AreaResponsavelProcessoID))
                areas.Add(AreaResponsavelProcessoID);

            if (AreaResponsavelProcessoPaiID.HasValue)
            {
                if (areas.All(a => a != AreaResponsavelProcessoPaiID)) areas.Add(AreaResponsavelProcessoPaiID.Value);

                area = area ?? AreaResponsavelProcessoPai;
                if (area.AreaResponsavelProcessoPaiID.HasValue) ObterAreasAnteriores(areas, area.AreaResponsavelProcessoPai);
            }

            return areas;
        }
    }
}