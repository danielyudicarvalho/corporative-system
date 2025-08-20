namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using System.Collections.Generic;
    using System.Linq;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Documento;   

    public partial class DiariaSolicitacao
    {
        private void VerificaSePodeInformarDocumento(DiariaDocumento documento)
        {
            if (Documentos.Any(x=>x.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID)) 
                AdicionarQuebraDeRegra("Este documento já foi adicionado!");

            if(documento.TipoDocumentoDiariaValorID == ETipoDocumentoDiaria.Autorização_para_pagamento)
                VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO);

            if(documento.TipoDocumentoDiariaValorID == ETipoDocumentoDiaria.Empenho)
                VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO);
        }

        internal void AdicionarAutorizacaoParaPagamento(int processoAdmDocumentoID, int usuarioID)
        {
            AdicionarDocumento(ETipoDocumentoDiaria.Autorização_para_pagamento, processoAdmDocumentoID, usuarioID);

            if (!EhValido) return;

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
        }

        internal void AdicionarEmpenho(List<int> processoAdmDocumentosIDs, int usuarioID)
        {
            foreach (var id in processoAdmDocumentosIDs)
                AdicionarDocumento(ETipoDocumentoDiaria.Empenho, id, usuarioID);

            if (!EhValido) return;

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);

        }

        private void AdicionarDocumento(ETipoDocumentoDiaria tipo, int processoAdmDocumentoID, int usuarioID)
        {
            var documento = new DiariaDocumento (tipo, processoAdmDocumentoID, usuarioID);

            VerificaSePodeInformarDocumento(documento);

            if(!EhValido) return;

            if(documento.EstadoValido())
                Documentos.Add(documento);
            else
                AdicionarQuebrasDeRegra(documento.ObterMensagens());
        }

    }
}
