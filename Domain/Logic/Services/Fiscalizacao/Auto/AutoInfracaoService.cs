namespace Domain.Logic.Services.Fiscalizacao.Auto
{
    using Architecture;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Cadastro.Postagem;
    using Entities.Fiscalizacao.Auto;
    using Entities.Fiscalizacao.DefesaRecurso;
    using Entities.Postagem;
    using Interfaces.Repository.Modules.Fiscalizacao.Auto;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Fiscalizacao.Auto;
    using Interfaces.Service.Modules.Postagem;
    using System.Linq;
    using System.Transactions;

    public partial class AutoInfracaoService : BaseService<AutoInfracao>, IAutoInfracaoService
    {
        private new readonly IAutoInfracaoRepository _repository;
        private readonly IAnexoService _anexoService;
        private readonly IControlePostagemService _controlePostagemService;

        public AutoInfracaoService(IAutoInfracaoRepository repository, IAnexoService anexoService, IControlePostagemService controlePostagemService) : base(repository)
        {
            _repository = repository;
            _anexoService = anexoService;
            _controlePostagemService = controlePostagemService;
        }

        public AutoInfracao ObterParaGerarProcesso(int autoInfracaoID)
        {
            var autoInfracao = ObterPorID(autoInfracaoID);
            if (!autoInfracao.EhValido) return autoInfracao;

            autoInfracao.VerificaSePodeGerarProcesso();
            if (!autoInfracao.EhValido) return autoInfracao;

            autoInfracao.Defesas.ToList().ForEach(defesa => defesa.DefesaRecurso.Anexos = _anexoService.ObterAtivosPorChaveENomeTabela(defesa.DefesaRecursoID, typeof(DefesaRecurso).FullName));
            autoInfracao.Anexo = _anexoService.ObterAtivoPorChaveENomeTabela(autoInfracao.AutoInfracaoID, typeof(AutoInfracao).FullName);

            if (autoInfracao.UltimoControlePostagem != null)
                autoInfracao.UltimoControlePostagem.Anexos = _anexoService.ObterAtivosPorChaveENomeTabela(autoInfracao.UltimoControlePostagem.ControlePostagemID, typeof(ControlePostagem).FullName);


            return autoInfracao;
        }

        public AutoInfracao CancelarNumeroAR(int autoInfracaoID, UsuarioLogado usuarioLogado)
        {
            var autoInfracao = ObterPorID(autoInfracaoID);
            if (!autoInfracao.EhValido) return autoInfracao;

            var numeroAR = autoInfracao.UltimoControlePostagem?.NumeroARComMascara;
            autoInfracao.CancelarNumeroAR(usuarioLogado.UsuarioID);
            if (!autoInfracao.EhValido) return autoInfracao;

            if (_repository.Atualizar(autoInfracao))
                autoInfracao.AdicionarMensagemDeSucesso($"{numeroAR} cancelado com sucesso!");
            else
                autoInfracao.AdicionarQuebraDeRegra($"Não foi possível cancelar o {numeroAR}!");

            return autoInfracao;
        }

        public AutoInfracao ObterParaInformarDevolucaoARRecebido(int autoInfracaoID)
        {
            var autoInfracao = ObterPorID(autoInfracaoID);
            if (!autoInfracao.EhValido) return autoInfracao;

            autoInfracao.VerificaSePodeInformarDevolucaoARRecebido();
            return autoInfracao;
        }

        public AutoInfracao InformarDevolucaoARRecebido(int autoInfracaoID, string nomeDoBancoArquivoAtivo, ReceberAR devolucaoRecebimentoAR, UsuarioLogado usuarioLogado)
        {
            var autoInfracao = ObterParaInformarDevolucaoARRecebido(autoInfracaoID);
            if (!autoInfracao.EhValido) return autoInfracao;

            using (var transacao = new TransactionScope())
            {
                devolucaoRecebimentoAR.ControlePostagemID = autoInfracao.ControlePostagemAutoInfracaoID ?? 0;
                var controlePostagem = _controlePostagemService.InformarDevolucaoARRecebido(devolucaoRecebimentoAR, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!controlePostagem.EhValido)
                {
                    autoInfracao.AdicionarQuebrasDeRegra(controlePostagem.ObterMensagens());
                    return autoInfracao;
                }

                autoInfracao.AtribuirSituacaoPostagem(ESituacaoPostagem.DEVOLVIDO_APÓS_ENTREGA, usuarioLogado.UsuarioID);
                autoInfracao.EhValido = _repository.Atualizar(autoInfracao);
                if (autoInfracao.EhValido) transacao.Complete();
            }

            if (autoInfracao.EhValido)
                autoInfracao.AdicionarMensagemDeSucesso("Devolução do AR recebido realizada com sucesso!");
            else
                autoInfracao.AdicionarQuebraDeRegra("Não foi possível informar a devolução do AR recebido!");

            return autoInfracao;
        }

        private AutoInfracao ObterPorID(int autoInfracaoID)
        {
            var autoInfracao = _repository.ObterPorID(autoInfracaoID);
            if (autoInfracao != null) return autoInfracao;

            autoInfracao = new AutoInfracao();
            autoInfracao.AdicionarQuebraDeRegra("Não foi possível localizar o Auto de Infração!");
            return autoInfracao;
        }
    }
}