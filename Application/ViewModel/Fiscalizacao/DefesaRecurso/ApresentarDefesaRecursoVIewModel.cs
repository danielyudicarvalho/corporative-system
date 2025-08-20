using Domain.Logic.Entities.Cadastro.PF.Profissional;
using Domain.Logic.Entities.Cadastro.PJ.Empresa;

namespace Application.ViewModel.Fiscalizacao.DefesaRecurso
{
    using Base;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class ApresentarDefesaRecursoViewModel : BaseViewModel
    {
        public ApresentarDefesaRecursoViewModel()
        {
            ArtsRrts = new List<ArtRrtDefesaRecursoViewModel>();
            Profissionais = new List<ProfissionalSistema>();
            Empresas = new List<EmpresaSistema>();
            Anexos = new List<Anexo>();
        }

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
        public IEnumerable<ProfissionalSistema> Profissionais { get; set; }

        [Display(Name = "Empresa Sistema:")]
        public int? EmpresaPessoaID { get; set; }
        public IEnumerable<EmpresaSistema> Empresas { get; set; }

        public string CpfCnpjNotificadoAutuado { get; set; }
        public string Numero { get; set; }
        public List<Anexo> Anexos { get; set; }
        public List<ArtRrtDefesaRecursoViewModel> ArtsRrts { get; set; }
        public Protocolo Protocolo { get; set; }
        public int? FichaVisitaID { get; set; }

        public string StyleDivArtRrt => TipoRegistroValorID.HasValue && new[] { ETipoResponsavelDefesaFiscalizacao.CAU, ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA }.Contains(TipoRegistroValorID.Value) ? string.Empty : "style=display:none;";
        public string LabelDivArtRrt => TipoRegistroValorID.HasValue && ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA == TipoRegistroValorID ? "ART's" : ETipoResponsavelDefesaFiscalizacao.CAU == TipoRegistroValorID ? "RRT's" : string.Empty;
        public string StyleDivNumeroRegistroUFRegistro => TipoRegistroValorID.HasValue && !new[] { ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA, ETipoResponsavelDefesaFiscalizacao.EMPRESA_DO_SISTEMA }.Contains(TipoRegistroValorID.Value) ? string.Empty : "style=display:none;";
        public string StyleDivProfissional => ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA == TipoRegistroValorID ? string.Empty : "style=display:none;";
        public string StyleDivEmpresa => ETipoResponsavelDefesaFiscalizacao.EMPRESA_DO_SISTEMA == TipoRegistroValorID ? string.Empty : "style=display:none;";
        public bool BloquearCampoCpfNome => UsuarioLogado != null && (UsuarioLogado.EhProfissionalSistema || UsuarioLogado.EhEmpresaSistema);
        public bool EhDefesaExterna => UsuarioLogado == null || UsuarioLogado.UsuarioID == 0;
    }
}