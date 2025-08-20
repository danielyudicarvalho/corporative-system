namespace Application.ViewModel.Cadastro.ProfissionalSistema
{
    using Anuidade.Profissional;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Pessoa;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ProfissionalSistemaViewModel : PessoaFisicaViewModel
    {
        public ETipoDataDeDescontoProfissional? TipoDataDeDescontoValorID { get; set; }
        public ESituacaoProfissionalSistema SituacaoProfissionalValorID { get; set; }
        public EMotivoSituacaoProfissionalSistema? MotivoSituacaoValorID { get; set; }
        public ETipoCriterioCobrancaAnuidade TipoCriterioCobrancaAnuidade { get; protected set; }
        public EUF UFRegistroID { get; set; }
        public bool EmiteRA { get; set; }
        public DateTime? DataRegistro { get; set; }
        public DateTime? DataInicioDesconto { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public bool PossuiRNP { get; protected set; }
        public int Idade { get; set; }
        public bool ExisteAnuidadePendenteDeTransmissao { get; set; }
        public bool PodeObterAnuidadeDoConfea { get; set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }

        [Display(Name = "Pontuação:")]
        public int Pontuacao { get; set; }

        [Display(Name = "RNP (Registro Nacional do Profissional):")]
        public string RegistroNacionalProfissional { get; set; }

        public List<ProfissionalTitulo> Titulos { get; set; } = new List<ProfissionalTitulo>();
        public List<Solicitacao> Solicitacoes { get; set; } = new List<Solicitacao>();
        public List<QuadroTecnico> EmpresasValidas { get; set; } = new List<QuadroTecnico>();
        public List<QuadroTecnico> Empresas { get; set; } = new List<QuadroTecnico>();
        public List<AnuidadeProfissionalViewModel> AnuidadesProfissionalValidas { get; set; } = new List<AnuidadeProfissionalViewModel>();
        public List<AnuidadeProfissionalViewModel> AnuidadesProfissionalRecebidas { get; set; } = new List<AnuidadeProfissionalViewModel>();
        public List<AnuidadeProfissionalViewModel> AnuidadesProfissionalEnviadas { get; set; } = new List<AnuidadeProfissionalViewModel>();
        public List<BoletoGaleraPoco> Parcelamentos { get; set; } = new List<BoletoGaleraPoco>();
        public List<AnuidadeProfissionalGaleraPoco> AnuidadesGalera { get; set; } = new List<AnuidadeProfissionalGaleraPoco>();
        public List<SolicitacaoBaixaAnuidade> SolicitacoesBaixaAnuidade { get; set; } = new List<SolicitacaoBaixaAnuidade>();
        public List<ProfissionalSistemaMovimento> Movimentos { get; set; } = new List<ProfissionalSistemaMovimento>();
        public List<ProfissionalTitulo> TitulosValidos { get; internal set; } = new List<ProfissionalTitulo>();
    }
}