using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Atendimento;
using Domain.Logic.Entities.Atendimento;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.Entities.Cadastro.PF.Profissional;
using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;

namespace Application.ViewModel.Atendimento.MontagemProcesso
{
    public class ResponsavelTecnicoProcessoPessoaJuridicaViewModel
    {
        public int ResponsavelTecnicoProcessoPessoaJuridicaID { get; set; }
        public int ProcessoID { get; set; }
        public int? SolicitacaoPessoaJuridicaItemID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int? TituloProfissionalID { get; set; }
        public int? CargaHorariaTrabalhoDiaria { get; set; }
        public EFormaContratacao? FormaContratacaoValorID { get; set; }
        public string ProlaboreRemuneracao { get; set; }
        public ECargoDesempenho? CargoDesempenhoValorID { get; set; }
        public EVinculoEmpregaticio? VinculoEmpregaticioValorID { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public int? ArtID { get; set; }
        public string NumeroArt { get; set; }
        public bool ConstaComoResponsavelNaCertidao { get; set; }
        public bool RequerExcepcionalidade { get; set; }
        public int? SolicitacaoExcepcionalidadeID { get; set; }
        public bool VincularSolicitacaoExcepcionalidade { get; set; }
        public int? ResponsavelTecnicoProcessoPessoaJuridicaAnteriorID { get; set; }
        public ESituacaoResponsavelTecnicoProcessoPessoaJuridica SituacaoValorID { get; set; }

        public ProcessoPessoaJuridica ProcessoPessoaJuridica { get; set; }
        public ProfissionalSistema ResponsavelTecnico { get; set; }
        public TituloProfissional TituloProfissional { get; set; }
        public Domain.Logic.Entities.Art.Art Art { get; set; }
        public SolicitacaoPessoaJuridicaItem SolicitacaoPessoaJuridicaItem { get; set; }
        public Domain.Logic.Entities.Atendimento.Solicitacao SolicitacaoExcepcionalidade { get; set; }
        public ResponsavelTecnicoProcessoPessoaJuridica ResponsavelTecnicoProcessoPessoaJuridicaAnterior { get; set; }

        /// <summary>
        /// Campo utilizado na solicitação do serviço de regularização da PJ
        /// </summary>
        public bool ProfissionalParaExclusao => !CargaHorariaTrabalhoDiaria.HasValue && !FormaContratacaoValorID.HasValue && string.IsNullOrWhiteSpace(ProlaboreRemuneracao);
    }
}