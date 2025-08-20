namespace Domain.Logic.Services.DividaAtiva.Administrativa.Fisica
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;

    public partial class DividaAtivaAdmFisicaService
    {
        public DividaAtiva SalvarDadosPasso4(int dividaAtivaID, DividaAtivaCertidao certidaoDividaAtiva, decimal valor, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterParaInformarDadosDosPassosMaioresQue2(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva = VerificaSeNumeroCDAJaFoiUtilizado(dividaAtiva, certidaoDividaAtiva.Numero);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            if (certidaoDividaAtiva.NumeroOuDataEmissaoEstaoPreenchidos())
            {
                certidaoDividaAtiva.PreencherCamposInsercao(usuarioLogado.UsuarioID);
                certidaoDividaAtiva.EstadoValidoCDAFisica(dividaAtiva.DataRecebimento);
                if (!certidaoDividaAtiva.EhValido)
                {
                    dividaAtiva.EhValido = false;
                    dividaAtiva.AdicionarMensagens(certidaoDividaAtiva.ObterMensagens());
                    return dividaAtiva;
                }
            }

            dividaAtiva.CriaOuAtualizaCDAFisico(certidaoDividaAtiva, valor, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.EhValido = _repository.Atualizar(dividaAtiva);
            dividaAtiva.AdicionarMensagem(dividaAtiva.EhValido ? "Informações da CDA salvas com sucesso!" : "Não foi possível salvar as informações da CDA!", dividaAtiva.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return dividaAtiva;
        }

        private DividaAtiva VerificaSeNumeroCDAJaFoiUtilizado(DividaAtiva dividaAtiva, string numero)
        {
            if (string.IsNullOrWhiteSpace(numero)) return dividaAtiva;

            if (_repository.NumeroCDAJaFoiUtilizado(dividaAtiva.DividaAtivaID, numero))
                dividaAtiva.AdicionarQuebraDeRegra($"O Número da CDA {numero} já foi utilizado!");

            return dividaAtiva;
        }
    }
}