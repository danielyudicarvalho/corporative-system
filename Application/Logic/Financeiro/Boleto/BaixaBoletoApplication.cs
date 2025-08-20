namespace Application.Logic.Financeiro.Boleto
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB;
    using global::AutoMapper;
    using System;
    using System.Collections.Generic;
    using ViewModel.Financeiro;
    using ViewModel.Financeiro.Boleto.BancoBrasil;

    public partial class BoletoApplication
    {
        public void BaixarBoletoPorArquivoRetorno(Action<int, int, int, string, Boleto> atualizacaoProcessamento, List<ArquivoRetornoCaixaViewModel> arquivos, UsuarioLogado usuarioLogado)
        {
            _baixarBoletoPorRetornoBancarioService.BaixarBoletoPorArquivoRetorno(atualizacaoProcessamento, Mapper.Map<List<ArquivoRetornoCaixa>>(arquivos), usuarioLogado);
        }

        public void BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(ConsultaBoletoAgendadoOuLiquidadoDetalheViewModel boletoLista, RetornoBoletoDetalheBB boletoDetalhe, UsuarioLogado usuarioLogado)
        {
            Entidade = _baixarBoletoPorRetornoBancarioService.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(boletoLista.NumeroBoletoBB, new BoletoBancoBrasilDetalhe(boletoDetalhe, boletoLista.BoletoBancoBrasilListaID), usuarioLogado);
        }

        public void BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(string nossoNumero, RetornoBoletoDetalheBB boletoDetalhe, UsuarioLogado usuarioLogado)
        {
            Entidade = _baixarBoletoPorRetornoBancarioService.BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(nossoNumero, new BoletoBancoBrasilDetalhe(boletoDetalhe, null), usuarioLogado);
        }
    }
}