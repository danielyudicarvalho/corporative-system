namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Cadastro.Arquivo;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        private const string NomeDoBancoArquivoAtivo = "nomeDoBancoArquivoAtivo";

        [Test]
        public void Dado_Adicionar_Anexo_Complemento_Em_Que_O_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var solicitacao = _service.AdicionarAnexoComplemento(1, AnexoComplemento(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Anexo_Complemento_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Anexo_Do_Passo_4_Pendente()
        {
            var solicitacao = DiariaSolicitacaoPasso4Valida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);

            solicitacao = _service.AdicionarAnexoComplemento(solicitacao.DiariaSolicitacaoID, AnexoComplemento(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Anexos.Any(a => a.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Anexo && !a.Cancelado && a.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.PENDENTE));
        }

        [Test]
        public void Dado_Marcar_Anexo_Complemento_Para_Ser_Cancelado_Em_Que_O_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var solicitacao = _service.MarcarAnexoParaSerCancelado(1, Guid.Empty, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Anexo_Complemento_Para_Ser_Cancelado_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Anexo_Do_Passo_4_Ativo_Marcado_Para_Ser_Cancelado()
        {
            var solicitacao = DiariaSolicitacaoPasso4Valida();
            var anexo = DiariaSolicitacaoAnexoBuilder
                .CriarUmaNovaDiariaSolicitacaoAnexo()
                .ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO)
                .ComSumarioAnexo(new SumarioAnexo { ArquivoID = Guid.NewGuid() })
                .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Anexo)
                .Criar();
            solicitacao.Anexos.Add(anexo);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);

            solicitacao = _service.MarcarAnexoParaSerCancelado(solicitacao.DiariaSolicitacaoID, anexo.SumarioAnexo.ArquivoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Anexos.Any(a => a.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Anexo && a.Cancelado && a.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO));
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