namespace Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito
{
    using System;
    using Architecture;
    using Entities.Autenticacao;
    using Entities.RecuperacaoCredito;
    public interface IGerarBoletoResidualRecuperacaoCreditoService : IBaseService<RecuperacaoCredito>
    {
        RecuperacaoCredito GerarBoletoResidual(int recuperacaoCreditoID, UsuarioLogado usuarioLogado);
        RecuperacaoCredito Gerar2ViaBoletoResidual(int recuperacaoCreditoID,DateTime  dataVencimento, UsuarioLogado usuarioLogado);
    }
}