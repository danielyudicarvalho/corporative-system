namespace Domain.Logic.Services.DividaAtiva.Administrativa.Fisica
{
    using Commons.Util;
    using ConstantTypes.DividaAtiva;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using System;

    public partial class DividaAtivaAdmFisicaService
    {
        public DividaAtiva ObterParaInformarDadosDosPasso6(int dividaAtivaID)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSePreencheuDadosInformacaoProcessoESeProcessoEstaComoPreCadastro();
            return dividaAtiva;
        }

        public DividaAtiva SalvarDadosPasso6(int dividaAtivaID, DateTime? dataEnvioProtesto, DateTime? dataProtesto, int? cartorioID, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterParaInformarDadosDosPasso6(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            if (dataEnvioProtesto.HasValue || dataProtesto.HasValue)
            {
                dividaAtiva.VerificaSePreencheuDadosInformacaoCDA();
                if (!dividaAtiva.EhValido) return dividaAtiva;

                var certidaoDividaAtiva = dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.CDA).CertidaoDividaAtiva;
                certidaoDividaAtiva.DataEnvioProtesto = dataEnvioProtesto;
                certidaoDividaAtiva.DataProtesto = dataProtesto;
                certidaoDividaAtiva.CartorioID = cartorioID;
                certidaoDividaAtiva.EstadoValidoProtesto();
                if (!certidaoDividaAtiva.EhValido)
                {
                    dividaAtiva.EhValido = false;
                    dividaAtiva.AdicionarMensagens(certidaoDividaAtiva.ObterMensagens());
                    return dividaAtiva;
                }

                dividaAtiva.VerificaSePreencheuDadosInformacaoCDA();
                if (!dividaAtiva.EhValido) return dividaAtiva;
            }

            dividaAtiva.AtualizarInformacaoProtesto(dataEnvioProtesto, dataProtesto, cartorioID, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.EhValido = _repository.Atualizar(dividaAtiva);
            dividaAtiva.AdicionarMensagem(dividaAtiva.EhValido ? "Informações do Protesto salvas com sucesso!" : "Não foi possível salvar as informações do Protesto!", dividaAtiva.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return dividaAtiva;
        }
    }
}