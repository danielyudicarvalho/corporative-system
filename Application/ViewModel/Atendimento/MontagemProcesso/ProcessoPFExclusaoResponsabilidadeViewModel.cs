using Domain.Logic.Entities.Cadastro.PJ.Empresa;

namespace Application.ViewModel.Atendimento.MontagemProcesso
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System;

    public class ProcessoPFExclusaoResponsabilidadeViewModel
    {
        public int ProcessoPFExclusaoResponsabilidadeID { get; set; }
        public int? SolicitacaoPFExclusaoResponsabilidadeID { get; set; }
        public int ProcessoPessoaFisicaID { get; set; }
        public int EmpresaSistemaID { get; set; }
        public string NumeroArt { get; set; }
        public int? ArtID { get; set; }
        public int TituloProfissionalID { get; set; }
        public int? ProcessoPFExclusaoResponsabilidadeAnteriorID { get; set; }
        public ESituacaoProcessoPFExclusaoResponsabilidade SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public TituloProfissional TituloProfissional { get; set; }
        public SolicitacaoPFExclusaoResponsabilidade SolicitacaoPFExclusaoResponsabilidade { get; set; }
        public ProcessoPessoaFisica ProcessoPessoaFisica { get; set; }
        public EmpresaSistema EmpresaSistema { get; set; }
        public Art Art { get; set; }
        public ProcessoPFExclusaoResponsabilidade ProcessoPFExclusaoResponsabilidadeAnterior { get; set; }

        public bool ArtPodeSerImpressa { get; set; }
    }
}