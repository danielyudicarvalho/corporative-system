namespace Domain.Logic.Services.Diaria.Reembolso
{
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Diaria.Reembolso;
    using Entities.Diaria.Solicitacao;
    using System;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class DiariaReembolsoService
    {
        public DiariaSolicitacao ObterParaSolicitarReembolso(Guid codigo)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.VerificaSePodeSolicitarReembolso();
            return solicitacao;
        }

        public DiariaSolicitacao SolicitarReembolso(Guid codigo, DiariaReembolso reembolsoSolicitacao, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorGuid(codigo);
            if (!solicitacao.EhValido) return solicitacao;

            using (var transacao = new TransactionScope())
            {
                reembolsoSolicitacao.Protocolo = _protocoloService.GerarProtocolo(ETipoProtocolo.Solicitação_Diária);
                if (!reembolsoSolicitacao.Protocolo.EhValido)
                {
                    solicitacao.AdicionarQuebrasDeRegra(reembolsoSolicitacao.Protocolo.ObterMensagens());
                    return solicitacao;
                }

                solicitacao.SolicitarReembolso(reembolsoSolicitacao, usuarioLogado.UsuarioID);
                if (!solicitacao.EhValido) return solicitacao;

                solicitacao.EhValido = _repository.Atualizar(solicitacao);
                if (solicitacao.EhValido)
                {
                    reembolsoSolicitacao = SalvarAnexo(solicitacao, reembolsoSolicitacao, nomeDoBancoArquivoAtivo, usuarioLogado);
                    if (!solicitacao.EhValido) return solicitacao;

                    solicitacao.EhValido = _repository.Atualizar(solicitacao);
                    if (solicitacao.EhValido) transacao.Complete();
                }
            }

            if (solicitacao.EhValido)
                solicitacao.AdicionarMensagemDeSucesso($"Solicitação de reembolso realizada com sucesso, protocolo {reembolsoSolicitacao.Protocolo.ProtocoloFormatado}!");
            else
                solicitacao.AdicionarQuebraDeRegra("Não foi possível solicitar o reembolso!");

            return solicitacao;
        }

        private DiariaReembolso SalvarAnexo(DiariaSolicitacao solicitacao, DiariaReembolso reembolsoSolicitacao, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (!reembolsoSolicitacao.Anexos.Any() || reembolsoSolicitacao.Anexos.Any(a => a.Arquivo.Length <= 0)) return reembolsoSolicitacao;

            var pdf = PdfHelper.MergePdfs(reembolsoSolicitacao.Anexos.Select(a => new DocumentoPdf { Arquivo = a.Arquivo, Data = Now, TipoExtensaoDocumento = (ETipoExtensaoDocumentoMergePdf)a.ObterTipoExtensaoDocumento() }).ToList());
            if (pdf == null) return reembolsoSolicitacao;

            var anexo = new Anexo
            {
                Arquivo = pdf,
                NomeArquivo = "Anexo.pdf",
                NomeTabela = typeof(DiariaReembolso).FullName,
                ChavePrimariaTabela = reembolsoSolicitacao.DiariaReembolsoID
            };
            _anexoService.Inserir(anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!anexo.EhValido)
            {
                solicitacao.EhValido = false;
                solicitacao.AdicionarMensagens(anexo.ObterMensagens());
                return reembolsoSolicitacao;
            }

            reembolsoSolicitacao.Anexo = anexo.SumarioAnexo;
            reembolsoSolicitacao.SumarioAnexoID = anexo.SumarioAnexo?.SumarioAnexoID;
            return reembolsoSolicitacao;
        }
    }
}