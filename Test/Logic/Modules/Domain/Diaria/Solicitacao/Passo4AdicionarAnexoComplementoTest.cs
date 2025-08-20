namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Adicionar_Anexo_Complemento_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO;

            solicitacao.AdicionarAnexoComplemento(AnexoComplemento(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Anexo_Complemento_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Anexo_Do_Passo_4_Pendente()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.AdicionarAnexoComplemento(AnexoComplemento(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Anexos.Any(a => a.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Anexo && !a.Cancelado && a.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.PENDENTE));
        }

        private Anexo AnexoComplemento()
        {
            return AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo("Anexo.pdf")
                .ComSumarioAnexo(new SumarioAnexo { ArquivoID = Guid.NewGuid(), SumarioAnexoID = 1 })
                .Criar();
        }
    }
}