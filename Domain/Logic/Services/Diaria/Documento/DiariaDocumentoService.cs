namespace Domain.Logic.Services.Diaria.Documento
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Cadastro.Arquivo;
    using ConstantTypes.Diaria;
    using ConstantTypes.Processo.Administrativo;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Diaria.Documento;
    using Entities.Diaria.Solicitacao;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Diaria;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using Interfaces.Service.Modules.Diaria;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public class DiariaDocumentoService : BaseService<DiariaSolicitacao>, IDiariaDocumentoService
    {
        private new readonly IDiariaSolicitacaoRepository _repository;
        private readonly IMensagemPadraoService _mensagemPadraoService;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IDocumentoProcessoAdministrativoService _documentoProcessoAdmService;
        private readonly IDocumentoService _documentoService;

        public DiariaDocumentoService(IDiariaSolicitacaoRepository repository, IMensagemPadraoService mensagemPadraoService, IUsuarioRepository usuarioRepository, IDocumentoService documentoService, IDocumentoProcessoAdministrativoService documentoProcessoAdministrativoService) : base(repository)
        {
            _repository = repository;
            _mensagemPadraoService = mensagemPadraoService;
            _usuarioRepository = usuarioRepository;
            _documentoService = documentoService;
            _documentoProcessoAdmService = documentoProcessoAdministrativoService;
        }

        public DiariaSolicitacao ObterParaInformarEmpenho(int diariaSolicitacaoID)
        {
            var diaria = ObterPorID(diariaSolicitacaoID);
            if (!diaria.EhValido) return diaria;

            diaria.VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_EMPENHO);
            return diaria;
        }

        public DiariaSolicitacao InformarEmpenho(int diariaSolicitacaoID, List<int> usuarios, List<Anexo> anexos, ETipoAssinaturaDocumento tipoAssinatura, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var diaria = ObterParaInformarEmpenho(diariaSolicitacaoID);
            if (!diaria.EhValido) return diaria;

            if (anexos == null || !anexos.Any())
            {
                diaria.AdicionarQuebraDeRegra("Informe ao menos um anexo!");
                return diaria;
            }

            if (usuarios == null || !usuarios.Any())
            {
                diaria.AdicionarQuebraDeRegra("Informe ao menos um usuário para assinar!");
                return diaria;
            }

            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(diaria.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                diaria.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return diaria;
            }

            var docsAdm = new List<int>();

            using (var transacao = new TransactionScope())
            {
                foreach (var anexo in anexos)
                {
                    var processoAdm = _documentoProcessoAdmService.AnexarDocumento(new ProcessoAdmDocumento(diaria.ProcessoAdministrativoID ?? 0, ETipoDocumentoDiaria.Empenho.Descricao(), documento.DocumentoID, anexo), nomeBanco, usuarioLogado);
                    if (!processoAdm.EhValido)
                    {
                        diaria.AdicionarQuebrasDeRegra(processoAdm.ObterMensagens());
                        return diaria;
                    }

                    var documentoAdm = processoAdm.ObterUltimoDocumentoAtivo();
                    processoAdm = _documentoProcessoAdmService.SolicitarAssinaturaDocumento(documentoAdm.ProcessoAdministrativoID, usuarios, new ProcessoAdmControleAssinatura(tipoAssinatura, documentoAdm.ProcessoAdmDocumentoID), usuarioLogado);

                    if (!processoAdm.EhValido)
                    {
                        diaria.AdicionarQuebrasDeRegra(processoAdm.ObterMensagens());
                        return diaria;
                    }

                    docsAdm.Add(documentoAdm.ProcessoAdmDocumentoID);
                }

                if (!diaria.EhValido) return diaria;

                diaria.AdicionarEmpenho(docsAdm, usuarioLogado.UsuarioID);
                if (!diaria.EhValido) return diaria;

                if (_repository.Atualizar(diaria))
                {
                    diaria.AdicionarMensagemDeSucesso($"{ETipoDocumentoDiaria.Autorização_para_pagamento.Descricao()} adicionado com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    diaria.AdicionarQuebraDeRegra($"Não foi possível adicionar {ETipoDocumentoDiaria.Autorização_para_pagamento.Descricao()}!");
                    transacao.Dispose();
                }
            }

            return diaria;
        }

        public DiariaDocumento ObterTextoPadraoAutorizacaoParaPagamento(int diariaSolicitacaoID)
        {
            var documento = new DiariaDocumento();

            var diaria = ObterParaInformarAutorizacaoParaPagamento(diariaSolicitacaoID);
            if (!diaria.EhValido)
            {
                documento.AdicionarQuebrasDeRegra(diaria.ObterMensagens());
                return documento;
            }

            object[] argumentos =
            {
                diaria.RoteirosAtivos.Min(x => x.DataHoraInicio).DateToStr(),
                diaria.RoteirosAtivos.Max(x => x.DataHoraFim).DateToStr(),
                string.Join(",", diaria.RoteirosAtivos.Select(x=>x.MunicipioDestino.ToString())),
                diaria.Nome,
                diaria.RoteirosAtivos.Sum(x=>x.CalculosAtivos.Sum(t=>t.ValorTotal)).ToString("C")
            };

            var mensagemPadrao = _mensagemPadraoService.ObterMensagemPadraoAtiva(ETipoMensagemPadrao.Autorização_para_pagamento, argumentos);
            if (!mensagemPadrao.EhValido)
            {
                documento.AdicionarQuebrasDeRegra(mensagemPadrao.ObterMensagens());
                return documento;
            }

            documento.DiariaSolicitacao = diaria;
            documento.ProcessoAdmDocumento = new ProcessoAdmDocumento { Texto = mensagemPadrao.MensagemFormatada };
            return documento;
        }

        public DiariaSolicitacao InformarAutorizacaoParaPagamento(int diariaSolicitacaoID, string autorizacao, int primeiroUsuario, int segundoUsuario, ETipoAssinaturaDocumento tipoAssinatura, UsuarioLogado usuarioLogado)
        {
            var diaria = ObterPorID(diariaSolicitacaoID);
            if (!diaria.EhValido) return diaria;

            if (primeiroUsuario == segundoUsuario)
            {
                diaria.AdicionarQuebraDeRegra("Os usuários que devem assinar devem ser distintos!");
                return diaria;
            }

            var usuario1 = _usuarioRepository.ObterPorID(primeiroUsuario);
            if (usuario1 == null)
            {
                diaria.AdicionarQuebraDeRegra("Primeiro usuário não foi encontrado!");
                return diaria;
            }

            var usuario2 = _usuarioRepository.ObterPorID(segundoUsuario);
            if (usuario2 == null)
            {
                diaria.AdicionarQuebraDeRegra("Segundo usuário não foi encontrado!");
                return diaria;
            }

            autorizacao = autorizacao.Replace("PrimeiroUsuarioAssinatura", usuario1.Nome);
            autorizacao = autorizacao.Replace("SgundoUsuarioAssinatura", usuario2.Nome);

            using (var transacao = new TransactionScope())
            {
                var novoDoc = _documentoProcessoAdmService.NovoDocumento(new ProcessoAdmDocumento(diaria.ProcessoAdministrativoID ?? 0, ETipoMensagemPadrao.Autorização_para_pagamento.Descricao(), autorizacao), usuarioLogado);
                if (!novoDoc.EhValido)
                {
                    diaria.AdicionarQuebrasDeRegra(novoDoc.ObterMensagens());
                    return diaria;
                }

                novoDoc = _documentoProcessoAdmService.Finalizar(novoDoc, usuarioLogado);
                if (!novoDoc.EhValido)
                {
                    diaria.AdicionarQuebrasDeRegra(novoDoc.ObterMensagens());
                    return diaria;
                }

                diaria.ProcessoAdministrativo = _documentoProcessoAdmService.SolicitarAssinaturaDocumento(diaria.ProcessoAdministrativoID ?? 0, new List<int> { primeiroUsuario, segundoUsuario }, new ProcessoAdmControleAssinatura(tipoAssinatura, novoDoc.ProcessoAdmDocumentoID), usuarioLogado);
                if (!diaria.ProcessoAdministrativo.EhValido)
                {
                    diaria.AdicionarQuebrasDeRegra(diaria.ProcessoAdministrativo.ObterMensagens());
                    return diaria;
                }

                diaria.AdicionarAutorizacaoParaPagamento(novoDoc.ProcessoAdmDocumentoID, usuarioLogado.UsuarioID);
                if (!diaria.EhValido) return diaria;

                if (_repository.Atualizar(diaria))
                {
                    diaria.AdicionarMensagemDeSucesso($"{ETipoDocumentoDiaria.Autorização_para_pagamento.Descricao()} adicionado com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    diaria.AdicionarQuebraDeRegra($"Não foi possível adicionar {ETipoDocumentoDiaria.Autorização_para_pagamento.Descricao()}!");
                    transacao.Dispose();
                }
            }

            return diaria;
        }

        private DiariaSolicitacao ObterParaInformarAutorizacaoParaPagamento(int diariaSolicitacaoID)
        {
            var diaria = ObterPorID(diariaSolicitacaoID);
            if (!diaria.EhValido) return diaria;

            diaria.VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO);
            return diaria;
        }

        private DiariaSolicitacao ObterPorID(int id)
        {
            var solicitacao = _repository.ObterPorID(id);
            if (solicitacao != null) return solicitacao;

            solicitacao = new DiariaSolicitacao();
            solicitacao.AdicionarQuebraDeRegra("Solicitação não encontrada!");
            return solicitacao;
        }
    }
}