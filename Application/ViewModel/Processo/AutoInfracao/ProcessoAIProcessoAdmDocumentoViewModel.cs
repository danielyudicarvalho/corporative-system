namespace Application.ViewModel.Processo.AutoInfracao
{
    using Administrativo.Documento;
    using Domain.Logic.ConstantTypes;
    using System;

    public class ProcessoAIProcessoAdmDocumentoViewModel
    {
        public int ProcessoAIProcessoAdmDocumentoID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public ESituacaoProcessoAdmDocumento SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        //public ProcessoAutoInfracaoViewModel ProcessoAutoInfracao { get; set; }
        public ProcessoAdmDocumentoViewModel ProcessoAdmDocumento { get; set; }
    }
}
