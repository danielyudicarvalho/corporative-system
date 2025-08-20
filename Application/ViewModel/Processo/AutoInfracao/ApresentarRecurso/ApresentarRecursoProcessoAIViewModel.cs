namespace Application.ViewModel.Processo.AutoInfracao.ApresentarRecurso
{
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Cadastro.EmpresaSistema;
    using Cadastro.ProfissionalSistema;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Fiscalizacao.DefesaRecurso;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class ApresentarRecursoProcessoAIViewModel : BaseViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string CpfCnpjAutuado { get; set; }
        public string NomeAutuado { get; set; }
        public int? FichaVisitaID { get; set; }

        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número do Protocolo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Justificativa { get; set; }

        [Display(Name = "Informar e-mail para acompanhamento da defesa:"), StringLength(156, ErrorMessage = "Máximo 156 caracteres!")]
        public string Email { get; set; }

        [Display(Name = "Nome:"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Nome { get; set; }

        [Display(Name = "CPF:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Número do Registro:"), StringLength(20, ErrorMessage = "Máximo 20 caracteres!")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Tipo do Registro:")]
        public ETipoResponsavelDefesaFiscalizacao? TipoRegistroValorID { get; set; }

        [Display(Name = "UF de Registro:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EUF? UFRegistroID { get; set; }

        [Display(Name = "Profissional Sistema:")]
        public int? ProfissionalPessoaID { get; set; }
        public List<ProfissionalSistemaViewModel> Profissionais { get; set; } = new List<ProfissionalSistemaViewModel>();

        [Display(Name = "Empresa Sistema:")]
        public int? EmpresaPessoaID { get; set; }
        public List<EmpresaSistemaViewModel> Empresas { get; set; } = new List<EmpresaSistemaViewModel>();

        public List<NovoAnexoViewModel> Anexos { get; set; } = new List<NovoAnexoViewModel>();
        public List<ArtRrtDefesaRecursoViewModel> ArtsRrts { get; set; } = new List<ArtRrtDefesaRecursoViewModel>();
        public ProcessoAutoInfracaoViewModel ProcessoAutoInfracao { get; set; }

        public string StyleDivArtRrt => TipoRegistroValorID.HasValue && new[] { ETipoResponsavelDefesaFiscalizacao.CAU, ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA }.Contains(TipoRegistroValorID.Value) ? string.Empty : "style=display:none;";
        public string LabelDivArtRrt => TipoRegistroValorID.HasValue && ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA == TipoRegistroValorID ? "ART's" : ETipoResponsavelDefesaFiscalizacao.CAU == TipoRegistroValorID ? "RRT's" : string.Empty;
        public string StyleDivNumeroRegistroUFRegistro => TipoRegistroValorID.HasValue && !new[] { ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA, ETipoResponsavelDefesaFiscalizacao.EMPRESA_DO_SISTEMA }.Contains(TipoRegistroValorID.Value) ? string.Empty : "style=display:none;";
        public string StyleDivProfissional => ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA == TipoRegistroValorID ? string.Empty : "style=display:none;";
        public string StyleDivEmpresa => ETipoResponsavelDefesaFiscalizacao.EMPRESA_DO_SISTEMA == TipoRegistroValorID ? string.Empty : "style=display:none;";
        public bool BloquearCampoCpfCnpjNome => UsuarioLogado != null && (UsuarioLogado.EhProfissionalSistema || UsuarioLogado.EhEmpresaSistema);
        public bool EhRecursoExterno => UsuarioLogado == null || UsuarioLogado.UsuarioID == 0;

        public void ConfigurarParaApresentarRecurso(ProfissionalSistemaViewModel profissionalSistemaViewModel, EmpresaSistemaViewModel empresaSistemaViewModel, ApresentarRecursoProcessoAIViewModel apresentarRecursoProcessoAIViewModel)
        {
            ConfigurarParaApresentarRecursoProcessoAI(apresentarRecursoProcessoAIViewModel, profissionalSistemaViewModel, empresaSistemaViewModel);
        }

        public void ConfigurarParaApresentarRecurso()
        {
            ConfigurarParaApresentarRecursoProcessoAI(null, null, null);
        }

        private void ConfigurarParaApresentarRecursoProcessoAI(ApresentarRecursoProcessoAIViewModel apresentarRecursoProcessoAIViewModel, ProfissionalSistemaViewModel profissionalSistemaViewModel, EmpresaSistemaViewModel empresaSistemaViewModel)
        {
            if (profissionalSistemaViewModel != null)
            {
                Profissionais.Clear();
                Profissionais.Add(profissionalSistemaViewModel);
            }

            if (empresaSistemaViewModel != null)
            {
                Empresas.Clear();
                Empresas.Add(empresaSistemaViewModel);
            }

            if (apresentarRecursoProcessoAIViewModel != null)
            {
                NumeroProtocoloFormatado = apresentarRecursoProcessoAIViewModel.NumeroProtocoloFormatado;
                CpfCnpjAutuado = apresentarRecursoProcessoAIViewModel.CpfCnpjAutuado;
                NomeAutuado = apresentarRecursoProcessoAIViewModel.NomeAutuado;
                ProcessoAutoInfracao = apresentarRecursoProcessoAIViewModel.ProcessoAutoInfracao;
                ProcessoAutoInfracaoID = apresentarRecursoProcessoAIViewModel.ProcessoAutoInfracaoID;
                Email = string.IsNullOrWhiteSpace(Email) ? apresentarRecursoProcessoAIViewModel.Email : Email;
            }

            if (!EhRecursoExterno)
            {
                Nome = string.IsNullOrWhiteSpace(Nome) ? UsuarioLogado.EhFuncionarioDoCrea ? string.Empty : UsuarioLogado.Nome : Nome;
                CpfCnpj = string.IsNullOrWhiteSpace(CpfCnpj) ? UsuarioLogado.EhFuncionarioDoCrea ? string.Empty : UsuarioLogado.CPF : CpfCnpj;
            }
            else if (!CpfCnpjAutuado.ValidarCPF())
            {
                CpfCnpj = string.Empty;
                Nome = string.Empty;
            }
        }
    }
}