namespace Domain.Logic.Services.DividaAtiva.TermoConfissao
{
    using ConstantTypes.Cadastro;
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Financeiro;
    using Entities.DividaAtiva;
    using Entities.DividaAtiva.TermoConfissao;
    using Entities.Financeiro.Boleto;
    using Entities.Poco.DividaAtiva;
    using System.Collections.Generic;
    using System.Linq;

    public partial class DividaAtivaTermoConfissaoService
    {
        private DividaAtivaTermoConfissao GerarTermoFisico(DividaAtivaTermoConfissao termoConfissao, GerarDividaAtivaTermoConfissaoPoco gerarTermoConfissaoPoco, Boleto boleto, Boleto boletoHonorarioSucumbencia, List<DividaAtiva> dividas, int usuarioID)
        {
            termoConfissao = EstadoValidoGerarTermoFisico(termoConfissao, gerarTermoConfissaoPoco, boleto, boletoHonorarioSucumbencia, dividas.First());
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao.GerarParcelasTermoFisico(boleto.ObterBoletosParcela(), usuarioID);
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao.ConfigurarCamposInsercaoTermoFisico(gerarTermoConfissaoPoco, dividas, usuarioID);
            if (!termoConfissao.EhValido) return termoConfissao;

            var pagamento = new DividaAtivaCobrancaPagamento(termoConfissao, termoConfissao.ParcelasAtivas.First().Boleto.Guias.First().Titulo, usuarioID);
            if (boletoHonorarioSucumbencia != null)
                pagamento.ConfiguraTituloFinanceiroHonorariosSucumbencia(boletoHonorarioSucumbencia.Guias.First().Titulo);

            if (dividas.Any(d => d.FaseValorID == EFaseDividaAtiva.Executiva))
            {
                termoConfissao.AdicionarPagamentoVinculandoNaUltimaCobrancaDaDividaAtiva(pagamento, dividas.First().DividaAtivaCobrancaValida.ExecucaoFiscal, usuarioID);
                if (!termoConfissao.EhValido) return termoConfissao;
            }
            else
            {
                termoConfissao.AdicionarPagamentoVinculandoNaUltimaCobrancaDaDividaAtiva(pagamento, dividas, usuarioID);
                if (!termoConfissao.EhValido) return termoConfissao;
            }

            termoConfissao.AdicionarHistoricoTermoConfissaoGeradoNasDividas(dividas, usuarioID);
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao.EstadoValido();
            return termoConfissao;
        }
        private DividaAtivaTermoConfissao EstadoValidoGerarTermoFisico(DividaAtivaTermoConfissao termoConfissao, GerarDividaAtivaTermoConfissaoPoco gerarTermoConfissaoPoco, Boleto boleto, Boleto boletoHonorarioSucumbencia, DividaAtiva dividaAtiva)
        {
            termoConfissao = VerificaSeExisteTermoAtivoPorNumeroProtocolo(termoConfissao, gerarTermoConfissaoPoco.NumeroProtocolo);
            if (!termoConfissao.EhValido) return termoConfissao;

            if (boleto == null)
            {
                termoConfissao.AdicionarQuebraDeRegra($"O boleto com o nosso número {gerarTermoConfissaoPoco.NossoNumero} não foi localizado!");
                return termoConfissao;
            }

            if (!boleto.GeradoManual)
            {
                termoConfissao.AdicionarQuebraDeRegra($"O boleto com o nosso número {gerarTermoConfissaoPoco.NossoNumero} não foi gerado manualmente!");
                return termoConfissao;
            }

            if (repository.ExisteTermoAtivoPorTitulo(boleto.Guias.First().TituloID))
            {
                termoConfissao.AdicionarQuebraDeRegra($"O boleto com o nosso número {gerarTermoConfissaoPoco.NossoNumero} já foi utilizado por outro Termo de Confissão!");
                return termoConfissao;
            }

            boleto.VerificaSeNaoEstaCanceladoOuSubstituido();
            boleto.VerificaSeEhDeParcelamento();
            boleto.VerificaSePertenceAoPagadorComOCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj);
            if (!boleto.EhValido)
            {
                termoConfissao.EhValido = false;
                termoConfissao.AdicionarMensagens(boleto.ObterMensagens());
                return termoConfissao;
            }

            ValidarBoletoHonorarioSucumbencia(boletoHonorarioSucumbencia, dividaAtiva.ObterInteressado().CpfCnpj, termoConfissao);
            if (!termoConfissao.EhValido) return termoConfissao;

            dividaAtiva.VerificaSeBoletoPodeSerVinculadoAoPagamentoDeDividaAtiva(boleto.Guias.First().Titulo);
            if (dividaAtiva.EhValido) return termoConfissao;

            termoConfissao.EhValido = false;
            termoConfissao.AdicionarMensagens(dividaAtiva.ObterMensagens());
            return termoConfissao;
        }
        private void ValidarBoletoHonorarioSucumbencia(Boleto boleto, string cpfCnpjInteressado, DividaAtivaTermoConfissao termoConfissao)
        {
            if (boleto == null) return;

            boleto.VerificaSePossuiTipoCriterio(boleto.PagadorPessoa.ObterTipoPessoa() == ETipoPessoa.FÍSICA
                ? ETipoCriterioCobranca.Honorários_de_Sucumbência_PF : ETipoCriterioCobranca.Honorários_de_Sucumbência_PJ);

            boleto.VerificaSePertenceAoPagadorComOCpfCnpj(cpfCnpjInteressado);
            if (boleto.EhValido) return;

            termoConfissao.AdicionarMensagens(boleto.ObterMensagens());
            termoConfissao.EhValido = false;
        }
        private DividaAtivaTermoConfissao VerificaSeExisteTermoAtivoPorNumeroProtocolo(DividaAtivaTermoConfissao termoConfissao, string numeroProtocolo)
        {
            if (!repository.ExisteTermoAtivoPorNumeroProtocolo(numeroProtocolo)) return termoConfissao;

            termoConfissao.AdicionarQuebraDeRegra($"O número {numeroProtocolo} do termo já foi utilizado!");
            return termoConfissao;
        }
    }
}