namespace Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Financeiro;
    using Entities.Financeiro.Boleto;
    using Entities.Financeiro.Boleto.BancoBrasil;
    using System;
    using System.Collections.Generic;

    public interface IBaixarBoletoPorRetornoBancarioService : IBaseService<Boleto>
    {
        void BaixarBoletoPorArquivoRetorno(Action<int, int, int, string, Boleto> atualizacaoProcessamento, List<ArquivoRetornoCaixa> arquivos, UsuarioLogado usuarioLogado);
        Boleto BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(string nossoNumero, BoletoBancoBrasilDetalhe boletoDetalhe, UsuarioLogado usuarioLogado);
    }
}