namespace Domain.Logic.Entities.Processo.Administrativo.Documento
{
    using Architecture;
    using Autenticacao;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class ProcessoAdmLogGeracaoPdf : BaseEntity
    {
        public int ProcessoAdmLogGeracaoPdfID { get; set; }
        public DateTime Data { get; set; }
        public int UsuarioID { get; set; }
        public ESituacao SituacaoValorID { get; set; }

        public virtual Usuario Usuario { get; set; }

        public virtual ICollection<ProcessoAdmLogGeracaoPdfDocumento> Documentos { get; set; } = new List<ProcessoAdmLogGeracaoPdfDocumento>();

        public List<DocumentoPdf> ObterDocumentosPDF()
        {
            if (!EhValido) return new List<DocumentoPdf>();

            return Documentos.Select(x => new DocumentoPdf
            {
                CodigoVerificador = x.ProcessoAdmDocumento.CodigoVerificador,
                Arquivo = x.ProcessoAdmDocumento?.Anexo?.Arquivo,
                Data = x.ProcessoAdmDocumento.DataCadastro,
                Usuario = x.ProcessoAdmDocumento.UsuarioFinalizacao?.Nome ?? x.ProcessoAdmDocumento.UsuarioCadastro.Nome,
                TipoExtensaoDocumento = (ETipoExtensaoDocumentoMergePdf)(x.ProcessoAdmDocumento.Anexo?.ObterTipoExtensaoDocumento() ?? 0),
                DocumentoID = x.ProcessoAdmDocumentoID,
                DocumentoOriginalID = x.ProcessoAdmDocumento.ObterProcessoAdmDocumentoOrigemID(),
                PossuiCompleto = x.ProcessoAdmDocumento.AssinaturasAtivasAssinadas.Any() || x.ProcessoAdmDocumento.CienciasAtivasVistadas.Any(),
                NumeroProtocoloFormatado = x.ProcessoAdmDocumento.Processo.NumeroProtocoloFormatado
            }).ToList();
        }

        public override bool EstadoValido()
        {
            if (Data == MinValue) AdicionarQuebraDeRegra("Obrigatório informar a data!");

            if (UsuarioID <= 0) AdicionarQuebraDeRegra("Obrigatório informar o usuário!");

            if (SituacaoValorID <= 0) AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (!Documentos.Any()) AdicionarQuebraDeRegra("Obrigatório informar ao menos 1 documento!");

            return EhValido;
        }

        public void VerificaSeDocumentosSelecionadosEstaoValidosParaGerarPDF(List<ProcessoAdmDocumento> documentosProcessoAdministrativo)
        {
            if (Documentos.Any(d => documentosProcessoAdministrativo.All(doc => doc.ProcessoAdmDocumentoID != d.ProcessoAdmDocumentoID)))
            {
                AdicionarQuebraDeRegra("Foi informado documento que não pertence ao processo!");
                return;
            }

            documentosProcessoAdministrativo = documentosProcessoAdministrativo.Where(docProcesso => Documentos.Any(d => d.ProcessoAdmDocumentoID == docProcesso.ProcessoAdmDocumentoID)).ToList();
            if (!documentosProcessoAdministrativo.Any() || documentosProcessoAdministrativo.All(d => d.SituacaoValorID != ESituacaoProcessoAdmDocumento.ATIVO))
            {
                AdicionarQuebraDeRegra("O processo não possui documentos ativos para a geração do PDF!");
                return;
            }

            if (documentosProcessoAdministrativo.Any(d => !d.EhAnexo && d.SituacaoValorID != ESituacaoProcessoAdmDocumento.ATIVO))
                AdicionarQuebraDeRegra("O documento informado não pode compor a geração do PDf porque não está ativo!");
        }
    }
}