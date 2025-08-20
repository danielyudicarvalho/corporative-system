namespace Domain.Logic.Services.DividaAtiva.Administrativa.Fisica
{
    using Commons.Util;
    using ConstantTypes.DividaAtiva;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;

    public partial class DividaAtivaAdmFisicaService
    {
        public DividaAtiva ObterParaInformarPagamento(int dividaAtivaID)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSePreencheuDadosInformacaoProcessoESeProcessoEstaComoPreCadastro();
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSePodeInformarPagamento();
            return dividaAtiva;
        }

        public DividaAtiva InformarPagamento(int dividaAtivaID, bool estaEmPagamento, string nossoNumero, ETipoCobrancaDividaAtiva tipoCobranca, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterParaInformarPagamento(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            if (estaEmPagamento)
            {
                var titulo = _tituloFinanceiroRepository.ObterPorNossoNumeroDeBoleto(nossoNumero);
                if (titulo == null)
                {
                    dividaAtiva.AdicionarQuebraDeRegra("Boleto não encontrado!");
                    return dividaAtiva;
                }

                dividaAtiva.InformarPagamento(tipoCobranca, titulo, usuarioLogado.UsuarioID);
            }
            else
                dividaAtiva.CancelarPagamentoFisico(usuarioLogado.UsuarioID);

            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.EhValido = _repository.Atualizar(dividaAtiva);
            dividaAtiva.AdicionarMensagem(dividaAtiva.EhValido ? "Pagamento informado com sucesso!" : "Não foi possível informar o pagamento!", dividaAtiva.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return dividaAtiva;
        }
    }
}