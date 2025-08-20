namespace Application.ViewModel.Cadastro.RenovacaoTerco.OpcaoProfissionalRenovacaoTerco
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class OpcaoProfissionalRenovacaoTercoViewModel : BaseViewModel
    {
        public OpcaoProfissionalRenovacaoTercoViewModel()
        {
            OptarPeloTitulo = true;
            OptarPelaEntidadeClasse = true;
        }

        public DateTime DataFim { get; set; }
        public int ExercicioQuitacaoAnuidade { get; set; }
        public ETipoRenovacaoTerco TipoOpcaoValorID { get; set; }
        public DateTime DataLimiteQuitacaoAnuidade { get; set; }
        public bool OptarPelaEntidadeClasse { get; set; }
        public bool OptarPeloTitulo { get; set; }
        public int OpcaoProfissionalRenovacaoTercoID { get; set; }
        public int CalendarioRenovacaoTercoID { get; set; }
        public List<ProfissionalTituloRenovacaoTerco> Titulos { get; set; } = new List<ProfissionalTituloRenovacaoTerco>();
        public List<EntidadeClasseCalendarioRenovacaoTerco> EntidadesClasse { get; set; } = new List<EntidadeClasseCalendarioRenovacaoTerco>();

        public string labelBtnSalvar => $"SALVAR{(TipoOpcaoValorID == ETipoRenovacaoTerco.OPÇÃO_DO_TÍTULO ? " OPÇÃO DE TÍTULO" : string.Empty)}";

        [Required(ErrorMessage = "Campo Obrigatório!"), Display(Name = "SELECIONE O TÍTULO PROFISSIONAL para efeito do Artigo 10 parágrafo 3º da resolução 1071/15:")]
        public int? ProfissionalTituloRenovacaoTercoID { get; set; }

        [Required(ErrorMessage = "Campo Obrigatório!"), Display(Name = "Entidade Classe:")]
        public int? EntidadeClasseCalendarioRenovacaoTercoID { get; set; }
    }
}