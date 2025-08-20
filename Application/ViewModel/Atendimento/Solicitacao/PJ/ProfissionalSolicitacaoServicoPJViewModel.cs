namespace Application.ViewModel.Atendimento.Solicitacao.PJ
{
    using Art.Visualizar;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    [Serializable]
    public class ProfissionalSolicitacaoServicoPJViewModel
    {
        public ProfissionalSolicitacaoServicoPJViewModel()
        {
            ProfissionaisSistema = new List<SelectListItem>();
            TitulosProfissional = new List<SelectListItem>();
            ResponsaveisTecnicos = new List<QuadroTecnico>();
            ResponsaveisTecnicosSolicitacao = new List<SolicitacaoPessoaJuridicaItem>();
        }

        public int SolicitacaoPessoaJuridicaItemID { get; set; }
        public int ServicoID { get; set; }
        public EServicoPessoaJuridica ServicoPessoaJuridicaValorID => (EServicoPessoaJuridica)ServicoID;
        public int SolicitacaoID { get; set; }
        public bool RequerExcepcionalidade { get; set; }
        public int? SolicitacaoExcepcionalidadeID { get; set; }
        public ETipoEmpresa TipoEmpresaValorID { get; set; }

        [Display(Name = "Profissional Sistema:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? ProfissionalSistemaID { get; set; }
        public IEnumerable<SelectListItem> ProfissionaisSistema { get; set; }

        [Display(Name = "Título do Profissional:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? TituloProfissionalID { get; set; }
        public IEnumerable<SelectListItem> TitulosProfissional { get; set; }

        [Display(Name = "Carga Horária de Trabalho Diária:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? CargaHorariaTrabalhoDiaria { get; set; }
        public List<SelectListItem> Horarios
        {
            get
            {
                if (TipoEmpresaValorID == ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA || new[]
                {
                    EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                    EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial
                }.Contains((EServicoPessoaJuridica)ServicoID))
                {
                    int[] h = { 2 };
                    return h.Select(ch => new SelectListItem { Value = ch.ToString(), Text = ch.ToString(), Selected = ch == CargaHorariaTrabalhoDiaria }).ToList();
                }

                //TFS 3115
                //int[] h = { 4, 6, 8 };
                //return h.Select(ch => new SelectListItem { Value = ch.ToString(), Text = ch.ToString(), Selected = ch == CargaHorariaTrabalhoDiaria });

                var hora = 1;
                var horasSelect = new List<SelectListItem> { new SelectListItem { Value = hora.ToString(), Text = hora.ToString(), Selected = hora == CargaHorariaTrabalhoDiaria } };
                while (hora < 24)
                {
                    hora++;
                    horasSelect.Add(new SelectListItem { Value = hora.ToString(), Text = hora.ToString(), Selected = hora == CargaHorariaTrabalhoDiaria });
                }

                return horasSelect;
            }
        }

        [Display(Name = "Forma de Contratação:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EFormaContratacao? FormaContratacaoValorID { get; set; }

        [Display(Name = "Forma de Contratação:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EFormaContratacaoEmpresaEspecial? FormaContratacaoEmpresaEspecialValorID { get; set; }

        [Display(Name = "Prolabore/Remuneração:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string ProlaboreRemuneracao { get; set; }

        [Display(Name = "Cargo que Desempenha:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ECargoDesempenho? CargoDesempenhoValorID { get; set; }

        [Display(Name = "Vínculo Empregatício:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EVinculoEmpregaticio? VinculoEmpregaticioValorID { get; set; }

        [Display(Name = "ART de Cargo/Função:")]
        public string NumeroArt { get; set; }

        public bool EmpresaEhForaMS { get; set; }

        [Display(Name = "Profissional consta como Responsável Técnico na certidão da empresa do CREA de origem?"), Required(ErrorMessage = "Campo Obrigatório!")]
        public bool ConstaComoResponsavelNaCertidao { get; set; }

        [Display(Name = "Deseja vincular uma solicitação de excepcionalidade para o profissional?")]
        public bool? VincularSolicitacaoExcepcionalidade { get; set; }

        public string[] ResponsavelIDExcluir { get; set; }
        public IEnumerable<QuadroTecnico> ResponsaveisTecnicos { get; set; }

        public bool ServicoPodeRequererExcepcionalidade => !new[] { EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial, EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial }.Contains((EServicoPessoaJuridica)ServicoID);
        public SolicitantePJViewModel Solicitante { get; set; }
        public ProfissionalSistema ProfissionalSistema { get; set; }
        public EmpresaSistema EmpresaSistema { get; set; }
        public IEnumerable<SolicitacaoPessoaJuridicaItem> ResponsaveisTecnicosSolicitacao { get; set; }
        public bool Excluido { get; set; }
        public string ActionRetorno { get; set; }
        public VisualizarArtViewModel Art { get; set; }
    }
}