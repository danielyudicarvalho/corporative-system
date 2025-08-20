namespace Application.ViewModel.Processo.Administrativo.Documento.Assinatura
{
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;
    public class ConsultaAssinarDocumentoProcessoAdmViewModel : BaseViewModel
    {
        public string VersaoAssinador { get; set; }
        public bool AbaAtualEhDocumentoAssinado { get; set; }

        [Display(Name = "Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Tipo do Processo:")]
        public ETipoProcessoAssinarDocumentoProcessoAdm? TipoProcesso { get; set; }

        [Display(Name = "CPF/CNPJ Interessado:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome Interessado:")]
        public string NomeInteressado { get; set; }

        [Required(ErrorMessage = "Informe a sua senha."), Display(Name = "Senha:"), StringLength(80, ErrorMessage = "A {0} deve possuir no mínimo {2} caracteres.", MinimumLength = 6)]
        public string Senha { get; set; }

        [Display(Name = "Cargo:"), Required(ErrorMessage = "Selecione um cargo.")]
        public int? CargoLoginID { get; set; }

        [Display(Name = "Cargo:"), Required(ErrorMessage = "Selecione um cargo.")]
        public int? CargoID { get; set; }

        [Display(Name = "Cargo:"), Required(ErrorMessage = "Selecione um cargo.")]
        public int? CargoGovBrID { get; set; }

        public List<SelectListItem> Cargos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo da Assinatura:")]
        public ETipoAssinaturaDocumento? TipoAssinaturaValorID { get; set; }

        public bool AbaAtivaLoginSenha { get; private set; }
        public bool AbaAtivaCertificado { get; private set; }
        public bool AbaAtivaGovBr { get; private set; }

        public List<SolicitacaoPendenteDeAssinaturaViewModel> Solicitacoes { get; set; } = new List<SolicitacaoPendenteDeAssinaturaViewModel>();
        public List<SolicitacaoPendenteDeAssinaturaViewModel> SolicitacoesLogin { get; set; } = new List<SolicitacaoPendenteDeAssinaturaViewModel>();
        public List<SolicitacaoPendenteDeAssinaturaViewModel> SolicitacoesGovBr { get; set; } = new List<SolicitacaoPendenteDeAssinaturaViewModel>();
        public List<SolicitacaoPendenteDeAssinaturaViewModel> SolicitacoesCertificado { get; set; } = new List<SolicitacaoPendenteDeAssinaturaViewModel>();

        public IEnumerable<SolicitacaoPendenteDeAssinaturaViewModel> SolicitacoesPorTipo(ETipoAssinaturaDocumento tipo) => Solicitacoes.Where(s => s.TipoAssinaturaValorID == tipo);
    
        public ConsultaDocumentoJaAssinadoProcessoAdmViewModel AssinaturaJaRealizada { get; set; } = new ConsultaDocumentoJaAssinadoProcessoAdmViewModel();

        public void AdicionarResultadoConsulta(List<SolicitacaoPendenteDeAssinaturaViewModel> resultado)
        {
            
            Solicitacoes = resultado;
            SolicitacoesLogin  = SolicitacoesPorTipo(ETipoAssinaturaDocumento.LOGIN__SENHA).ToList();
            SolicitacoesGovBr  = SolicitacoesPorTipo(ETipoAssinaturaDocumento.CERTIFICADO_GOVBR).ToList();
            SolicitacoesCertificado = SolicitacoesPorTipo(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL).ToList();

            AbaAtivaLoginSenha  = PossuiSolicitacoesPendentesDoTipo(ETipoAssinaturaDocumento.LOGIN__SENHA) && !PossuiSolicitacoesPendentesDoTipo(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL);
            AbaAtivaCertificado = PossuiSolicitacoesPendentesDoTipo(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL);
            AbaAtivaGovBr       = PossuiSolicitacoesPendentesDoTipo(ETipoAssinaturaDocumento.CERTIFICADO_GOVBR) && !PossuiSolicitacoesPendentesDoTipo(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL) && !PossuiSolicitacoesPendentesDoTipo(ETipoAssinaturaDocumento.LOGIN__SENHA);
        
        }

        public bool PossuiSolicitacoesPendentesDoTipo(ETipoAssinaturaDocumento tipoAssinatura)
        {
            return Solicitacoes.Any(x => x.TipoAssinaturaValorID == tipoAssinatura);
        }

        public bool AbaAtivaJaAssinadas()
        {
            return AssinaturaJaRealizada.AssinaturasJaRealizada.Any() && !AbaAtivaLoginSenha && !AbaAtivaCertificado && !AbaAtivaGovBr;
        }

        public void ConfigurarAssinaturaLogin()
        {
            Solicitacoes = SolicitacoesLogin.Where(x => x.Selecionado).ToList();
            CargoID = CargoLoginID;
        }

        public void ConfigurarAssinaturaGovBr()
        {
            Solicitacoes = SolicitacoesGovBr.Where(x => x.Selecionado).ToList();
        }

        public void ConfigurarAssinaturaCertificado()
        {
            Solicitacoes = SolicitacoesCertificado.Where(x => x.Selecionado).ToList();
        }

        public bool ValidarSelecao()
        {
            if (!Solicitacoes.Any(x => x.Selecionado)) AdicionarQuebraDeRegra("Selecione o(s) documento(s) para assinatura!");

            return EhValido;
        }

        public bool ValidarBloqueioParaAssinaturaDigital()
        {
            if (!Solicitacoes.Any() || Solicitacoes.All(t => !t.Bloqueado)) AdicionarQuebraDeRegra("Não foi possível obter o(s) documento(s) para assinatura com certificado digital!");

            return EhValido;
        }

        public bool ValidarArquivosParaAssinaturaDigital()
        {
            if (!Solicitacoes.Any() || Solicitacoes.All(t => string.IsNullOrEmpty(t.ArquivoBase64))) AdicionarQuebraDeRegra("Não foi possível obter o(s) documento(s) para assinatura com certificado digital!");

            return EhValido;
        }

        public void ConfigurarDocumentoAssinado()
        {
            if (Solicitacoes == null) return;

            foreach (var solicitacao in Solicitacoes)
            {
                solicitacao.Anexo = new NovoAnexoViewModel
                {
                    Arquivo = Convert.FromBase64String(solicitacao.ArquivoAssinadoBase64),
                    NomeArquivo = $"{solicitacao.Titulo.Trim()}.pdf"
                };
                solicitacao.Selecionado = true;
            }
        }
    }

    public enum ETipoProcessoAssinarDocumentoProcessoAdm
    {
        Processo_de_Auto_de_Infração = 1,
        Processo_de_Dívida_Ativa = 2,
        Processo_Administrativo = 3,
        //Processo_de_Solicitação_de_Diária = 4
    }
}