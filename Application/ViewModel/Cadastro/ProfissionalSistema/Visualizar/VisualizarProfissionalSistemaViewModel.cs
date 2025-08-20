namespace Application.ViewModel.Cadastro.ProfissionalSistema.Visualizar
{
    using Anuidade.Cobranca.Manutencao;
    using Application.ViewModel.Cadastro.RenovacaoTerco.Calendario;
    using Application.ViewModel.Cadastro.RenovacaoTerco.EntidadeClasse;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Eleicao;
    using Pessoa.Fisica.Visualizar;
    using RenovacaoTerco.OpcaoProfissionalRenovacaoTerco;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using ViewModel.Anuidade.Profissional.Visualizar;
    using ViewModel.Cadastro.EmpresaSistema.Visualizar;

    public class VisualizarProfissionalSistemaViewModel : VisualizarPessoaFisicaViewModel
    {
        public EAbaVisualizarProfissionalSistema? AbaAtual { get; set; }

        [Display(Name = "Tipo Data Desconto:")]
        public ETipoDataDeDescontoProfissional? TipoDataDeDescontoValorID { get; set; }

        [Display(Name = "Situação Profissional:")]
        public ESituacaoProfissionalSistema SituacaoProfissionalValorID { get; set; }

        [Display(Name = "Motivo Situação:")]
        public EMotivoSituacaoProfissionalSistema? MotivoSituacaoValorID { get; set; }

        [Display(Name = "Tipo Critério Cobrança Anuidade:")]
        public ETipoCriterioCobrancaAnuidade TipoCriterioCobrancaAnuidade { get; protected set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }

        [Display(Name = "Pontuação:")]
        public int Pontuacao { get; set; }

        [Display(Name = "RNP (Registro Nacional do Profissional):")]
        public string RegistroNacionalProfissional { get; set; }

        [Display(Name = "UF Registro")]
        public EUF UFRegistroID { get; set; }

        [Display(Name = "Emite RA?")]
        public bool EmiteRA { get; set; }

        [Display(Name = "Dt. Registro:")]
        public DateTime? DataRegistro { get; set; }

        [Display(Name = "Dt. Solicitação Registro:")]
        public DateTime? DataSolicitacaoRegistro { get; set; }

        [Display(Name = "Teve Desconto Primeiro Registro?")]
        public bool TeveDescontoPrimeiroRegistro { get; set; }

        [Display(Name = "Dt. Início Desconto:")]
        public DateTime? DataInicioDesconto { get; set; }

        [Display(Name = "Situação:")]
        public ESituacao SituacaoValorID { get; set; }

        [Display(Name = "Possui RNP?")]
        public bool PossuiRNP { get; protected set; }

        [Display(Name = "Existe Anuidade Pendente de Transmissão?")]
        public bool ExisteAnuidadePendenteDeTransmissao { get; set; }

        [Display(Name = "Pode Obter Anuidades do Confea?")]
        public bool PodeObterAnuidadeDoConfea { get; set; }

        [Display(Name = "Dt. Trans. ao CONFEA:")]
        public DateTime? DataTransmissao { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacaoProfissional { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacaoProfissional { get; set; }
        public IList<CalendarioRenovacaoTercoViewModel> CalendariosRenovacao { get; set; } = new List<CalendarioRenovacaoTercoViewModel>();
        public IList<VisualizarCadernoVotacaoViewModel> CadernosVotacao { get; set; } = new List<VisualizarCadernoVotacaoViewModel>();
        public IList<VisualizarOpcaoProfissionalRenovacaoTercoRealizadaViewModel> OpcoesAtivasRenovacaoTerco { get; set; } = new List<VisualizarOpcaoProfissionalRenovacaoTercoRealizadaViewModel>();
        public IList<VisualizarOpcaoLocalVotacaoViewModel> OpcoesAtivasLocalVotacao { get; set; } = new List<VisualizarOpcaoLocalVotacaoViewModel>();
        public List<VisualizarProfissionalSistemaMovimentoViewModel> Movimentos { get; set; } = new List<VisualizarProfissionalSistemaMovimentoViewModel>();
        public List<ResultadoConsultaAnuidadeCobrancaViewModel> CobrancasAnuidade { get; set; } = new List<ResultadoConsultaAnuidadeCobrancaViewModel>();
        public List<VisualizarSolicitacaoBaixaAnuidadeViewModel> SolicitacoesBaixaAnuidade { get; set; } = new List<VisualizarSolicitacaoBaixaAnuidadeViewModel>();
        public List<VisualizarProfissionalTituloViewModel> Titulos { get; set; } = new List<VisualizarProfissionalTituloViewModel>();
        public List<VisualizarQuadroTecnicoViewModel> EmpresasValidas { get; set; } = new List<VisualizarQuadroTecnicoViewModel>();
        public List<VisualizarQuadroTecnicoViewModel> EmpresasInativas { get; set; } = new List<VisualizarQuadroTecnicoViewModel>();
        public List<VisualizarAnuidadeProfissionalViewModel> AnuidadesProfissionalEnviadas { get; set; } = new List<VisualizarAnuidadeProfissionalViewModel>();
        public List<VisualizarAnuidadeProfissionalViewModel> AnuidadesProfissionalRecebidas { get; set; } = new List<VisualizarAnuidadeProfissionalViewModel>();
        public List<VisualizarAnuidadeProfissionalViewModel> AnuidadesProfissionalECrea { get; set; } = new List<VisualizarAnuidadeProfissionalViewModel>();
        public List<VisualizarAnuidadeProfissionalViewModel> AnuidadesEmDividaAtiva { get; set; } = new List<VisualizarAnuidadeProfissionalViewModel>();
        public List<VisualizarAnuidadeProfissionalViewModel> AnuidadesPrescritas { get; set; } = new List<VisualizarAnuidadeProfissionalViewModel>();
        public List<BoletoGaleraPoco> ParcelamentosSistemaLegado { get; set; } = new List<BoletoGaleraPoco>();
        public List<AnuidadeProfissionalGaleraPoco> AnuidadesSistemaLegado { get; set; } = new List<AnuidadeProfissionalGaleraPoco>();
        public List<VisualizarProfissionalSistemaAnotacaoCursoViewModel> CursosAtivos { get; set; } = new List<VisualizarProfissionalSistemaAnotacaoCursoViewModel>();
        public List<VisualizarProfissionalSistemaAnotacaoCursoViewModel> CursosCancelados { get; set; } = new List<VisualizarProfissionalSistemaAnotacaoCursoViewModel>();

        public IEnumerable<VisualizarAnuidadeProfissionalViewModel> AnuidadesEcreaVisualizacao => AnuidadesProfissionalECrea.Union(AnuidadesPrescritas);

        public string AbaAtiva(EAbaVisualizarProfissionalSistema aba)
        {
            return !AbaAtual.HasValue && aba == EAbaVisualizarProfissionalSistema.Cadastro || aba == AbaAtual ? "active" : string.Empty;
        }
    }

    public enum EAbaVisualizarProfissionalSistema
    {
        Cadastro = 1,
        Anuidade = 2,
        AnotacaoCurso = 3
    }
}