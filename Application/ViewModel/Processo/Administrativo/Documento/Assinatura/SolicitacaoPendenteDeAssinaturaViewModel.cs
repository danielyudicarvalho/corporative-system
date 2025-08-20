namespace Application.ViewModel.Processo.Administrativo.Documento.Assinatura
{
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class SolicitacaoPendenteDeAssinaturaViewModel
    {
        public int ProcessoAdmControleAssinaturaID { get; set; }

        [Display(Name = "ID Documento:")]
        public int ProcessoAdmDocumentoID { get; set; }

        public int UsuarioDeveAssinarID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public ETipoAssinaturaDocumento TipoAssinaturaValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public string NomeUsuarioCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public Guid? ArquivoID { get; set; }
        public string Texto { get; set; }
        public bool Selecionado { get; set; }
        public bool Bloqueado { get; set; }
        public string ArquivoBase64 { get; set; }
        public string ArquivoAssinadoBase64 { get; set; }

        [Display(Name = "Nº do Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Nome Documento:")]
        public string Titulo { get; set; }

        public NovoAnexoViewModel Anexo { get; set; }

        public List<ProcessoAdmInteressadoViewModel> Interessados { get; set; } = new List<ProcessoAdmInteressadoViewModel>();
    }
}