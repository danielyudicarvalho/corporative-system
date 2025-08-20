namespace Domain.Logic.Services.GestaoDocumento
{
    using Commons.Util;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.GestaoDocumento;
    using System;
    using System.Linq;
    using System.Transactions;

    public partial class GeDocService
    {
        public GeDoc ObterParaAtualizar(Guid codigo)
        {
            var documento = ObterPorCodigo(codigo);
            if (!documento.EhValido) return documento;

            documento.VerificaSeEstaComSituacao(ESituacaoGeDoc.ATIVO);
            if (!documento.EhValido) return documento;

            documento.AnexoOriginal = _anexoService.ObterPorArquivoID(documento.DocumentoOriginal.ArquivoID);
            documento.AnexoVisualizacao = _anexoService.ObterPorArquivoID(documento.DocumentoVisualizacao.ArquivoID);
            return documento;
        }

        public GeDoc Atualizar(GeDoc atualizacaoDocumento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var documento = ObterPorCodigo(atualizacaoDocumento.Id);
            if (!documento.EhValido) return documento;

            using (var transacao = new TransactionScope())
            {
                atualizacaoDocumento.Area = _areaRepository.ObterPorID(atualizacaoDocumento.AreaID);
                atualizacaoDocumento.Servico = _servicoRepository.ObterPorID(atualizacaoDocumento.ServicoID);
                atualizacaoDocumento.Palavras.ToList().ForEach(palavra => palavra.PalavraChave = _palavraChaveRepository.ObterPorID(palavra.GeDocPalavraChaveID));

                documento.AtualizarDocumento(atualizacaoDocumento, usuarioLogado.UsuarioID);
                if (!documento.EhValido) return documento;

                if (!_repository.Atualizar(documento))
                {
                    documento.AdicionarQuebraDeRegra("Não foi possível atualizar o documento!");
                    return documento;
                }

                documento.DocumentoSubstituto = SalvarAnexoOriginal(documento.DocumentoSubstituto, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!documento.DocumentoSubstituto.EhValido)
                {
                    documento.DocumentoSubstituto.LimparMensagem(ETipoMensagem.SUCESSO);
                    return documento.DocumentoSubstituto;
                }

                documento.DocumentoSubstituto = SalvarAnexoVisualizacao(documento.DocumentoSubstituto, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!documento.DocumentoSubstituto.EhValido)
                {
                    documento.DocumentoSubstituto.LimparMensagem(ETipoMensagem.SUCESSO);
                    return documento.DocumentoSubstituto;
                }

                documento.DocumentoSubstituto.AdicionarHistorico(EAcaoGeDoc.Atualizar_Documento, null, usuarioLogado.UsuarioID);
                if (!documento.DocumentoSubstituto.EhValido) return documento.DocumentoSubstituto;

                if (_repository.Atualizar(documento))
                {
                    documento.AdicionarMensagemDeSucesso("Atualização do documento realizada com sucesso!");
                    transacao.Complete();
                }
                else
                    documento.AdicionarQuebraDeRegra("Não foi possível atualizar o documento!");

                return documento;
            }
        }
    }
}