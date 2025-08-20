namespace Business.Logic.Fiscalizacao.FichaVisita
{
    using Application.Interfaces.Modules.Cadastro.Arquivo.Documento;
    using Application.Interfaces.Modules.Processo.Administrativo;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Application.ViewModel.Processo.Administrativo.Documento;
    using Autenticacao;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Entities.Processo.Administrativo;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public partial class FichaVisitaBusiness
    {
        public AtualizarSituacaoFichaVisitaViewModel AtualizarSituacao(AtualizarSituacaoFichaVisitaViewModel viewModel, IProcessoAdministrativoApplication processoAdministrativoApp, IProcessoAdmDocumentoApplication processoAdmDocumentoApp, IDocumentoApplication documentoApp, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var fichaVisita = _repository.ObterPorID(viewModel.FichaVisitaID);


            Entidade = fichaVisita;


            if (fichaVisita == null)
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível localizar a ficha de visita!");
                return viewModel;
            }

            var situacaoValorID = (ESituacaoFichaVisita)(viewModel.SituacaoValorID ?? 0);
            switch (situacaoValorID)
            {
                case ESituacaoFichaVisita.AGUARDANDO_DECISÃO_DA_CÂMARA:
                    using (var transacao = new TransactionScope())
                    {
                        viewModel = AtualizarSituacaoParaAguardandoDecisaoCamaraIncluindoAnexos(viewModel, fichaVisita, processoAdministrativoApp, processoAdmDocumentoApp, documentoApp, nomeDoBancoArquivoAtivo, usuarioLogado);
                        if (!viewModel.EhValido) return viewModel;

                        if (_repository.Atualizar(fichaVisita)) transacao.Complete();
                    }
                    break;
                case ESituacaoFichaVisita.PENDENTE:
                    using (var transacao = new TransactionScope())
                    {
                        viewModel = AtualizarSituacaoParaPendenteIncluindoDocumentosDoProcessoAdmNaFichaDeVisita(viewModel, fichaVisita, nomeDoBancoArquivoAtivo, usuarioLogado);
                        if (!viewModel.EhValido) return viewModel;

                        if (_repository.Atualizar(fichaVisita)) transacao.Complete();
                    }
                    break;
                case ESituacaoFichaVisita.AGUARDANDO_ASSINATURA:
                    var concluirFichaVisitaBusiness = new ConcluirFichaVisitaBusiness { UsuarioLogado = usuarioLogado };
                    concluirFichaVisitaBusiness.ValidarConcluir(fichaVisita.FichaVisitaID);
                    if (!concluirFichaVisitaBusiness.EhValido)
                    {
                        viewModel.AdicionarQuebrasDeRegra(concluirFichaVisitaBusiness.ObterMensagens());
                        return viewModel;
                    }

                    fichaVisita.AtualizarSituacao(situacaoValorID, usuarioLogado.UsuarioID);
                    if (!fichaVisita.EhValido)
                    {
                        viewModel.AdicionarQuebrasDeRegra(fichaVisita.ObterMensagens());
                        return viewModel;
                    }

                    fichaVisita.EhValido = _repository.Atualizar(fichaVisita);
                    break;
                case ESituacaoFichaVisita.EM_ANÁLISE:

                    fichaVisita.AtualizarSituacao(ESituacaoFichaVisita.EM_ANÁLISE,viewModel.MotivoFiscalizacaoID ?? 0, viewModel.Justificativa,usuarioLogado.UsuarioID);
                    if (!fichaVisita.EhValido)
                    {
                        viewModel.AdicionarQuebrasDeRegra(fichaVisita.ObterMensagens());
                        return viewModel;
                    }

                    fichaVisita.EhValido = _repository.Atualizar(fichaVisita);

                    break;
                default:
                    viewModel.AdicionarQuebraDeRegra("Situação inválida para a atualização da ficha de visita!");
                    return viewModel;
            }

            if (fichaVisita.EhValido)
            {
                viewModel.AdicionarMensagemDeSucesso("Situação da ficha de visita atualizada com sucesso!");

                var usuarioBusiness = new UsuarioBusiness();
                fichaVisita.Situacoes.ToList().ForEach(situacao => situacao.UsuarioCadastro = situacao.UsuarioCadastro ?? usuarioBusiness.Obter(situacao.UsuarioCadastroID));
            }
            else
                viewModel.AdicionarQuebraDeRegra("Não foi possível atualizar a situação da ficha de visita!");

            return viewModel;
        }

        private AtualizarSituacaoFichaVisitaViewModel AtualizarSituacaoParaPendenteIncluindoDocumentosDoProcessoAdmNaFichaDeVisita(AtualizarSituacaoFichaVisitaViewModel viewModel, FichaVisita fichaVisita, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            fichaVisita.AtualizarSituacao(ESituacaoFichaVisita.PENDENTE, usuarioLogado.UsuarioID);
            if (!fichaVisita.EhValido)
            {
                viewModel.AdicionarQuebrasDeRegra(fichaVisita.ObterMensagens());
                return viewModel;
            }

            if (!viewModel.DocumentosSelecionadosProcessoAdm.Any()) return viewModel;

            var anexoFichaVisitaBusiness = new AnexoFichaVisitaBusiness { Entidade = fichaVisita, UsuarioLogado = usuarioLogado };
            viewModel.DocumentosProcessoAdm.Where(doc => viewModel.DocumentosSelecionadosProcessoAdm.Any(x => x == doc.ProcessoAdmDocumentoID)).ToList().ForEach(documento => anexoFichaVisitaBusiness.InformarAnexo($"{documento.Titulo.Replace($".{documento.Anexo.Extensao}", string.Empty)} do processo adm nº {fichaVisita.ProcessoAdministrativo.NumeroProtocoloFormatado}.{documento.Anexo.Extensao}", documento.Anexo.Arquivo));

            anexoFichaVisitaBusiness.AdicionarAnexo(nomeDoBancoArquivoAtivo);
            if (anexoFichaVisitaBusiness.EhValido) return viewModel;

            viewModel.AdicionarQuebrasDeRegra(anexoFichaVisitaBusiness.ObterMensagens());
            return viewModel;
        }
        private AtualizarSituacaoFichaVisitaViewModel AtualizarSituacaoParaAguardandoDecisaoCamaraIncluindoAnexos(AtualizarSituacaoFichaVisitaViewModel viewModel, FichaVisita fichaVisita, IProcessoAdministrativoApplication processoAdministrativoApp, IProcessoAdmDocumentoApplication processoAdmDocumentoApp, IDocumentoApplication documentoApp, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (!fichaVisita.ProcessoAdministrativoID.HasValue)
            {
                viewModel.ProcessoAdministrativoID = processoAdministrativoApp.ObterIdPorNumero(viewModel.NumeroProcessoAdministrativo);
                if (!viewModel.ProcessoAdministrativoID.HasValue)
                {
                    viewModel.AdicionarQuebraDeRegra($"Não foi possível localizar o processo administrativo nº {viewModel.NumeroProcessoAdministrativo.FormatarProtocolo()}!");
                    return viewModel;
                }

                viewModel = VerificaSeProcessoAdministrativoEstaVinculadoEmOutraFichaVisita(viewModel);
                if (!viewModel.EhValido) return viewModel;
            }
            else
                viewModel.ProcessoAdministrativoID = fichaVisita.ProcessoAdministrativoID;

            var processoAdministrativo = fichaVisita.ProcessoAdministrativo;
            var processoAdministrativoFoiObtidoDoBD = false;

            if (processoAdministrativo == null)
            {
                processoAdministrativo = processoAdministrativoApp.ObterPorID(viewModel.ProcessoAdministrativoID ?? 0);
                processoAdministrativoFoiObtidoDoBD = true;
            }

            fichaVisita.AtualizarSituacao(ESituacaoFichaVisita.AGUARDANDO_DECISÃO_DA_CÂMARA, processoAdministrativo, usuarioLogado.UsuarioID);
            if (!fichaVisita.EhValido)
            {
                viewModel.AdicionarQuebrasDeRegra(fichaVisita.ObterMensagens());
                return viewModel;
            }

            if (viewModel.IncluirPdfFichaVisita)
            {
                viewModel = AnexarPdfFichaVisitaNoProcessoAdm(viewModel, processoAdministrativo, processoAdmDocumentoApp, documentoApp, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!viewModel.EhValido) return viewModel;
            }

            if (viewModel.IncluirAnexosFichaVisita)
            {
                viewModel = AnexarAnexosFichaVisitaNoProcessoAdm(viewModel, fichaVisita, processoAdmDocumentoApp, documentoApp, usuarioLogado);
                if (!viewModel.EhValido) return viewModel;
            }

            if (processoAdministrativoFoiObtidoDoBD) fichaVisita.ProcessoAdministrativo = null;

            return viewModel;
        }
        private AtualizarSituacaoFichaVisitaViewModel AnexarAnexosFichaVisitaNoProcessoAdm(AtualizarSituacaoFichaVisitaViewModel viewModel, FichaVisita fichaVisita, IProcessoAdmDocumentoApplication processoAdmDocumentoApp, IDocumentoApplication documentoApp, UsuarioLogado usuarioLogado)
        {
            var anexoFichaVisitaBusiness = new AnexoFichaVisitaBusiness { Entidade = fichaVisita, UsuarioLogado = usuarioLogado };
            anexoFichaVisitaBusiness.CarregarAnexos();
            fichaVisita = anexoFichaVisitaBusiness.Entidade;

            documentoApp.ObterAtivoAutomaticoPorServicoIDTipoDocumento(fichaVisita.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Anexo_Ficha_de_Visita);
            if (!documentoApp.Entidade.EhValido)
            {
                viewModel.AdicionarQuebrasDeRegra(documentoApp.Entidade.ObterMensagens());
                return viewModel;
            }

            foreach (var anexo in fichaVisita.Anexos)
            {
                var anexoViewModel = new NovoAnexoViewModel { Arquivo = anexo.Arquivo, NomeArquivo = $"Anexo {fichaVisita.Anexos.IndexOf(anexo) + 1} Ficha de Visita Nº {fichaVisita.FichaVisitaID}.{anexo.Extensao}" };
                var documentoAnexoProcessoAdmViewModel = new DocumentoAnexoProcessoAdmViewModel
                {
                    SumarioAnexoID = anexo.SumarioAnexo?.SumarioAnexoID,
                    Titulo = anexoViewModel.NomeArquivo,
                    ProcessoAdministrativoID = fichaVisita.ProcessoAdministrativoID ?? 0,
                    Anexo = anexoViewModel,
                    DocumentoID = documentoApp.Entidade.DocumentoID,
                    Metadados = new List<ProcessoAdmDocumentoMetadadoViewModel> { new ProcessoAdmDocumentoMetadadoViewModel { Inteiro = fichaVisita.FichaVisitaID, MetadadoID = documentoApp.Entidade.Metadados.FirstOrDefault().MetadadoID } }
                };
                processoAdmDocumentoApp.AnexarDocumentoExistente(documentoAnexoProcessoAdmViewModel, usuarioLogado);
                if (processoAdmDocumentoApp.Entidade.EhValido) continue;

                viewModel.AdicionarQuebrasDeRegra(processoAdmDocumentoApp.Entidade.ObterMensagens());
                break;
            }

            return viewModel;
        }
        private AtualizarSituacaoFichaVisitaViewModel AnexarPdfFichaVisitaNoProcessoAdm(AtualizarSituacaoFichaVisitaViewModel viewModel, ProcessoAdministrativo processoAdministrativo, IProcessoAdmDocumentoApplication processoAdmDocumentoApp, IDocumentoApplication documentoApp, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if ((viewModel.AnexoFichaVisita?.Arquivo?.Length ?? 0) <= 0)
            {
                viewModel.AdicionarQuebraDeRegra("Obrigatório informar o PDF da ficha de visita!");
                return viewModel;
            }

            documentoApp.ObterAtivoAutomaticoPorServicoIDTipoDocumento(processoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Ficha_de_Visita);
            if (!documentoApp.Entidade.EhValido)
            {
                viewModel.AdicionarQuebrasDeRegra(documentoApp.Entidade.ObterMensagens());
                return viewModel;
            }

            var documentoAnexoProcessoAdmViewModel = new DocumentoAnexoProcessoAdmViewModel
            {
                Titulo = viewModel.AnexoFichaVisita.NomeArquivo,
                ProcessoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID,
                Anexo = viewModel.AnexoFichaVisita,
                DocumentoID = documentoApp.Entidade.DocumentoID,
                Metadados = new List<ProcessoAdmDocumentoMetadadoViewModel> { new ProcessoAdmDocumentoMetadadoViewModel { Inteiro = viewModel.FichaVisitaID, MetadadoID = documentoApp.Entidade.Metadados.FirstOrDefault().MetadadoID } }
            };
            processoAdmDocumentoApp.AnexarDocumento(documentoAnexoProcessoAdmViewModel, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (processoAdmDocumentoApp.Entidade.EhValido) return viewModel;

            viewModel.AdicionarQuebrasDeRegra(processoAdmDocumentoApp.Entidade.ObterMensagens());
            return viewModel;
        }
        private AtualizarSituacaoFichaVisitaViewModel VerificaSeProcessoAdministrativoEstaVinculadoEmOutraFichaVisita(AtualizarSituacaoFichaVisitaViewModel viewModel)
        {
            if (!viewModel.ProcessoAdministrativoID.HasValue) return viewModel;

            var fichaVisita = _repository.ObterPorProcessoAdministrativoID(viewModel.ProcessoAdministrativoID.Value);
            if (fichaVisita == null) return viewModel;

            viewModel.AdicionarQuebraDeRegra($"O processo administrativo nº {viewModel.NumeroProcessoAdministrativo.FormatarProtocolo()} já foi vinculado na ficha de visita nº {fichaVisita.FichaVisitaID}!");
            return viewModel;
        }
    }
}