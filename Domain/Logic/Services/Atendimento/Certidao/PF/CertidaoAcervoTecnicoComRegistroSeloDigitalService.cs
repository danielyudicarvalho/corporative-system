namespace Domain.Logic.Services.Atendimento.Certidao.PF
{
    using Commons.Util;
    using System.Transactions;
    using System.Collections.Generic;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes;
    using static System.DateTime;

    public partial class CertidaoPessoaFisicaService
    {    

        public CertidaoPessoaFisica ObterParaInformarIntervaloSelos(int certidaoPessoaFisicaID, UsuarioLogado usuarioLogado)
        {
            var certidaoPessoaFisica = ObterPorID(certidaoPessoaFisicaID);

            if (certidaoPessoaFisica.EhValido)
                certidaoPessoaFisica.VerificaSePodeInformarIntervaloDeSelos(usuarioLogado.EhFuncionarioDoCrea);

            return certidaoPessoaFisica;
        }

        public CertidaoPessoaFisica GerarPorProcessoAtendimento(int processoAtendimentoID, UsuarioLogado usuarioLogado)
        {
            var certidao = new CertidaoPessoaFisica(processoAtendimentoRepository.ObterPorID(processoAtendimentoID), usuarioLogado.UsuarioID);
            if (!certidao.EhValido) return certidao;

            certidao.EstadoValidoNovaCertidaoPorProcessoAtendimento();
            if (!certidao.EhValido) return certidao;

            if (repository.Inserir(certidao))
                certidao.AdicionarMensagemDeSucesso("Registro de atestado gerado com sucesso!");
            else
                certidao.AdicionarQuebraDeRegra("Não foi possível gerar o registro de atestado com sucesso!");

            return certidao;
        }

        public CertidaoPessoaFisica InformarIntervaloSelosDigital(int certidaoPessoaFisicaID, List<int> documentosIDs, UsuarioLogado usuarioLogado)
        {
            var certidaoPessoaFisicaDB = ObterParaInformarIntervaloSelos(certidaoPessoaFisicaID, usuarioLogado);
            if (!certidaoPessoaFisicaDB.EhValido) return certidaoPessoaFisicaDB;

            certidaoPessoaFisicaDB.VerificaSePodeGerarCatDigital(documentosIDs);

            if (!certidaoPessoaFisicaDB.EhValido) return certidaoPessoaFisicaDB;

            certidaoPessoaFisicaDB.AdicionarDocumenosDoAtestado(documentosIDs);

            var docsPedf = new List<DocumentoPdf>();

            ConfigurarArquivosPdfs(certidaoPessoaFisicaDB, docsPedf);

            var totalDepaginas = PdfHelper.MergePdfsSemNumeroDePaginas(docsPedf).PdfTotalDePaginas();
            var maiorSelo = repository.ObterMaiorIntervaloDeSeloPorTipo(ETipoSelo.Digital);
            var seloInicial = maiorSelo + 1;
            var seloFinal = maiorSelo + totalDepaginas;

            certidaoPessoaFisicaDB.InformarIntervaloDeSelos(seloInicial, seloFinal, ETipoSelo.Digital, usuarioLogado.UsuarioID);
            certidaoPessoaFisicaDB.EstadoValidoInformarIntervaloDeSelos(maiorSelo);

            if (!certidaoPessoaFisicaDB.EhValido) return certidaoPessoaFisicaDB;

            if (repository.Atualizar(certidaoPessoaFisicaDB))
                certidaoPessoaFisicaDB.AdicionarMensagemDeSucesso("Intervalo de selos informado com sucesso!");
            else
                certidaoPessoaFisicaDB.AdicionarQuebraDeRegra("Erro ao informar o intervalo de selos!");

            return certidaoPessoaFisicaDB;

        }

        public CertidaoPessoaFisica SalvarPdfCatDigital(int certidaoPessoaFisicaID, DocumentoPdf certidao, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var certidaoPessoaFisica = ObterPorID(certidaoPessoaFisicaID);

            if (certidaoPessoaFisica.EhValido) certidaoPessoaFisica.VerificaSePodeSalvarMergeCatDigital();

            if (!certidaoPessoaFisica.EhValido) return certidaoPessoaFisica;

            certidao.Data = certidaoPessoaFisica.Processo.DataCadastro;

            var docsPdfs = new List<DocumentoPdf>( );
            ConfigurarArquivosPdfs(certidaoPessoaFisica, docsPdfs);

            var mergCat = new List<DocumentoPdf>
            {
                certidao,
                new DocumentoPdf
                {
                    Arquivo = PdfHelper.MergePdfsComSelo(docsPdfs, certidaoPessoaFisica.SeloInicial ?? 0, @"Content\images\selo_cat.jpg"),
                    TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF, 
                    Data = DateTime.Now,
                    NomeDocumento = "Atestado"
                    
                }
            };

            var arquivo = new Anexo { Arquivo =  PdfHelper.MergePdfsSemNumeroDePaginas(mergCat), NomeArquivo = "cat.pdf" };
            arquivo.PreencherCamposNomeChavePrimariaTabela(typeof(CertidaoPessoaFisica).FullName, certidaoPessoaFisicaID);

            using (var transacao = new TransactionScope())
            {

                anexoService.Inserir(arquivo, nomeBanco, usuarioLogado);

                if (!arquivo.EhValido)
                {
                    certidaoPessoaFisica.AdicionarQuebrasDeRegra(arquivo.ObterMensagens());
                    return certidaoPessoaFisica;
                }

                certidaoPessoaFisica.InformarSumarioAnexo(arquivo.SumarioAnexo?.SumarioAnexoID ?? 0, usuarioLogado.UsuarioID);

                if (repository.Atualizar(certidaoPessoaFisica))
                {
                    certidaoPessoaFisica.AdicionarMensagemDeSucesso("Intervalo de selos informado com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    certidaoPessoaFisica.AdicionarQuebraDeRegra("Erro ao informar o intervalo de selos!");
                    transacao.Dispose();
                }
            }


            return certidaoPessoaFisica;
        }

        public CertidaoPessoaFisica SubstituirCatDigital(int certidaoPessoaFisicaID, UsuarioLogado usuarioLogado)
        {
            var certidaoPessoaFisica = ObterPorID(certidaoPessoaFisicaID);          

            if (!certidaoPessoaFisica.EhValido) return certidaoPessoaFisica;

            certidaoPessoaFisica.Substituir(usuarioLogado.UsuarioID);

            if (!certidaoPessoaFisica.EhValido) return certidaoPessoaFisica;

            if (repository.Atualizar(certidaoPessoaFisica))
                certidaoPessoaFisica.AdicionarMensagemDeSucesso($"Certidão {certidaoPessoaFisica.CertidaoPessoaFisicaID} substituida com sucesso! Nova {certidaoPessoaFisica.CertidoesSubstitutas.LastOrDefault()?.CertidaoPessoaFisicaID}.");
            else
                certidaoPessoaFisica.AdicionarQuebraDeRegra($"Erro ao substituir a certidão {certidaoPessoaFisica.CertidaoPessoaFisicaID}!");

            return certidaoPessoaFisica;
        }


        public CertidaoPessoaFisica EnviarEmailNotificadorCat(int certidaoPessoaFisicaID, int usuarioID)
        {
            var certidaoPessoaFisica = ObterPorID(certidaoPessoaFisicaID);

            certidaoPessoaFisica.VerificaSePodeEnviarEmailCatDisponivel();

            if (!certidaoPessoaFisica.EhValido) return certidaoPessoaFisica;

            var argumentos = new List<object>
            {
                certidaoPessoaFisica.Processo?.Solicitacao?.NumeroProtocoloFormatado,
                certidaoPessoaFisica.Processo?.Solicitacao?.Servico.Descricao,
                certidaoPessoaFisica.ProfissionalSistema.ToString(),
                certidaoPessoaFisica.CertidaoPessoaFisicaID,
                ObterLinkEmailParaAcessarCat(certidaoPessoaFisicaID),
                $"{Today.Day} de {((EMes)Today.Month).Descricao()} de {Today.Year}",
            }.ToArray();

            var msg = mensagemPadraoService.ObterMensagemPadraoAtiva(ETipoMensagemPadrao.Email_CAT, argumentos);

            if (!msg.EhValido)
            {
                certidaoPessoaFisica.AdicionarQuebrasDeRegra(msg.ObterMensagens());
                return certidaoPessoaFisica;
            }

            certidaoPessoaFisica.SalvarEmail(msg.MensagemFormatada, usuarioID);

            if (!certidaoPessoaFisica.EhValido) return certidaoPessoaFisica;

            enviarEmail.EnviarEmailNotificador(certidaoPessoaFisica.ProfissionalSistema.Email, certidaoPessoaFisica.Email, true, $"Certidão de Registro de Atestado nº{certidaoPessoaFisicaID}");

            if (repository.Atualizar(certidaoPessoaFisica))
                certidaoPessoaFisica.AdicionarMensagemDeSucesso("Intervalo de selos informado com sucesso!");
            else
                certidaoPessoaFisica.AdicionarQuebraDeRegra("Erro ao informar o intervalo de selos!");


            return certidaoPessoaFisica;
        }


        private void ConfigurarArquivosPdfs(CertidaoPessoaFisica certidaoPessoaFisicaDB, List<DocumentoPdf> docsPedf)
        {
            foreach (var documento in certidaoPessoaFisicaDB.DocumentosAtestado)
            {
                var docPdf = new DocumentoPdf
                {
                    NomeDocumento = documento.Titulo,
                    Data = documento.DataCadastro,
                    TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF
                };

                if (!string.IsNullOrEmpty(documento.Texto))
                    docPdf.Arquivo = documento.Texto.HtmlParaPdf("https://ecrea.creams.org.br");
                else
                {
                    documento.Anexo = anexoService.ObterPorArquivoID(documento.SumarioAnexo.ArquivoID);
                    docPdf.Arquivo = documento.Anexo?.Arquivo;
                    docPdf.TipoExtensaoDocumento =
                        (ETipoExtensaoDocumentoMergePdf)(documento.Anexo?.ObterTipoExtensaoDocumento() ?? 0);
                }

                docsPedf.Add(docPdf);
            }
        }
    }
}
