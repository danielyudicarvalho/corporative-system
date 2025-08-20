namespace Application.ViewModel.Cadastro.EmpresaSistema.Visualizar
{
    using Anuidade.Cobranca.Manutencao;
    using Application.ViewModel.Anuidade.Profissional.Visualizar;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Anuidade;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Pessoa.Juridica.Visualizar;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using ViewModel.Anuidade.Empresa.Visualizar;

    public class VisualizarEmpresaSistemaViewModel : VisualizarPessoaJuridicaViewModel
    {
        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }

        [Display(Name = "Tipo Empresa Sistema:")]
        public ETipoEmpresaSistema? TipoEmpresaSistemaValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoEmpresaSistema SituacaoEmpresaSistemaValorID { get; set; }

        [Display(Name = "Motivo Situação:")]
        public EMotivoSituacaoEmpresaSistema? MotivoSituacaoValorID { get; set; }

        [Display(Name = "Tem Desconto 50%?")]
        public bool TemDesconto50PorCento { get; internal set; }

        [Display(Name = "Tipo Desconto:")]
        public ETipoDescontoAnuidade TipoDesconto50PorCento { get; internal set; }

        [Display(Name = "É Empresa Especial?:")]
        public bool EhEmpresaEspecial { get; internal set; }

        [Display(Name = "Capital Social Anuidade:")]
        public decimal CapitalSocialAnuidade { get; internal set; }

        [Display(Name = "É Visto?")]
        public bool EhVisto { get; internal set; }

        [Display(Name = "UF Registro Origem:")]
        public EUF UFRegistroOrigemID { get; set; }
        public string NumeroRegistroOrigem { get; set; }

        [Display(Name = "Data Registro:")]
        public DateTime? DataRegistro { get; set; }

        [Display(Name = "Data Validade Visto:")]
        public DateTime? DataValidadeVisto { get; set; }

        [Display(Name = "Data Emissão Visto:")]
        public DateTime? DataEmissaoVisto { get; set; }

        [Display(Name = "Restrição:")]
        public string Restricao { get; set; }

        [Display(Name = "Pontuação:")]
        public int Pontuacao { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacaoEmpresa { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacaoEmpresa { get; set; }


        //public List<VisualizarAnuidadeEmpresaViewModel> AnuidadeVisualizar => AnuidadesCrea.Union(AnuidadesEmDividaAtiva).ToList();

        public List<ResultadoConsultaAnuidadeCobrancaViewModel> CobrancasAnuidade { get; set; } = new List<ResultadoConsultaAnuidadeCobrancaViewModel>();
        public List<VisualizarQuadroTecnicoViewModel> ProfissionaisQuadroTecnicoAtivos { get; set; } = new List<VisualizarQuadroTecnicoViewModel>();
        public List<VisualizarQuadroTecnicoViewModel> ProfissionaisQuadroTecnicoInativos { get; set; } = new List<VisualizarQuadroTecnicoViewModel>();
        public List<VisualizarAnuidadeEmpresaViewModel> AnuidadesCrea { get; set; } = new List<VisualizarAnuidadeEmpresaViewModel>();
        public List<VisualizarAnuidadeEmpresaViewModel> AnuidadesEmDividaAtiva { get; set; } = new List<VisualizarAnuidadeEmpresaViewModel>();
        public List<VisualizarAnuidadeEmpresaViewModel> AnuidadesPrescritas { get; set; } = new List<VisualizarAnuidadeEmpresaViewModel>();
        public IEnumerable<VisualizarAnuidadeEmpresaViewModel> AnuidadesEcreaVisualizacao => AnuidadesCrea.Union(AnuidadesPrescritas);
        public List<BoletoGaleraPoco> ParcelamentosSistemaLegado { get; set; } = new List<BoletoGaleraPoco>();
        public List<AnuidadeEmpresaGaleraPoco> AnuidadesSistemaLegado { get; set; } = new List<AnuidadeEmpresaGaleraPoco>();
        public List<VisualizarEmpresaSistemaMovimentoViewModel> Movimentos { get; set; } = new List<VisualizarEmpresaSistemaMovimentoViewModel>();
    }
}