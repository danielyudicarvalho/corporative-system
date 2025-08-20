using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.ConstantTypes.Fiscalizacao;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.Entities.Cadastro.Arquivo;
using Domain.Logic.Entities.Cadastro.PF.Profissional;
using Domain.Logic.Entities.Cadastro.PJ.Empresa;
using Domain.Logic.Entities.Fiscalizacao.Comunicado;

namespace Application.ViewModel.Fiscalizacao.Comunicado
{
    public class ApresentarDefesaViewModel : BaseViewModel
    {
        public ApresentarDefesaViewModel()
        {
            Anexos = new List<Anexo>();
            AtsRrts = new List<ArtDefesaComunicadoFiscalizacaoViewModel>();
            Empresas = new List<EmpresaSistema>();
            Profissionais = new List<ProfissionalSistema>();
        }
        public int ComunicadoFiscalizacaoID { get; set; }

        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número do Protocolo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Número:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Numero { get; set; }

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

        public Protocolo Protocolo { get; set; }
        
        public ComunicadoFiscalizacao Comunicado { get; set; }
        public List<Anexo> Anexos { get; set; }
        public List<ArtDefesaComunicadoFiscalizacaoViewModel> AtsRrts { get; set; }
        public string StyleDivArtRrt => (Comunicado != null && Comunicado.IrregularidadeAtividade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.EhDoSistema)
            || (TipoRegistroValorID.HasValue && new[] { ETipoResponsavelDefesaFiscalizacao.CAU, ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA }.Contains(TipoRegistroValorID.Value)) ? string.Empty : "style=display:none;";
        public string LabelDivArtRrt => (Comunicado != null && Comunicado.IrregularidadeAtividade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.EhDoSistema)
            || ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA == TipoRegistroValorID ? "ARTs" : ETipoResponsavelDefesaFiscalizacao.CAU == TipoRegistroValorID ? "RRTs" : string.Empty;
        public string StyleDivNumeroRegistroUFRegistro => TipoRegistroValorID.HasValue && !new[] { ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA, ETipoResponsavelDefesaFiscalizacao.EMPRESA_DO_SISTEMA }.Contains(TipoRegistroValorID.Value) ? string.Empty : "style=display:none;";
        public string StyleDivProfissional => ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA == TipoRegistroValorID ? string.Empty : "style=display:none;";
        public string StyleDivEmpresa => ETipoResponsavelDefesaFiscalizacao.EMPRESA_DO_SISTEMA == TipoRegistroValorID ? string.Empty : "style=display:none;";
        public bool BloquearCampoCpfNome => UsuarioLogado != null && UsuarioLogado.EhProfissionalSistema;
        public bool EhDefesaExterna => UsuarioLogado == null || UsuarioLogado.UsuarioID == 0;
    }
}