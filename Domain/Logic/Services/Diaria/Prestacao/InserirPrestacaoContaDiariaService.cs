namespace Domain.Logic.Services.Diaria.Prestacao
{
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Diaria.PrestacaoConta;
    using Entities.Diaria.Solicitacao;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Diaria;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Diaria;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public partial class PrestacaoContaDiariaService : BaseSolicitacaoDiariaService, IPrestacaoContaDiariaService
    {
        private readonly IAnexoService _anexoService;
        private readonly IDiariaMotivoRepository _motivoRepository;
        private readonly IProtocoloService _protocoloService;
        private readonly IDocumentoProcessoAdministrativoService _documentoProcessoAdmService;
        private readonly IDocumentoService _documentoService;
        private readonly IUsuarioRepository _usuarioRepository;

        public PrestacaoContaDiariaService(IDiariaSolicitacaoRepository repository, INotificacaoService notificacaoService, IMensagemPadraoService mensagemPadraoService,
            IEnviarEmail enviarEmail, IAnexoService anexoService, IDiariaMotivoRepository motivoRepository,
            IProtocoloService protocoloService, IDocumentoProcessoAdministrativoService documentoProcessoAdmService, IDocumentoService documentoService, IUsuarioRepository usuarioRepository) : base(repository, notificacaoService, mensagemPadraoService, enviarEmail)
        {
            _anexoService = anexoService;
            _motivoRepository = motivoRepository;
            _protocoloService = protocoloService;
            _documentoProcessoAdmService = documentoProcessoAdmService;
            _documentoService = documentoService;
            _usuarioRepository = usuarioRepository;
        }

        public DiariaSolicitacao ObterParaInserirPrestacaoConta(Guid codigo)
        {
            var diaria = ObterPorGuid(codigo);
            if (!diaria.EhValido) return diaria;

            diaria.VerificaSePodeInformarPrestacaoDeContas();
            return diaria;
        }

        public DiariaSolicitacao Inserir(Guid codigo, DiariaPrestacaoConta prestacao, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var diaria = ObterParaInserirPrestacaoConta(codigo);
            if (!diaria.EhValido) return diaria;

            var novaPrestacao = new DiariaPrestacaoConta(prestacao.RelatorioPrestacao, diaria, usuarioLogado.UsuarioID);

            using (var transacao = new TransactionScope())
            {
                AnexarRelatorio(diaria, novaPrestacao, prestacao.Anexos, nomeBanco, usuarioLogado);
                if (!diaria.EhValido) return diaria;

                ConfigurarEAnexarArquivosDosItensDeRoteiro(prestacao, nomeBanco, usuarioLogado, novaPrestacao);

                novaPrestacao.Protocolo = _protocoloService.GerarProtocolo(ETipoProtocolo.Solicitação_Diária);
                if (!novaPrestacao.Protocolo.EhValido)
                {
                    diaria.AdicionarQuebrasDeRegra(novaPrestacao.Protocolo.ObterMensagens());
                    return diaria;
                }

                diaria.NovaPrestacaoDeContas(novaPrestacao, usuarioLogado.UsuarioID);
                if (!diaria.EhValido) return diaria;

                if (_repository.Atualizar(diaria))
                {
                    EnviarEmailComNotificacaoBeneficiario(diaria, usuarioLogado);
                    diaria.AdicionarMensagemDeSucesso("Prestação de contas realizada com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    diaria.AdicionarQuebraDeRegra("Não foi possível realizar a prestação de contas!");
                    transacao.Dispose();
                }
            }

            return diaria;
        }

        private void ConfigurarEAnexarArquivosDosItensDeRoteiro(DiariaPrestacaoConta prestacao, string nomeBanco, UsuarioLogado usuarioLogado, DiariaPrestacaoConta novaPrestacao)
        {
            foreach (var item in prestacao.Itens)
            {
                if (item.Anexos.Any())
                {
                    item.Anexos.ForEach(a => a.PreencherCamposNomeChavePrimariaTabela(typeof(DiariaSolicitacao).FullName, novaPrestacao.Solicitacao.DiariaSolicitacaoID));
                    _anexoService.Inserir(item.Anexos, nomeBanco, usuarioLogado);
                    item.AnexosRoteiro = item.Anexos.Select(x => x.SumarioAnexo).ToList();
                }

                novaPrestacao.AdicionarItem(item, usuarioLogado.UsuarioID);
            }
        }
        private void AnexarRelatorio(DiariaSolicitacao diaria, DiariaPrestacaoConta prestacao, List<Anexo> anexos, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            if (!anexos.Any()) return;

            anexos.ForEach(a => a.PreencherCamposNomeChavePrimariaTabela(typeof(DiariaSolicitacao).FullName, diaria.DiariaSolicitacaoID));
            var novoAnexo = _anexoService.Inserir(anexos, nomeBanco, usuarioLogado);

            if (!novoAnexo.EhValido)
            {
                diaria.AdicionarQuebrasDeRegra(novoAnexo.ObterMensagens());
                return;
            }

            prestacao.AnexosRelatorioPrestacao = anexos.Select(x => x.SumarioAnexo).ToList();
        }
    }
}