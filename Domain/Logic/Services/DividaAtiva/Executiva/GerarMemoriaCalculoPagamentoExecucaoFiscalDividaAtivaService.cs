namespace Domain.Logic.Services.DividaAtiva.Executiva
{
    using Entities.Autenticacao;
    using Entities.DividaAtiva.Executiva;
    using System.Linq;
    using static System.DateTime;

    public partial class DividaAtivaCobrancaExecucaoFiscalService
    {
        public DividaAtivaCobrancaExecucaoFiscal ObterParaGerarMemoriaCalculoPagamento(int dividaAtivaCobrancaExecucaoFiscalID, UsuarioLogado usuarioLogado)
        {
            var execucaoFiscal = ObterPorID(dividaAtivaCobrancaExecucaoFiscalID);
            if (!execucaoFiscal.EhValido) return execucaoFiscal;

            execucaoFiscal.VerificaSePodeGerarMemoriaCalculoPagamento();
            if (!execucaoFiscal.EhValido) return execucaoFiscal;

            var execucaoFiscalMemoriaPagamento = dividaAtivaMemoriaCalculoService.GerarMemoriaCalculoParaPagamentoExecucaoFiscal(execucaoFiscal, null, usuarioLogado);
            if (execucaoFiscalMemoriaPagamento.EhValido)
            {
                if (execucaoFiscal.UltimaMemoriaCalculoPagamento != null && execucaoFiscal.UltimaMemoriaCalculoPagamento.ItensDeDesconto.Any())
                {
                    var itens = execucaoFiscal.UltimaMemoriaCalculoPagamento.ItensDeDesconto.ToList();
                    itens.AddRange(execucaoFiscalMemoriaPagamento.Itens.ToList());

                    execucaoFiscalMemoriaPagamento.Itens = itens;
                }

                execucaoFiscal.UltimaMemoriaCalculoPagamento = execucaoFiscalMemoriaPagamento;
                return execucaoFiscal;
            }

            execucaoFiscal.AdicionarQuebrasDeRegra(execucaoFiscalMemoriaPagamento.ObterMensagens());
            return execucaoFiscal;
        }

        public DividaAtivaCobrancaExecucaoFiscal GerarMemoriaCalculoPagamento(DividaAtivaCobrancaExecFiscMemoriaPag dividaAtivaCobrancaExecFiscMemoriaPag, UsuarioLogado usuarioLogado)
        {
            var execucaoFiscal = ObterPorID(dividaAtivaCobrancaExecFiscMemoriaPag.DividaAtivaCobrancaExecucaoFiscalID);
            if (!execucaoFiscal.EhValido) return execucaoFiscal;

            foreach (var desconto in dividaAtivaCobrancaExecFiscMemoriaPag.ItensDeDesconto)
            {
                desconto.Motivo = desconto.ProcessoMotivoID.HasValue ? processoMotivoRepository.ObterPorID(desconto.ProcessoMotivoID.Value) : null;
            }

            var memoriaCalculoPagamento = dividaAtivaMemoriaCalculoService.GerarMemoriaCalculoParaPagamentoExecucaoFiscal(execucaoFiscal, dividaAtivaCobrancaExecFiscMemoriaPag, usuarioLogado);
            if (!memoriaCalculoPagamento.EhValido)
            {
                execucaoFiscal.AdicionarQuebrasDeRegra(memoriaCalculoPagamento.ObterMensagens());
                return execucaoFiscal;
            }

            var tipoCriterioCobranca = execucaoFiscal.ObterTipoCriterioCobrancaHonorariosSucumbencia();
            var criterioHonorarioSucumbencia = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, Today.Year);

            execucaoFiscal.GerarMemoriaCalculoPagamento(memoriaCalculoPagamento, criterioHonorarioSucumbencia, usuarioLogado.UsuarioID);
            if (!execucaoFiscal.EhValido) return execucaoFiscal;

            if (_repository.Atualizar(execucaoFiscal))
                execucaoFiscal.AdicionarMensagemDeSucesso("Memória de cálculo gerado com sucesso!");
            else
                execucaoFiscal.AdicionarQuebraDeRegra("Não foi possível gerar a memória de cálculo!");

            return execucaoFiscal;
        }

        public DividaAtivaCobrancaExecucaoFiscal CancelarPagamento(int dividaAtivaCobrancaExecucaoFiscalID, UsuarioLogado usuarioLogado)
        {
            var execucaoFiscal = ObterPorID(dividaAtivaCobrancaExecucaoFiscalID);
            if (!execucaoFiscal.EhValido) return execucaoFiscal;

            execucaoFiscal.CancelarPagamento(usuarioLogado.UsuarioID);
            if (!execucaoFiscal.EhValido) return execucaoFiscal;

            if (_repository.Atualizar(execucaoFiscal))
                execucaoFiscal.AdicionarMensagemDeSucesso("Pagamento cancelado com sucesso!");
            else
                execucaoFiscal.AdicionarQuebraDeRegra("Não foi possível cancelar o pagamento!");

            return execucaoFiscal;
        }
    }
}