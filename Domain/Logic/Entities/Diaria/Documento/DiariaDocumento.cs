namespace Domain.Logic.Entities.Diaria.Documento
{
    using System;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    using Solicitacao;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    public class DiariaDocumento : BaseEntity
    {
        public DiariaDocumento() { }

        public DiariaDocumento(ETipoDocumentoDiaria tipo, int processoAdmDocumentoID, int usuarioID)
        {
            ProcessoAdmDocumentoID = processoAdmDocumentoID;
            TipoDocumentoDiariaValorID = tipo;
            SituacaoValorID = ESituacaoDiariaDocumento.ATIVA;
            UsuarioCadastroID = usuarioID;
            DataCadastro = DateTime.Now;
        }

        public int DiariaDocumentoID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public ETipoDocumentoDiaria TipoDocumentoDiariaValorID { get; set; }
        public ESituacaoDiariaDocumento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public virtual DiariaSolicitacao DiariaSolicitacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public override bool EstadoValido()
        {
            if(TipoDocumentoDiariaValorID <=0)
                AdicionarQuebraDeRegra("Informe o tipo do documento!");

            if(ProcessoAdmDocumentoID <=0)
                AdicionarQuebraDeRegra("Informe o anexo!");

            if(SituacaoValorID <=0)
                AdicionarQuebraDeRegra("Informe a situação!");

            if(UsuarioCadastroID <=0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if(DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            return EhValido;
        }
    }
}
