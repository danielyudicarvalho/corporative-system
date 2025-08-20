namespace Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.TermoConfissao
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Financeiro;
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    public interface IGerarTituloDividaAtivaTermoConfissaoService : IBaseService<Titulo>
    {
        Titulo Gerar(decimal valorInicial, int quantidadeDeParcelas, DateTime dataVencimentoPrimeiraParcela, EFaseDividaAtiva faseValorID, ETipoProcessoDividaAtiva tipoProcessoValorID, Pessoa pessoa, UsuarioLogado usuarioLogado);
        decimal CalcularValorDescontoRecuperacaoDeCreditoPorPercentual(decimal valor, EPercentualDescontoRecuperacaoCredito percentual);
        decimal ObterPorcentagemDescontoPorParcela(int quantidadeParcela);
        Titulo GerarRecuperacaoCredito(List<DividaAtivaMemoriaCalculo> memorias,DateTime dataVencimentoPrimeiraParcela, int quantidadeDeParcelas, EFaseDividaAtiva faseValorID, ETipoProcessoDividaAtiva tipoProcessoValorID, Pessoa pessoa, UsuarioLogado usuarioLogado);
        CriterioCobranca ObterEValidarCriterioPorFaseTipoProcessoETipoPessoa(EFaseDividaAtiva faseValorID, ETipoProcessoDividaAtiva tipoProcessoValorID, ETipoPessoa tipoPessoa);
    }
}