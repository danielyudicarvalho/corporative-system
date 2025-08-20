namespace Domain.Logic.Services.DividaAtiva.TermoConfissao
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Cadastro.Arquivo;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.DividaAtiva.TermoConfissao;
    using Entities.Poco.DividaAtiva.TermoConfissao;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using Interfaces.Service.Modules.DividaAtiva.TermoConfissao;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public class AtualizarSituacaoTermoConfissaoDividaAtivaService : BaseService<DividaAtivaTermoConfissao>, IAtualizarSituacaoTermoConfissaoDividaAtivaService
    {
        private readonly IDividaAtivaTermoConfissaoRepository repository;
        private readonly IDocumentoService documentoService;
        private readonly IDocumentoProcessoAdministrativoService documentoProcessoAdmService;

        public AtualizarSituacaoTermoConfissaoDividaAtivaService(IDividaAtivaTermoConfissaoRepository repository, IDocumentoService documentoService, IDocumentoProcessoAdministrativoService documentoProcessoAdmService) : base(repository)
        {
            this.repository = repository;
            this.documentoService = documentoService;
            this.documentoProcessoAdmService = documentoProcessoAdmService;
        }

        public void AtualizarSituacao(Action<DividaAtivaTermoConfissao, int, int> atualizacao, Action<string> fimAtualizacao, List<KeyValuePair<int, byte[]>> relatorios, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var termosAguardandoAssinatura = repository.ObterTermosAguardandoAssinatura();
            var termosComParcelasEmAbertoOuComRetornoOnline = repository.ObterTermosComParcelasEmAbertoOuComRetornoOnline();
            var termosComParcelasEmAberto = repository.ObterTermosComParcelasEmAberto();

            var atualizarSituacaoTermoConfissaoDividaAtiva = new AtualizarSituacaoTermoConfissaoDividaAtivaPoco { TotalTermos = termosAguardandoAssinatura.Count + termosComParcelasEmAbertoOuComRetornoOnline.Count + termosComParcelasEmAberto.Count};

            AtualizarTermosAguardandoAssinatura(atualizacao, atualizarSituacaoTermoConfissaoDividaAtiva, termosAguardandoAssinatura, relatorios, nomeDoBancoArquivoAtivo, usuarioLogado);
            AtualizarTermosComParcelasEmAbertoOuComRetornoOnline(atualizacao, atualizarSituacaoTermoConfissaoDividaAtiva, termosComParcelasEmAbertoOuComRetornoOnline, usuarioLogado.UsuarioID);

            AtualizarTermosComParcelasEmAbertoSituacaoDividas(atualizacao, atualizarSituacaoTermoConfissaoDividaAtiva, termosComParcelasEmAberto, usuarioLogado.UsuarioID);

            atualizarSituacaoTermoConfissaoDividaAtiva.EscreverMensagemRetorno();
            fimAtualizacao(atualizarSituacaoTermoConfissaoDividaAtiva.MensagemRetorno);
        }
        private void AtualizarTermosAguardandoAssinatura(Action<DividaAtivaTermoConfissao, int, int> atualizacao, AtualizarSituacaoTermoConfissaoDividaAtivaPoco atualizarSituacaoTermoConfissaoDividaAtiva, List<DividaAtivaTermoConfissao> termos, List<KeyValuePair<int, byte[]>> relatorios, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            foreach (var termoConfissao in termos)
            {
                var situacaoOriginal = termoConfissao.SituacaoValorID;

                termoConfissao.AtualizarSituacaoDeAguardandoAssinaturaParaAtivo(usuarioLogado.UsuarioID);
                if (termoConfissao.EhValido)
                {
                    using (var transacao = new TransactionScope())
                    {
                        termoConfissao.EhValido = repository.Atualizar(termoConfissao);
                        if (termoConfissao.EhValido)
                        {

                            ProcessoAdmDocumento documentoAssinado = null;

                            foreach (var cobrancaPagamento in termoConfissao.PagamentosAtivos)
                            {
                                foreach (var controlePagamento in cobrancaPagamento.ControlesDePagamentosAtivos)
                                {
                                    foreach (var dividaAtiva in controlePagamento.Cobranca.Dividas)
                                    {

                                        if (documentoAssinado == null)
                                        {

                                            var bytes =
                                                relatorios.Any(r => r.Key == termoConfissao.ProcessoAdmDocumentoID)
                                                    ? relatorios.FirstOrDefault(r =>
                                                        r.Key == termoConfissao.ProcessoAdmDocumentoID).Value
                                                    : null;
                                            var anexo = new Anexo
                                            {
                                                Arquivo = bytes,
                                                NomeArquivo = $"Termo de Confissão Nº {termoConfissao.Numero}.pdf"
                                            };
                                            dividaAtiva.ProcessoAdministrativo = AnexarDocumentoAssinadoNoProcessoAdmDaDividaAtiva(termoConfissao.DocumentoTermoConfissao, dividaAtiva.ProcessoAdministrativo, anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
                                            documentoAssinado = dividaAtiva.ProcessoAdministrativo.Documentos.Last();
                                        }
                                        else
                                        {
                                            dividaAtiva.ProcessoAdministrativo = AnexarDocumentoExistenteAssinadoNoProcessoAdmDaDividaAtiva(documentoAssinado, dividaAtiva.ProcessoAdministrativo, usuarioLogado);
                                        }

                                        if (dividaAtiva.ProcessoAdministrativo.EhValido) continue;

                                        termoConfissao.AdicionarQuebrasDeRegra(dividaAtiva.ProcessoAdministrativo.ObterMensagens());
                                        break;
                                    }

                                    if (!termoConfissao.EhValido) break;
                                }

                                if (!termoConfissao.EhValido) break;
                            }

                            if (situacaoOriginal != termoConfissao.SituacaoValorID) atualizarSituacaoTermoConfissaoDividaAtiva.QtdAssinado++;

                            transacao.Complete();
                        }
                    }
                }

                atualizarSituacaoTermoConfissaoDividaAtiva.Processados++;
                atualizacao(termoConfissao, atualizarSituacaoTermoConfissaoDividaAtiva.TotalTermos, atualizarSituacaoTermoConfissaoDividaAtiva.Processados);
            }
        }
        private ProcessoAdministrativo AnexarDocumentoAssinadoNoProcessoAdmDaDividaAtiva(ProcessoAdmDocumento documentoAssinado, ProcessoAdministrativo processoAdministrativo, Anexo anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var documento = documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(processoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                processoAdministrativo.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return processoAdministrativo;
            }

            var processoAdmDocumento = new ProcessoAdmDocumento
            (
                 processoAdministrativo.ProcessoAdministrativoID,
                 documentoAssinado.Titulo,
                 documento.DocumentoID,
                 anexo
            );
            processoAdministrativo = documentoProcessoAdmService.AnexarDocumento(processoAdmDocumento, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
            return processoAdministrativo;
        }

        private ProcessoAdministrativo AnexarDocumentoExistenteAssinadoNoProcessoAdmDaDividaAtiva(ProcessoAdmDocumento documentoAssinado, ProcessoAdministrativo processoAdministrativo, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumento = new ProcessoAdmDocumento
            (
                processoAdministrativo.ProcessoAdministrativoID,
                documentoAssinado.Titulo,
                documentoAssinado.DocumentoID ?? 0,
                documentoAssinado.SumarioAnexoID ?? 0
                
            );
            processoAdministrativo = documentoProcessoAdmService.AnexarDocumentoExistente(processoAdmDocumento, usuarioLogado);
            if (processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
            return processoAdministrativo;
        }

        private void AtualizarTermosComParcelasEmAbertoOuComRetornoOnline(Action<DividaAtivaTermoConfissao, int, int> atualizacao, AtualizarSituacaoTermoConfissaoDividaAtivaPoco atualizarSituacaoTermoConfissaoDividaAtiva, List<DividaAtivaTermoConfissao> termos, int usuarioID)
        {
            foreach (var termoConfissao in termos)
            {
                var totalParcelasEmAberto = termoConfissao.ParcelasAtivas.Count(p => !p.SituacaoBaixaValorID.HasValue);
                var totalParcelasBaixadasRetornoOnline = termoConfissao.ParcelasAtivas.Count(p => p.SituacaoBaixaValorID == ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE);
                var totalParcelasBaixadasAutomatica = termoConfissao.ParcelasAtivas.Count(p => p.SituacaoBaixaValorID == ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE);

                termoConfissao.AtualizarSituacaoPagamentoParcelas(usuarioID);
                if (termoConfissao.EhValido)
                {
                    termoConfissao.EhValido = repository.Atualizar(termoConfissao);
                    if (termoConfissao.EhValido)
                    {
                        var novoTotalParcelasEmAberto = termoConfissao.ParcelasAtivas.Count(p => !p.SituacaoBaixaValorID.HasValue);
                        var novoTotalParcelasBaixadasRetornoOnline = termoConfissao.ParcelasAtivas.Count(p => p.SituacaoBaixaValorID == ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE);
                        var novoTotalParcelasBaixadasAutomatica = termoConfissao.ParcelasAtivas.Count(p => p.SituacaoBaixaValorID == ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE);

                        if (totalParcelasEmAberto != novoTotalParcelasEmAberto
                            || totalParcelasBaixadasRetornoOnline != novoTotalParcelasBaixadasRetornoOnline
                            || totalParcelasBaixadasAutomatica != novoTotalParcelasBaixadasAutomatica)
                            atualizarSituacaoTermoConfissaoDividaAtiva.QtdParcelamentoAtualizado++;
                    }
                }

                atualizarSituacaoTermoConfissaoDividaAtiva.Processados++;
                atualizacao(termoConfissao, atualizarSituacaoTermoConfissaoDividaAtiva.TotalTermos, atualizarSituacaoTermoConfissaoDividaAtiva.Processados);
            }
        }
        private void AtualizarTermosComParcelasEmAbertoSituacaoDividas(Action<DividaAtivaTermoConfissao, int, int> atualizacao, AtualizarSituacaoTermoConfissaoDividaAtivaPoco atualizarSituacaoTermoConfissaoDividaAtiva, List<DividaAtivaTermoConfissao> termos, int usuarioID)
        {
            foreach (var termoConfissao in termos)
            {
                termoConfissao.AtualizarSituacaoParceladoEInadimplente(usuarioID);
                termoConfissao.EhValido = repository.Atualizar(termoConfissao);
                if (termoConfissao.EhValido)
                {
                    atualizarSituacaoTermoConfissaoDividaAtiva.Processados++;
                }
                atualizacao(termoConfissao, atualizarSituacaoTermoConfissaoDividaAtiva.TotalTermos, atualizarSituacaoTermoConfissaoDividaAtiva.Processados);
            }
        }
    }
}