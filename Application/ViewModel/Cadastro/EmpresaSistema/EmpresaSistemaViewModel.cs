using Application.ViewModel.Anuidade.Empresa;

namespace Application.ViewModel.Cadastro.EmpresaSistema
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Pessoa;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Galera.Financeiro;
    using System;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Financeiro;

    public class EmpresaSistemaViewModel : PessoaJuridicaViewModel
    {
        public EmpresaSistemaViewModel()
        {
            Parcelamentos = new List<BoletoGaleraPoco>();
            AnuidadesGalera = new List<AnuidadeEmpresaGaleraPoco>();
            EmpresaSistemaMovimentos = new List<EmpresaSistemaMovimento>();
            Solicitacoes = new List<Solicitacao>();
            ProfissionaisQuadroTecnicoValidos = new List<QuadroTecnico>();
            ProfissionaisQuadroTecnico = new List<QuadroTecnico>();
            AnuidadesEmpresaValidas = new List<AnuidadeEmpresaViewModel>();
        }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }

        [Display(Name = "Tipo Empresa Sistema:")]
        public ETipoEmpresaSistema? TipoEmpresaSistemaValorID { get; set; }

        public ESituacaoEmpresaSistema SituacaoEmpresaSistemaValorID { get; set; }

        public EMotivoSituacaoEmpresaSistema? MotivoSituacaoValorID { get; set; }

        public bool TemDesconto50PorCento { get; internal set; }

        public bool EhEmpresaEspecial { get; internal set; }

        public decimal CapitalSocialAnuidade { get; internal set; }

        public bool EhVisto { get; internal set; }

        public EUF UFRegistroOrigemID { get; set; }

        public string NumeroRegistroOrigem { get; set; }

        public DateTime? DataValidadeVisto { get; set; }

        public DateTime? DataEmissaoVisto { get; set; }

        public string Restricao { get; set; }

        public int Pontuacao { get; set; }

        public List<EmpresaSistemaMovimento> EmpresaSistemaMovimentos { get; set; }
        public List<Solicitacao> Solicitacoes { get; set; }
        public List<QuadroTecnico> ProfissionaisQuadroTecnicoValidos { get; internal set; }
        public List<QuadroTecnico> ProfissionaisQuadroTecnico { get; set; }
        public List<Titulo> Anuidades { get; internal set; }
        public IEnumerable<AnuidadeEmpresaViewModel> AnuidadesEmpresaValidas { get; set; }
        public List<BoletoGaleraPoco> Parcelamentos { get; set; }
        public List<AnuidadeEmpresaGaleraPoco> AnuidadesGalera { get; set; }
    }
}