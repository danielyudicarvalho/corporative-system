namespace Application.ViewModel.Processo.Administrativo.Documento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System;
    using System.Collections.Generic;

    public class ProcessoAdmControleAssinaturaViewModel
    {
        public int ProcessoAdmControleAssinaturaID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string TituloDocumento { get; set; }
        public string TextoDocumento { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public Guid? SumarioAnexoArquivoDocumentoID { get; set; }
        public int UsuarioDeveAssinarID { get; set; }
        public string NomeUsuarioAssinador { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public bool Assinou { get; set; }
        public DateTime? DataAssinatura { get; set; }
        public ETipoAssinaturaDocumento TipoAssinaturaValorID { get; set; }
        public string CargoDescricao { get; set; }
        public string InformacaoAssinatura { get; set; }
        public DateTime DataCadastro { get; set; }
        public string NomeUsuarioCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public string NomeUsuarioAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public List<ProcessoAdmInteressadoViewModel> InteressadosDocumento { get; set; } = new List<ProcessoAdmInteressadoViewModel>();

        public bool PermiteCancelamento => EstaAtivo && !DataAssinatura.HasValue;
        public bool EstaAtivo => SituacaoValorID == ESituacao.ATIVO;
        public string TextoAssinatura => !string.IsNullOrEmpty(InformacaoAssinatura) ? InformacaoAssinatura : CargoDescricao;
    }
}