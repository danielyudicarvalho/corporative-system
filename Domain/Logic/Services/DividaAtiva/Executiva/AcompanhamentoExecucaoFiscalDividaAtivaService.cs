namespace Domain.Logic.Services.DividaAtiva.Executiva
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.Executiva;
    using Entities.DividaAtiva.Executiva.Acompanhamento;
    using System.Linq;

    public partial class DividaAtivaCobrancaExecucaoFiscalService
    {
        public DividaAtivaCobrancaExecucaoFiscal NovoAcompanhamento(DividaAtivaExecucaoFiscalAcompanhamento acompanhamento, UsuarioLogado usuarioLogado)
        {
            var execucaoFiscal = ObterPorID(acompanhamento.DividaAtivaCobrancaExecucaoFiscalID);
            if (!execucaoFiscal.EhValido) return execucaoFiscal;

            var tipos = execucaoFiscalAcompanhamentoTipoRepository.ObterAtivosPorTipo(acompanhamento.TipoAcompanhamentoValorID).ToList();
            if (!tipos.Any())
            {
                execucaoFiscal.AdicionarQuebraDeRegra($"Não foi possível obter os metadados do {acompanhamento.TipoAcompanhamentoValorID.Descricao()}!");
                return execucaoFiscal;
            }

            if (!tipos.Where(t => t.EhObrigatorio).All(x => acompanhamento.Itens.Any(i => i.ExecucaoFiscalAcompanhamentoTipoID == x.ExecucaoFiscalAcompanhamentoTipoID)))
            {
                execucaoFiscal.AdicionarQuebraDeRegra("Informe todos os campos obrigatórios!");
                return execucaoFiscal;
            }

            var novoAcompanhamento = new DividaAtivaExecucaoFiscalAcompanhamento(acompanhamento.TipoAcompanhamentoValorID, usuarioLogado.UsuarioID);
            foreach (var item in acompanhamento.Itens.Where(x => x.TemValorPreenchido()))
            {
                item.Tipo = tipos.FirstOrDefault(x => x.ExecucaoFiscalAcompanhamentoTipoID == item.ExecucaoFiscalAcompanhamentoTipoID);
                novoAcompanhamento.AdicionarItem(item, usuarioLogado.UsuarioID);
            }

            execucaoFiscal.AdicionarAcompanhamento(novoAcompanhamento);
            if (!execucaoFiscal.EhValido) return execucaoFiscal;

            if (_repository.Atualizar(execucaoFiscal))
                execucaoFiscal.AdicionarMensagem("Acompanhamento informado com sucesso!", ETipoMensagem.SUCESSO);
            else
                execucaoFiscal.AdicionarQuebraDeRegra("Não foi possível informar o Acompanhamento da Execução Fiscal!");

            return execucaoFiscal;
        }

        public DividaAtivaCobrancaExecucaoFiscal CancelarAcompanhamento(DividaAtivaExecucaoFiscalAcompanhamento acompanhamento, UsuarioLogado usuarioLogado)
        {
            var execucaoFiscal = ObterPorID(acompanhamento.DividaAtivaCobrancaExecucaoFiscalID);
            if (!execucaoFiscal.EhValido) return execucaoFiscal;

            execucaoFiscal.CancelarAcompanhamento(acompanhamento.DividaAtivaExecucaoFiscalAcompanhamentoID, acompanhamento.Justificativa, usuarioLogado.UsuarioID);
            if (!execucaoFiscal.EhValido) return execucaoFiscal;

            if (_repository.Atualizar(execucaoFiscal))
                execucaoFiscal.AdicionarMensagem("Acompanhamento cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
                execucaoFiscal.AdicionarQuebraDeRegra("Não foi possível cancelar o Acompanhamento da Execução Fiscal!");

            return execucaoFiscal;
        }
    }
}