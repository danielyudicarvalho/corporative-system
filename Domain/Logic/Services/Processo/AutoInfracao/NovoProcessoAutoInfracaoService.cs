namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Commons.Util;
    using Commons.Util.PDF;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Cadastro.Arquivo;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Cadastro.Arquivo;
    using Entities.Cadastro.PF;
    using Entities.Cadastro.PJ;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using Entities.Processo.AutoInfracao;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAutoInfracao Novo(ProcessoAutoInfracao processo, UsuarioLogado usuarioLogado)
        {
            if (processo == null)
            {
                processo = new ProcessoAutoInfracao();
                processo.AdicionarQuebraDeRegra("Processo fiscalização não informado!");
                return processo;
            }

            processo = new ProcessoAutoInfracao(processo, _processoAdmRepository.ObterPorID(processo.ProcessoAdministrativoID), usuarioLogado.UsuarioID);
            processo.ValidarNovoProcesso(usuarioLogado);

            if (!processo.EhValido) return processo;

            using (var transacao = new TransactionScope())
            {
                CadastrarPessoaSimplificada(processo, usuarioLogado);

                if (processo.EhValido && _repository.Inserir(processo))
                {
                    processo.AdicionarMensagemDeSucesso("Processo de auto de infração cadastrado com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    processo.AdicionarQuebraDeRegra("Não foi possível cadastrar o processo de auto de infração!");
                    transacao.Complete();
                }
            }

            return processo;
        }

        public ProcessoAutoInfracao GerarProcessoAutoInfracao(ProcessoAutoInfracao processoAutoInfracao, DocumentoPdf relatorioFichaVisita, List<DocumentoPdf> instrucoesAutoInfracao, List<DocumentoPdf> relatoriosRecursos, DocumentoPdf relatorioBoletoQuite, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var autoInfracao = _autoInfracaoService.ObterParaGerarProcesso(processoAutoInfracao.AutoInfracaoID ?? 0);
            if (!autoInfracao.EhValido)
            {
                processoAutoInfracao.AdicionarQuebrasDeRegra(autoInfracao.ObterMensagens());
                return processoAutoInfracao;
            }

            processoAutoInfracao.AutoInfracao = autoInfracao;
            processoAutoInfracao.EstadoValidoGerarApartirDoAI();
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento((int)EServico.Auto_de_Infração, ETipoDocumentoAutomatico.Processo_de_Auto_de_Infração);
            if (!documento.EhValido)
            {
                processoAutoInfracao.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return processoAutoInfracao;
            }

            using (var transacao = new TransactionScope())
            {
                processoAutoInfracao = GerarProcessoAdministrativo(processoAutoInfracao, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                processoAutoInfracao = AnexarFichaDeVisita(relatorioFichaVisita, processoAutoInfracao, documento.DocumentoID, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                processoAutoInfracao = AnexarAutoInfracaoAssinado(processoAutoInfracao, documento, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                processoAutoInfracao = AnexarInstrucoes(instrucoesAutoInfracao, processoAutoInfracao, documento.DocumentoID, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                processoAutoInfracao = AnexarBoletoQuite(relatorioBoletoQuite, processoAutoInfracao, documento.DocumentoID, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                processoAutoInfracao = AnexarDocumentoArRecebido(processoAutoInfracao, documento, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                processoAutoInfracao = AnexarPublicacaoEmDiarioOficial(processoAutoInfracao, documento, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                if (relatoriosRecursos.Any())
                {
                    processoAutoInfracao = AnexarRecursos(relatoriosRecursos, processoAutoInfracao, documento.DocumentoID, nomeDoBancoArquivoAtivo, usuarioLogado);
                    if (!processoAutoInfracao.EhValido)
                    {
                        processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                        return processoAutoInfracao;
                    }
                }

                processoAutoInfracao.GerarProcessoAI(usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                if (_repository.Inserir(processoAutoInfracao))
                {
                    processoAutoInfracao.AdicionarMensagemDeSucesso($"O processo de Auto de Infração para o AI {autoInfracao.Protocolo.ProtocoloFormatado} foi gerado com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    processoAutoInfracao.AdicionarQuebraDeRegra($"Não foi possível gerar o Processo de Auto de Infração para o AI {autoInfracao.Protocolo.ProtocoloFormatado}!");
                    return processoAutoInfracao;
                }
            }

            return processoAutoInfracao;
        }

        private ProcessoAutoInfracao GerarProcessoAdministrativo(ProcessoAutoInfracao processoAutoInfracao, UsuarioLogado usuarioLogado)
        {
            processoAutoInfracao.ProcessoAdministrativo = processoAutoInfracao.AutoInfracao.MontarProcessoAdministrativo(processoAutoInfracao.TipoProcessoValorID, processoAutoInfracao.EmailAutuadoGeracaoProcessoAI, usuarioLogado.UsuarioID);
            processoAutoInfracao.ProcessoAdministrativo = _novoProcessoAdmService.Novo(processoAutoInfracao.ProcessoAdministrativo, processoAutoInfracao.AutoInfracao.Protocolo, usuarioLogado);
            if (!processoAutoInfracao.ProcessoAdministrativo.EhValido)
            {
                processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                return processoAutoInfracao;
            }

            processoAutoInfracao.ProcessoAdministrativoID = processoAutoInfracao.ProcessoAdministrativo.ProcessoAdministrativoID;
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao AnexarDocumentoArRecebido(ProcessoAutoInfracao processoAutoInfracao, Documento documento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (processoAutoInfracao.AutoInfracao.UltimoControlePostagem == null || !processoAutoInfracao.AutoInfracao.UltimoControlePostagem.Anexos.Any()) return processoAutoInfracao;

            foreach (var anexo in processoAutoInfracao.AutoInfracao.UltimoControlePostagem.Anexos)
            {
                var processoAdmDocumento = new ProcessoAdmDocumento(processoAutoInfracao.ProcessoAdministrativoID, $"AR {processoAutoInfracao.AutoInfracao.UltimoControlePostagem.NumeroARComMascara}", documento.DocumentoID, anexo);
                processoAutoInfracao.ProcessoAdministrativo = _documentoProcessoAdmService.AnexarDocumento(processoAdmDocumento, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAutoInfracao.ProcessoAdministrativo.EhValido)
                {
                    processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                    return processoAutoInfracao;
                }

                processoAutoInfracao.AdicionarDocumento(processoAutoInfracao.ProcessoAdministrativo.ObterUltimoDocumentoAtivo(), usuarioLogado.UsuarioID);
            }

            return processoAutoInfracao;
        }

        private ProcessoAutoInfracao AnexarPublicacaoEmDiarioOficial(ProcessoAutoInfracao processoAutoInfracao, Documento documento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (processoAutoInfracao.AutoInfracao.PublicacaoDiarioOficial == null) return processoAutoInfracao;            

            var processoAdmDocumento = new ProcessoAdmDocumento(processoAutoInfracao.ProcessoAdministrativoID, $"Publicação em Diário Oficial", documento.DocumentoID, processoAutoInfracao.AutoInfracao.PublicacaoDiarioOficial.SumarioAnexoID ?? 0);
            processoAutoInfracao.ProcessoAdministrativo = _documentoProcessoAdmService.AnexarDocumentoExistente(processoAdmDocumento, usuarioLogado);
            if (!processoAutoInfracao.ProcessoAdministrativo.EhValido)
            {
                processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                return processoAutoInfracao;
            }

            processoAutoInfracao.AdicionarDocumento(processoAutoInfracao.ProcessoAdministrativo.ObterUltimoDocumentoAtivo(), usuarioLogado.UsuarioID);

            return processoAutoInfracao;
        }


        private ProcessoAutoInfracao AnexarAutoInfracaoAssinado(ProcessoAutoInfracao processoAutoInfracao, Documento documento, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (processoAutoInfracao.AutoInfracao.Anexo == null)
            {
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível obter o Auto de Infração assinado!");
                return processoAutoInfracao;
            }

            var processoAdmDocumento = new ProcessoAdmDocumento(processoAutoInfracao.ProcessoAdministrativoID, "Auto Infração Assinado", documento.DocumentoID, processoAutoInfracao.AutoInfracao.Anexo);
            processoAutoInfracao.ProcessoAdministrativo = _documentoProcessoAdmService.AnexarDocumento(processoAdmDocumento, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!processoAutoInfracao.ProcessoAdministrativo.EhValido)
            {
                processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                return processoAutoInfracao;
            }

            processoAutoInfracao.AdicionarDocumento(processoAutoInfracao.ProcessoAdministrativo.ObterUltimoDocumentoAtivo(), usuarioLogado.UsuarioID);
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao AnexarBoletoQuite(DocumentoPdf relatorioBoletoQuite, ProcessoAutoInfracao processoAutoInfracao, int documentoID, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (relatorioBoletoQuite?.Arquivo == null) return processoAutoInfracao;

            var processoAdmDocumento = new ProcessoAdmDocumento(processoAutoInfracao.ProcessoAdministrativoID, "Recibo Boleto AI", documentoID, new Anexo { Arquivo = relatorioBoletoQuite.Arquivo, NomeArquivo = "Recibo Boleto AI.pdf" });
            processoAutoInfracao.ProcessoAdministrativo = _documentoProcessoAdmService.AnexarDocumento(processoAdmDocumento, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!processoAutoInfracao.ProcessoAdministrativo.EhValido)
            {
                processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                return processoAutoInfracao;
            }

            processoAutoInfracao.AdicionarDocumento(processoAutoInfracao.ProcessoAdministrativo.ObterUltimoDocumentoAtivo(), usuarioLogado.UsuarioID);
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao AnexarFichaDeVisita(DocumentoPdf relatorioFichaVisita, ProcessoAutoInfracao processoAutoInfracao, int documentoID, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (relatorioFichaVisita.Arquivo == null)
            {
                processoAutoInfracao.AdicionarQuebraDeRegra("O relatório da Ficha de Visita não foi informado!");
                return processoAutoInfracao;
            }

            var processoAdmDocumentoRecurso = new ProcessoAdmDocumento(processoAutoInfracao.ProcessoAdministrativoID, "Ficha de Visita", documentoID, new Anexo { Arquivo = relatorioFichaVisita.Arquivo, NomeArquivo = "Ficha de Visita.pdf" });
            processoAutoInfracao.ProcessoAdministrativo = _documentoProcessoAdmService.AnexarDocumento(processoAdmDocumentoRecurso, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!processoAutoInfracao.ProcessoAdministrativo.EhValido)
            {
                processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                return processoAutoInfracao;
            }

            processoAutoInfracao.AdicionarDocumento(processoAutoInfracao.ProcessoAdministrativo.ObterUltimoDocumentoAtivo(), usuarioLogado.UsuarioID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao AnexarRecursos(List<DocumentoPdf> relatoriosRecursos, ProcessoAutoInfracao processoAutoInfracao, int documentoID, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            foreach (var documentoRecurso in relatoriosRecursos)
            {
                var defesaAutoInfracao = processoAutoInfracao.AutoInfracao.Defesas.FirstOrDefault(x => x.DefesaRecursoID == documentoRecurso.DocumentoID);
                if (defesaAutoInfracao == null)
                {
                    processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível localizar o recurso selecionado!");
                    return processoAutoInfracao;
                }

                var processoAdmDocumentoRecurso = new ProcessoAdmDocumento(processoAutoInfracao.ProcessoAdministrativoID, $"Recurso {defesaAutoInfracao.DefesaRecurso.Protocolo.ProtocoloFormatado}", documentoID, new Anexo { Arquivo = documentoRecurso.Arquivo, NomeArquivo = $"Recurso {defesaAutoInfracao.DefesaRecurso.Protocolo.ProtocoloFormatado}.pdf" });
                processoAutoInfracao.ProcessoAdministrativo = _documentoProcessoAdmService.AnexarDocumento(processoAdmDocumentoRecurso, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAutoInfracao.ProcessoAdministrativo.EhValido)
                {
                    processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                    return processoAutoInfracao;
                }

                processoAutoInfracao.AdicionarDocumento(processoAutoInfracao.ProcessoAdministrativo.ObterUltimoDocumentoAtivo(), usuarioLogado.UsuarioID);
                if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

                foreach (var anexo in defesaAutoInfracao.DefesaRecurso.Anexos)
                {
                    var processoAdmDocumentoAnexoRecurso = new ProcessoAdmDocumento(processoAutoInfracao.ProcessoAdministrativoID, $"{anexo.NomeAnexoSemExtensao} - Recurso {defesaAutoInfracao.DefesaRecurso.Protocolo.ProtocoloFormatado}", documentoID, anexo);
                    processoAutoInfracao.ProcessoAdministrativo = _documentoProcessoAdmService.AnexarDocumento(processoAdmDocumentoAnexoRecurso, nomeDoBancoArquivoAtivo, usuarioLogado);
                    if (!processoAutoInfracao.ProcessoAdministrativo.EhValido)
                    {
                        processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                        return processoAutoInfracao;
                    }

                    processoAutoInfracao.AdicionarDocumento(processoAutoInfracao.ProcessoAdministrativo.ObterUltimoDocumentoAtivo(), usuarioLogado.UsuarioID);
                    if (!processoAutoInfracao.EhValido) return processoAutoInfracao;
                }

                documentoRecurso.Complementares.ForEach(anexoArt =>
                {
                    var nomeAnexo = $"{anexoArt.NomeDocumento} - Recurso {defesaAutoInfracao.DefesaRecurso.Protocolo.ProtocoloFormatado}";
                    var processoAdmDocumentoArtRecurso = new ProcessoAdmDocumento(processoAutoInfracao.ProcessoAdministrativoID, nomeAnexo, documentoID, new Anexo { Arquivo = anexoArt.Arquivo, NomeArquivo = $"{nomeAnexo}.pdf" });
                    processoAutoInfracao.ProcessoAdministrativo = _documentoProcessoAdmService.AnexarDocumento(processoAdmDocumentoArtRecurso, nomeDoBancoArquivoAtivo, usuarioLogado);
                    if (!processoAutoInfracao.ProcessoAdministrativo.EhValido)
                    {
                        processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                        return;
                    }

                    processoAutoInfracao.AdicionarDocumento(processoAutoInfracao.ProcessoAdministrativo.ObterUltimoDocumentoAtivo(), usuarioLogado.UsuarioID);
                    if (!processoAutoInfracao.EhValido) return;
                });
            }

            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao AnexarInstrucoes(List<DocumentoPdf> relatoriosInstrucoes, ProcessoAutoInfracao processoAutoInfracao, int documentoID, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            foreach (var documentoRecurso in relatoriosInstrucoes)
            {
                var instrucao = processoAutoInfracao.AutoInfracao.Instrucoes.FirstOrDefault(x => x.AutoInfracaoInstrucaoID == documentoRecurso.DocumentoID);
                if (instrucao == null)
                {
                    processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível localizar a instrução do AI!");
                    return processoAutoInfracao;
                }

                var processoAdmDocumentoInstrucao = new ProcessoAdmDocumento
                {
                    ProcessoAdministrativoID = processoAutoInfracao.ProcessoAdministrativoID,
                    Titulo = $"Instrução nº{instrucao.AutoInfracaoInstrucaoID}",
                    DocumentoID = documentoID,
                    Anexo = new Anexo { Arquivo = documentoRecurso.Arquivo, NomeArquivo = $"Instrução nº{instrucao.AutoInfracaoInstrucaoID}.pdf" }
                };
                processoAutoInfracao.ProcessoAdministrativo = _documentoProcessoAdmService.AnexarDocumento(processoAdmDocumentoInstrucao, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!processoAutoInfracao.ProcessoAdministrativo.EhValido)
                {
                    processoAutoInfracao.AdicionarQuebrasDeRegra(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                    return processoAutoInfracao;
                }

                processoAutoInfracao.AdicionarDocumento(processoAutoInfracao.ProcessoAdministrativo.ObterUltimoDocumentoAtivo(), usuarioLogado.UsuarioID);
                if (!processoAutoInfracao.EhValido) return processoAutoInfracao;
            }

            return processoAutoInfracao;
        }
        private void CadastrarPessoaSimplificada(ProcessoAutoInfracao processoAuto, UsuarioLogado usuarioLogado)
        {
            var autuado = processoAuto.ObterAutuado();
            if (autuado == null)
            {
                processoAuto.AdicionarQuebraDeRegra("O autuado não foi informado como interessado no processo administrativo!");
                return;
            }

            if (autuado.Pessoa != null && autuado.Pessoa.PossuiEnderecoCorrespondenciaAtivo()) return;

            if (autuado.Pessoa == null)
            {
                if (!_pessoaRepository.ExistePessoaCadastradaComCpfOuCnpj(autuado.CpfCnpj))
                    CadastrarPessoaSimplificadaVinculandoNoAutuado(processoAuto, autuado, usuarioLogado);
                else
                    autuado.InformarPessoa(_pessoaRepository.ObterPorCpfCnpj(autuado.CpfCnpj));
            }

            if (autuado.Pessoa != null && !autuado.Pessoa.PossuiEnderecoCorrespondenciaAtivo())
            {
                autuado.Pessoa.AdicionarEndereco(new Endereco(processoAuto.Endereco), usuarioLogado.UsuarioID);
                if (autuado.Pessoa.EhValido) return;

                processoAuto.AdicionarQuebrasDeRegra(autuado.Pessoa.ObterMensagens());
            }
        }
        private void CadastrarPessoaSimplificadaVinculandoNoAutuado(ProcessoAutoInfracao processoAuto, ProcessoAdmInteressado autuado, UsuarioLogado usuarioLogado)
        {
            var endereco = new Endereco(processoAuto.Endereco);
            Pessoa pessoa;

            if (autuado.TipoPessoa == ETipoPessoa.FÍSICA)
            {
                var pessoaFisica = new PessoaFisica(autuado);
                pessoaFisica.Enderecos.Add(endereco);
                pessoa = _pessoaSimplificadaService.NovaPF(pessoaFisica, false, usuarioLogado);
            }
            else
            {
                var pessoaJuridica = new PessoaJuridica(autuado);
                pessoaJuridica.Enderecos.Add(endereco);
                pessoa = _pessoaSimplificadaService.NovaPJ(pessoaJuridica, usuarioLogado);
            }

            if (pessoa.EhValido)
                autuado.InformarPessoa(pessoa);
            else
                processoAuto.AdicionarQuebrasDeRegra(pessoa.ObterMensagens());
        }
    }
}