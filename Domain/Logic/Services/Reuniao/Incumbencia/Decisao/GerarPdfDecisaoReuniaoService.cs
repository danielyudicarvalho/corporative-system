namespace Domain.Logic.Services.Reuniao.Incumbencia.Decisao
{
    using System.Linq;
    using Commons.Util;
    using System;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Poco.Reuniao;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    public partial class DecisaoReuniaoService
    {
        public GerarPdfDecisoesPoco GerarPdfDecisoesReuniaoPorTipo(Guid codigo, ETipoProcessoReuniaoConfiguradorPauta tipoProcesso, UsuarioLogado usuarioLogado)
        {
            var pdfRetorno = new GerarPdfDecisoesPoco(codigo,tipoProcesso);

            var reuniao = ObterPorCodigo(codigo);

            if (!reuniao.EhValido)
            {
                pdfRetorno.AdicionarQuebrasDeRegra(reuniao.ObterMensagens());
                return pdfRetorno;
            }

            var decisoes = reuniao.ObterDecisoesGeradasPorTipoProcesso(tipoProcesso);

            if (tipoProcesso == ETipoProcessoReuniaoConfiguradorPauta.Processo_Administrativo)
                decisoes = decisoes.Union(reuniao.ObterDecisoesGeradasPorTipoProcesso(ETipoProcessoReuniaoConfiguradorPauta.Documento_do_Processo_ADM));

            if (!decisoes.Any())
            {
                pdfRetorno.AdicionarQuebraDeRegra($"Não foram encontradas decisões geradas do tipo {tipoProcesso.Descricao()} para {reuniao.ObterTituloDecisao()}!");
            }

            foreach (var decisao in decisoes)
            {
                pdfRetorno.DocumentosPDF.Add(new DocumentoPdf{TipoExtensaoDocumento =  ETipoExtensaoDocumentoMergePdf.PDF,NomeDocumento = $"{decisao.Numero}-{decisao.Exercicio}",Arquivo = decisao.Texto.HtmlParaPdf("ecrea.creams.org.br"), Data = decisao.DataCadastro});
            }

            pdfRetorno.NovoPdf = PdfHelper.MergePdfs(pdfRetorno.DocumentosPDF);
            if (pdfRetorno.NovoPdf != null) return pdfRetorno;

            pdfRetorno.AdicionarQuebraDeRegra("Não foi possível gerar o PDF!");
            return pdfRetorno;
        }
    }
}
