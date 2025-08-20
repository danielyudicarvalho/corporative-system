namespace Domain.Logic.Services.GestaoDocumento
{
    using Commons.Util;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.GestaoDocumento;
    using System;
    using System.Transactions;

    public partial class GeDocService
    {
        public GeDoc InformarDadosDocumento(GeDoc dadosDocumento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            using (var transacao = new TransactionScope())
            {
                var documento = dadosDocumento.Id == Guid.Empty ? InserirDadosDocumento(dadosDocumento, nomeDoBancoArquivoAtivo, usuarioLogado) : AlterarDadosDocumento(dadosDocumento, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!documento.EhValido) return documento;

                transacao.Complete();
                return documento;
            }
        }

        private GeDoc InserirDadosDocumento(GeDoc dadosDocumento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            dadosDocumento.Area = _areaRepository.ObterPorID(dadosDocumento.AreaID);
            dadosDocumento.Servico = _servicoRepository.ObterPorID(dadosDocumento.ServicoID);

            dadosDocumento.ConfigurarCamposParaInserirDadosDocumento(usuarioLogado.UsuarioID);
            dadosDocumento.EstadoValidoDadosDocumento();
            if (!dadosDocumento.EhValido) return dadosDocumento;

            dadosDocumento.EhValido = _repository.Inserir(dadosDocumento);
            if (!dadosDocumento.EhValido)
            {
                dadosDocumento.AdicionarQuebraDeRegra($"Não foi possível informar o {dadosDocumento.UltimaAcaoValorID.Descricao()}!");
                return dadosDocumento;
            }

            dadosDocumento = SalvarAnexoOriginal(dadosDocumento, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!dadosDocumento.EhValido)
            {
                dadosDocumento.LimparMensagem(ETipoMensagem.SUCESSO);
                return dadosDocumento;
            }

            dadosDocumento = SalvarAnexoVisualizacao(dadosDocumento, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!dadosDocumento.EhValido)
            {
                dadosDocumento.LimparMensagem(ETipoMensagem.SUCESSO);
                return dadosDocumento;
            }

            dadosDocumento.AdicionarHistorico(EAcaoGeDoc.Passo_1________Dados_Documento, null, usuarioLogado.UsuarioID);
            if (!dadosDocumento.EhValido) return dadosDocumento;

            dadosDocumento.EhValido = _repository.Atualizar(dadosDocumento);
            dadosDocumento.AdicionarMensagem(dadosDocumento.EhValido ? $"{dadosDocumento.UltimaAcaoValorID.Descricao()} informado com sucesso!" : $"Não foi possível informar o {dadosDocumento.UltimaAcaoValorID.Descricao()}!", dadosDocumento.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return dadosDocumento;
        }
        private GeDoc AlterarDadosDocumento(GeDoc dadosDocumento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var documento = ObterPorCodigo(dadosDocumento.Id);
            if (!documento.EhValido) return documento;

            dadosDocumento = ConfigurarAlteracaoDocumentoTela(dadosDocumento, documento, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!dadosDocumento.EhValido) return dadosDocumento;

            documento.CopiarDadosDocumentoTela(dadosDocumento, usuarioLogado.UsuarioID);
            if (!documento.EhValido) return documento;

            AtualizarPasso(documento);
            return documento;
        }
    }
}