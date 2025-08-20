namespace Application.ViewModel.Processo.Administrativo.Documento
{
    using Administracao;
    using Autenticacao.Usuario;
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;

    public class ProcessoAdmDocumentoCienciaViewModel : BaseViewModel
    {
        public int ProcessoAdmDocumentoCienciaID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public int? AreaNotificadaID { get; set; }
        public int? UsuarioVistoID { get; set; }
        public DateTime? DataVisto { get; set; }
        public int? UsuarioNotificadoID { get; set; }
        public int AreaCadastroID { get; set; }
        public ESituacaoProcessoAdmDocumentoCiencia SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public ProcessoAdmDocumentoViewModel ProcessoAdmDocumento { get; set; }
        public AreaViewModel AreaCadastro { get; set; }
        public AreaViewModel AreaNotificada { get; set; }
        public UsuarioViewModel UsuarioVisto { get; set; }
        public UsuarioViewModel UsuarioNotificado { get; set; }
        public UsuarioViewModel UsuarioCadastro { get; set; }
        public UsuarioViewModel UsuarioAtualizacao { get; set; }

        public bool PodeSerExcluida => SituacaoValorID == ESituacaoProcessoAdmDocumentoCiencia.ATIVO && !DataVisto.HasValue && ProcessoAdmDocumento != null && AreaCadastroID == ProcessoAdmDocumento.AreaAtualID;
    }
}