namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Diaria.Solicitacao;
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
        public void Dado_Marcar_Anexo_Complemento_Para_Ser_Cancelado_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO;
            var anexo = DiariaSolicitacaoAnexoBuilder
                .CriarUmaNovaDiariaSolicitacaoAnexo()
                .ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO)
                .ComSumarioAnexo(new SumarioAnexo { ArquivoID = Guid.NewGuid() })
                .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Anexo)
                .Criar();
            solicitacao.Anexos.Add(anexo);

            solicitacao.MarcarAnexoParaSerCancelado(anexo.SumarioAnexo.ArquivoID, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Anexo_Complemento_Para_Ser_Cancelado_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Anexo_Do_Passo_4_Ativo_Marcado_Para_Ser_Cancelado()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var anexo = DiariaSolicitacaoAnexoBuilder
                .CriarUmaNovaDiariaSolicitacaoAnexo()
                .ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO)
                .ComSumarioAnexo(new SumarioAnexo { ArquivoID = Guid.NewGuid() })
                .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Anexo)
                .Criar();
            solicitacao.Anexos.Add(anexo);

            solicitacao.MarcarAnexoParaSerCancelado(anexo.SumarioAnexo.ArquivoID, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Anexos.Any(a => a.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Anexo && a.Cancelado && a.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO));
        }
    }
}