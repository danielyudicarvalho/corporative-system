namespace Domain.Logic.Services.DividaAtiva.Administrativa.Cobranca
{
    using static System.DateTime;
    using System.Transactions;
    using System.Collections.Generic;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using Entities.DividaAtiva;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    public class TermoInscricaoDividaAtivaService : BaseDividaAtivaService, ITermoInscricaoDividaAtivaService
    {
        private readonly IDocumentoProcessoAdministrativoService documentoProcessoAdmService;
        private readonly IDocumentoService documentoService;
        private readonly IDividaAtivaLivroRepository livroRepository;

        public TermoInscricaoDividaAtivaService(IDividaAtivaRepository repository, IDividaAtivaMemoriaCalculoService dividaAtivaMemoriaCalculoService, IDocumentoProcessoAdministrativoService documentoProcessoAdmService, IDocumentoService documentoService, IDividaAtivaLivroRepository livroRepository) : base(repository, dividaAtivaMemoriaCalculoService)
        {
            this.documentoProcessoAdmService = documentoProcessoAdmService;
            this.documentoService = documentoService;
            this.livroRepository = livroRepository;
        }

        public DividaAtiva ObterParaGerarTermo(int dividaAtivaID)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSePodeGerarTermoInscricao();
            return dividaAtiva;
        }

        public DividaAtiva Gerar(int dividaAtivaID, DividaAtivaTermoInscricao notificacao, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterParaGerarTermo(dividaAtivaID);

            if (!dividaAtiva.EhValido) return dividaAtiva;

            var livro = livroRepository.ObterUltimoAtivoDoExercicio();
            if (livro == null)
            {
                dividaAtiva.AdicionarQuebraDeRegra($"Não foi possível obter o Livro de Registro da Dívida Ativa para o exercício de {Now.Year}");
                return dividaAtiva;
            }

            using (var ts = new TransactionScope())
            {

                var processoAdmDocumento = documentoProcessoAdmService.NovoDocumento(
                    new ProcessoAdmDocumento(livro.ProcessoAdministrativoID,
                        ETipoCobrancaDividaAtiva.Termo_de_Inscrição.Descricao(),
                        "Documento provisório para o termo de inscrição!"), usuarioLogado);
                if (!processoAdmDocumento.EhValido)
                {
                    dividaAtiva.AdicionarQuebrasDeRegra(processoAdmDocumento.ObterMensagens());
                    return dividaAtiva;
                }

                var cobranca = new DividaAtivaCobranca(notificacao.EnderecoCorrespondenciaID > 0
                        ? new DividaAtivaTermoInscricao(livro, processoAdmDocumento,
                            notificacao.EnderecoCorrespondenciaID,
                            notificacao.UsuarioAssinadorID)
                        : new DividaAtivaTermoInscricao(livro, processoAdmDocumento,
                            notificacao.EnderecoCorrespondencia,
                            notificacao.UsuarioAssinadorID, usuarioLogado.UsuarioID),
                    dividaAtiva.ObterProximaOrdemParaGerarCobranca(), usuarioLogado.UsuarioID);

                GerarEAdicionaMemoriaDeCalculoNaCobranca(usuarioLogado, dividaAtiva, cobranca);

                if (!cobranca.EhValido) return dividaAtiva;

                dividaAtiva.GerarTermoInscricao(cobranca, usuarioLogado.UsuarioID);

                if (!dividaAtiva.EhValido) return dividaAtiva;

                if (Repository.Atualizar(dividaAtiva))
                {
                    dividaAtiva.AdicionarMensagemDeSucesso("Termo de inscrição gerada com sucesso!");
                    ts.Complete();
                }
                else
                {
                    dividaAtiva.AdicionarQuebraDeRegra("Não foi possível gerar o Termo de inscrição!");
                    ts.Dispose();
                }

            }

            return dividaAtiva;
        }

        public DividaAtiva InformarAnexo(int dividaAtivaID, Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var divida = ObterPorID(dividaAtivaID);
            if (!divida.EhValido) return divida;

            divida.VerificaSePodeInformarProcessoAdmDocumentoNoTermoDeInscricao();

            if (!divida.EhValido) return divida;

            var documento = documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(divida.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                divida.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return divida;
            }

            var documentoADM = divida.DividaAtivaCobrancaValida.TermoInscricao.ProcessoAdmDocumento;
            documentoADM.DocumentoID = documento.DocumentoID;
            documentoADM.Anexo = anexo;

            using (var ts = new TransactionScope())
            {
                var processoAdministrativo = documentoProcessoAdmService.AnexarEmDocumentoPendente(documentoADM, nomeBanco, usuarioLogado);
                if (!processoAdministrativo.EhValido)
                {
                    divida.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                    ts.Dispose();
                    return divida;
                }

                processoAdministrativo = documentoProcessoAdmService.SolicitarAssinaturaDocumento(divida.DividaAtivaCobrancaValida.TermoInscricao.Livro.ProcessoAdministrativoID, new List<int> {divida.DividaAtivaCobrancaValida.TermoInscricao.UsuarioAssinadorID}, new ProcessoAdmControleAssinatura(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL, divida.DividaAtivaCobrancaValida.TermoInscricao.ProcessoAdmDocumentoID), usuarioLogado);

                if (processoAdministrativo.EhValido)
                {
                    divida.AdicionarMensagem("PDF do Termo de inscrição gerada com sucesso!", ETipoMensagem.SUCESSO);
                    ts.Complete();
                }
                else
                {
                    divida.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                    ts.Dispose();
                    return divida;
                }
            }

            return divida;
        }

        public DividaAtiva CancelarTermo(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSePodeCancelarTermoInscricao();

            if (!dividaAtiva.EhValido) return dividaAtiva;

            using (var ts = new TransactionScope())
            {
                var processoAdmDocumento = documentoProcessoAdmService.NovoDocumento(new ProcessoAdmDocumento(dividaAtiva.DividaAtivaCobrancaValida.TermoInscricao.Livro.ProcessoAdministrativoID,EAcaoDividaAtiva.Termo_de_Inscrição_Cancelado.Descricao(),$"Cancelamento do Termo de Inscrição nº {dividaAtiva.DividaAtivaCobrancaValida.TermoInscricao.ObterNumero()} (id: {dividaAtiva.DividaAtivaCobrancaValida.TermoInscricao.ProcessoAdmDocumentoID})."), usuarioLogado);
                if (!processoAdmDocumento.EhValido)
                {
                    dividaAtiva.AdicionarQuebrasDeRegra(processoAdmDocumento.ObterMensagens());
                    return dividaAtiva;
                }

                processoAdmDocumento = documentoProcessoAdmService.Finalizar(processoAdmDocumento, usuarioLogado);
                if (!processoAdmDocumento.EhValido)
                {
                    dividaAtiva.AdicionarQuebrasDeRegra(processoAdmDocumento.ObterMensagens());
                    return dividaAtiva;
                } 

                dividaAtiva.CancelarTermoInscricao(usuarioLogado.UsuarioID);

                if (!dividaAtiva.EhValido) return dividaAtiva;

                if (Repository.Atualizar(dividaAtiva))
                {
                    dividaAtiva.AdicionarMensagem("Termo de inscrição cancelado com sucesso!", ETipoMensagem.SUCESSO);
                    ts.Complete();
                }
                else
                {
                    dividaAtiva.AdicionarQuebraDeRegra("Não foi possível cancelar o Termo de inscrição!");
                    ts.Dispose();
                }
            }

            return dividaAtiva;
        }
    }
}
