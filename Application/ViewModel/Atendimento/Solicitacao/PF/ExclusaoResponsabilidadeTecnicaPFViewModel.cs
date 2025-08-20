namespace Application.ViewModel.Atendimento.Solicitacao.PF
{
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System.Collections.Generic;
    using System.Linq;

    public class ExclusaoResponsabilidadeTecnicaPFViewModel : SolicitanteViewModel
    {
        public int SolicitacaoID { get; set; }
        public int ProcessoPFExclusaoResponsabilidadeID { get; set; }
        public int ServicoID { get; set; }
        public string NumeroART { get; set; }
        public int? EmpresaPessoaID { get; set; }
        public int? TituloProfissionalID { get; set; }

        public List<ExclusaoResponsabilidadeTecnicaPFViewModel> ResponsabilidadeTecnicasExclusao { get; set; } = new List<ExclusaoResponsabilidadeTecnicaPFViewModel>();
        public List<QuadroTecnico> ResponsabilidadeTecnicas { get; set; } = new List<QuadroTecnico>();

        public void EstadoValido()
        {
            if (SolicitacaoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a solicitação!");

            if (!ResponsabilidadeTecnicasExclusao.Any(e => e.EmpresaPessoaID.HasValue))
                AdicionarQuebraDeRegra("Obrigatório informar ao menos uma empresa!");
            else if (ResponsabilidadeTecnicasExclusao.Any(e => e.EmpresaPessoaID.HasValue && !e.TituloProfissionalID.HasValue))
                AdicionarQuebraDeRegra("Obrigatório informar o Título quando a mesmo não estiver preenchido!");
        }

        public void EstadoValidoSubstituirArt()
        {
            if (SolicitacaoID <= 0 || ProcessoPFExclusaoResponsabilidadeID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o processo!");

            if (string.IsNullOrWhiteSpace(NumeroART))
                AdicionarQuebraDeRegra("Obrigatório informar a ART!");
        }
    }
}