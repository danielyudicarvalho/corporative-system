namespace Domain.Logic.Services.Reuniao.Incumbencia.Decisao
{
    using System;
    using Architecture;
    using Entities.Reuniao.Votacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Votacao;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Incumbencia.Decisao;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using Domain.Logic.Interfaces.Service.Modules.Atendimento.Processo;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    public partial class DecisaoReuniaoService : BaseService<Reuniao>, IDecisaoReuniaoService
    {
        private readonly IReuniaoRepository repository;
        private readonly IMensagemPadraoService mensagemPadraoService;
        private readonly IProcessoAutoInfracaoService processoAIService;
        private readonly IDocumentoProcessoAdministrativoService documentoProcessoAdmService;
        private readonly IProcessoAtendimentoService processoAtendimentoService;
        private readonly IDocumentoService documentoService;
        public DecisaoReuniaoService(IReuniaoRepository repository, IMensagemPadraoService mensagemPadraoService, IProcessoAutoInfracaoService processoAiService, IDocumentoProcessoAdministrativoService documentoProcessoAdmService, IProcessoAtendimentoService processoAtendimentoService, IDocumentoService documentoService) : base(repository)
        {
            this.repository = repository;
            this.mensagemPadraoService = mensagemPadraoService;
            processoAIService = processoAiService;
            this.documentoProcessoAdmService = documentoProcessoAdmService;
            this.processoAtendimentoService = processoAtendimentoService;
            this.documentoService = documentoService;
        }

        public Reuniao InformarUltimoNumeroDecisao(Guid codigo,int numero, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);

            if (!reuniao.EhValido) return reuniao;

            reuniao.VerificaSePodeInformarNumeroDecisao();

            if (!reuniao.EhValido) return reuniao;

            if (repository.ExisteDecisaoMaiorQueONumeroParaOExercicio(numero, reuniao.Pauta.Agenda.Exercicio ?? 0,
                reuniao.Pauta.Agenda.FinalidadeValorID, reuniao.Pauta.Agenda.AreaID))
            {
                reuniao.AdicionarQuebraDeRegra($"Já existe decisão cadastrada com número maior que {numero}!");
                return reuniao;
            }

            reuniao.InformarUltimoNumeroDecisao(numero,usuarioLogado.UsuarioID);

            if (!reuniao.EhValido) return reuniao;

            if (repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Número informado com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi possível informar o ultimo número da decisão!");

            return reuniao;
        }

        public Reuniao EditarDecisao(Guid codigo, ReuniaoDecisaoItem decisao, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);

            if (!reuniao.EhValido) return reuniao;

            reuniao.EditarDecisao(decisao, usuarioLogado.UsuarioID);

            if (!reuniao.EhValido) return reuniao;

            if (repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Decisão salva com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra($"Não foi possível salvar as alterações da decisão!");

            return reuniao;
        }

        public Reuniao ObterPorCodigo(Guid codigo)
        {
            var reuniao =  repository.ObterPorCodigo(codigo);
            if (reuniao != null) return reuniao;

            reuniao = new Reuniao();
            reuniao.AdicionarQuebraDeRegra("Não foi possível localizar a reunião!");
            return reuniao;
        }

       
    }
}
