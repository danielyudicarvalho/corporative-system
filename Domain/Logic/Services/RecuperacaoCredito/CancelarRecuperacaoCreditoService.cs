namespace Domain.Logic.Services.RecuperacaoCredito
{
    using Commons.Util;
    using ConstantTypes.Processo;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Entities.RecuperacaoCredito;
    using Interfaces.Repository.Modules.RecuperacaoCredito;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.RecuperacaoCredito;
    using System.Transactions;

    public class CancelarRecuperacaoCreditoService : BaseRecuperacaoCreditoService, ICancelarRecuperacaoCreditoService
    {
        private readonly IArquivarDesarquivarProcessoAdministrativoService _arquivarDesarquivarProcessoAdministrativoService;

        public CancelarRecuperacaoCreditoService(IRecuperacaoCreditoRepository repository, IArquivarDesarquivarProcessoAdministrativoService arquivarDesarquivarProcessoAdministrativoService) : base(repository)
        {
            _arquivarDesarquivarProcessoAdministrativoService = arquivarDesarquivarProcessoAdministrativoService;
        }

        public RecuperacaoCredito Cancelar(int recuperacaoCreditoID, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorID(recuperacaoCreditoID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            using (var transacao = new TransactionScope())
            {
                recuperacaoCredito = ArquivarProcessoAdministrativo(recuperacaoCredito, usuarioLogado);
                if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

                recuperacaoCredito.Cancelar(usuarioLogado.UsuarioID);
                if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

                recuperacaoCredito.EhValido = _repository.Atualizar(recuperacaoCredito);
                if (recuperacaoCredito.EhValido) transacao.Complete();
            }

            recuperacaoCredito.AdicionarMensagem(recuperacaoCredito.EhValido ? "Recuperação de crédito cancelada com sucesso!" : "Não foi possível cancelar a recuperação de crédito!", recuperacaoCredito.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return recuperacaoCredito;
        }

        private RecuperacaoCredito ArquivarProcessoAdministrativo(RecuperacaoCredito recuperacaoCredito, UsuarioLogado usuarioLogado)
        {
            if (!recuperacaoCredito.ProcessoAdministrativoID.HasValue) return recuperacaoCredito;

            var processoAdmArquivar = new ProcessoAdministrativo
            {
                Descricao = EProcessoMotivo.Cancelamento_de_Recuperação_de_Crédito.Descricao(),
                ProcessoMotivoID = (int)EProcessoMotivo.Cancelamento_de_Recuperação_de_Crédito,
                ProcessoAdministrativoID = recuperacaoCredito.ProcessoAdministrativoID ?? 0
            };
            processoAdmArquivar = _arquivarDesarquivarProcessoAdministrativoService.Arquivar(processoAdmArquivar, usuarioLogado);
            if (processoAdmArquivar.EhValido) return recuperacaoCredito;

            recuperacaoCredito.EhValido = false;
            recuperacaoCredito.AdicionarMensagens(processoAdmArquivar.ObterMensagens());
            return recuperacaoCredito;
        }
    }
}