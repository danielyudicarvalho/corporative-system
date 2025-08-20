namespace Domain.Logic.Services.Cadastro.Arquivo.Documento
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Cadastro.Arquivo;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Cadastro.Arquivo.Documento;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public partial class DocumentoService : BaseService<Documento>, IDocumentoService
    {
        private readonly IDocumentoRepository repository;
        private readonly IMetadadoRepository metadadoRepository;

        public DocumentoService(IDocumentoRepository repository, IServicoRepository servicoRepository, IMetadadoRepository metadadoRepository) : base(repository)
        {
            this.repository = repository;
            this.metadadoRepository = metadadoRepository;
            this.servicoRepository = servicoRepository;
        }

        public Documento ObterPorID(int documentoID)
        {
            var documento = repository.ObterPorID(documentoID);
            if (documento != null) return documento;

            documento = new Documento();
            documento.AdicionarQuebraDeRegra("Documento não encontrado!");
            return documento;
        }

        public Documento ObterAtivoAutomaticoPorServicoIDTipoDocumento(int servicoID, ETipoDocumentoAutomatico tipoDocumento)
        {
            var documento = repository.ObterAtivoAutomaticoPorServicoIDTipoDocumento(servicoID, tipoDocumento);
            if (documento != null) return documento;

            documento = new Documento();
            documento.AdicionarQuebraDeRegra($"Não foi possível obter o documento automático para {tipoDocumento.Descricao()}, entre em contato com DTI!");
            return documento;
        }

        public Documento ObterAtivoAutomaticoPorTipoDocumento(ETipoDocumentoAutomatico tipoDocumento)
        {
            var documento = repository.ObterAtivoAutomaticoPorTipoDocumento(tipoDocumento);
            if (documento != null) return documento;

            documento = new Documento();
            documento.AdicionarQuebraDeRegra($"Não foi possível obter o documento automático para {tipoDocumento.Descricao()}, entre em contato com DTI!");
            return documento;
        }

        public Documento Inserir(Documento documento, UsuarioLogado usuarioLogado)
        {
            var novoDocumento = new Documento(documento.Descricao, documento.EhAutomatico, documento.TipoDocumentoAutomaticoValorID, usuarioLogado.UsuarioID);

            foreach (var metadado in documento.Metadados)
                novoDocumento.AdicionarMetadado(metadado);

            if (!novoDocumento.EstadoValido())
            {
                documento.AdicionarQuebrasDeRegra(novoDocumento.ObterMensagens());
                return documento;
            }

            if (repository.Inserir(novoDocumento))
                novoDocumento.AdicionarMensagemDeSucesso("Documento cadastrado com sucesso!");
            else
                novoDocumento.AdicionarQuebraDeRegra("Não foi possível cadastrar o Documento!");

            return novoDocumento;
        }

        public Documento Editar(Documento documento, UsuarioLogado usuarioLogado)
        {
            var documentoBd = ObterPorID(documento.DocumentoID);
            if (!documentoBd.EhValido)
            {
                documento.AdicionarQuebrasDeRegra(documentoBd.ObterMensagens());
                return documento;
            }

            using (var transacao = new TransactionScope())
            {
                foreach (var metadado in new List<Metadado>(documentoBd.Metadados))
                {
                    if (documento.MetadadoJaCadastrado(metadado)) continue;

                    documentoBd.RemoverMetadado(metadado.MetadadoID);
                    if (!metadadoRepository.Remover(metadado))
                        documentoBd.EhValido = false;
                }

                foreach (var metadado in documento.Metadados.Where(x => x.MetadadoID == 0))
                    documentoBd.AdicionarMetadado(metadado);

                documentoBd.Editar(documento, usuarioLogado.UsuarioID);
                if (!documentoBd.EstadoValido())
                {
                    documento.AdicionarQuebrasDeRegra(documentoBd.ObterMensagens());
                    transacao.Dispose();
                    return documento;
                }

                if (repository.Atualizar(documentoBd))
                {
                    documentoBd.AdicionarMensagemDeSucesso("Documento atualizado com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    documentoBd.AdicionarQuebraDeRegra("Não foi possível atualizar o documento!");
                    transacao.Dispose();
                }

                return documentoBd;
            }
        }

        public Documento ObterParaVincularServicos(int documentoID)
        {
            var documento = ObterPorID(documentoID);
            if (documento.EhValido) documento.VerificaSeEstaComSituacaoDiferenteDeCancelado();

            return documento;
        }
    }
}