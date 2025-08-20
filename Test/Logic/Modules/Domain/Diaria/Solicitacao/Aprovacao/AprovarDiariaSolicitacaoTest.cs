namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Cadastro;
    using Builders.Diaria.AlcadaAprovacao;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Em_Que_A_Situação_Não_Esteja_Aguardando_Aprovação_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.CANCELADA;

            solicitacao.Aprovar(_usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Em_Que_A_Alçada_De_Aprovação_Não_Possua_Aprovador_Ativo_Para_A_Ordem_Atual_Da_Solicitação_De_Diária_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
            solicitacao.OrdemAprovadorAtual = solicitacao.AlcadaAprovacao.AprovadoresAtivos.First().Ordem + 10;

            solicitacao.Aprovar(_usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Em_Que_O_Usuário_Logado_Não_Possua_Cargo_E_Área_Para_A_Aprovação_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
            solicitacao.AlcadaAprovacao.AprovadoresAtivos.First().AreaID++;
            solicitacao.AlcadaAprovacao.AprovadoresAtivos.First().CargoID++;

            solicitacao.Aprovar(_usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Aprovação_Válida()
        {
            var solicitacao = DiariaSolicitacaoValidaParaAprovacao();

            solicitacao.Aprovar(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Aprovacoes.Any(a => a.SituacaoDecisaoValorID == ESituacaoDiariaSolicitacaoAprovacao.DEFERIDA
                && a.DataDecisao.Date == Today && a.UsuarioDecisaoID == _usuarioLogado.UsuarioID));
        }

        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var solicitacao = DiariaSolicitacaoValidaParaAprovacao();

            solicitacao.Aprovar(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Em_Que_A_Alçada_De_Aprovação_Possua_Mais_Aprovadores_Pendentes_De_Aprovação_A_Situação_Da_Solicitação_De_Diária_Não_Deve_Sofrer_Alteração()
        {
            var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComOrdem(solicitacao.AlcadaAprovacao.AprovadoresAtivos.Min(a => a.Ordem) + 1)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                .Criar();
            solicitacao.AlcadaAprovacao.Aprovadores.Add(aprovador);
            var situacao = solicitacao.SituacaoValorID;

            solicitacao.Aprovar(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(situacao, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Em_Que_A_Alçada_De_Aprovação_Possua_Mais_Aprovadores_Pendentes_De_Aprovação_A_Ordem_Atual_De_Aprovação_Deve_Ser_A_Próxima_Ordem_Da_Alçada_De_Aprovação()
        {
            var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComOrdem(solicitacao.AlcadaAprovacao.AprovadoresAtivos.Min(a => a.Ordem) + 1)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                .Criar();
            solicitacao.AlcadaAprovacao.Aprovadores.Add(aprovador);

            solicitacao.Aprovar(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(aprovador.Ordem, solicitacao.OrdemAprovadorAtual);
        }

        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Em_Que_Não_Possua_Meio_De_Transporte_Aéreo_E_Ônibus_E_A_Alçada_De_Aprovação_Não_Possua_Mais_Aprovadores_Pendentes_De_Aprovação_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Disponibilidade_Orçamentária()
        {
            var solicitacao = DiariaSolicitacaoValidaParaAprovacao();

            solicitacao.Aprovar(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA, solicitacao.SituacaoValorID);
        }

        //[Test]
        //public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Em_Que_Possua_Meio_De_Transporte_Aéreo_E_A_Alçada_De_Aprovação_Não_Possua_Mais_Aprovadores_Pendentes_De_Aprovação_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Cotação()
        //{
        //    var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
        //    solicitacao.RoteirosAtivos.First().MeioTransporteValorID = EMeioTransporte.Aéreo;

        //    solicitacao.Aprovar(_usuarioLogado);

        //    Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        //    Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_COTAÇÃO, solicitacao.SituacaoValorID);
        //}

        //[Test]
        //public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Em_Que_Possua_Meio_De_Transporte_Ônibus_E_A_Alçada_De_Aprovação_Não_Possua_Mais_Aprovadores_Pendentes_De_Aprovação_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Cotação()
        //{
        //    var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
        //    solicitacao.RoteirosAtivos.First().MeioTransporteValorID = EMeioTransporte.Ônibus;

        //    solicitacao.Aprovar(_usuarioLogado);

        //    Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        //    Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_COTAÇÃO, solicitacao.SituacaoValorID);
        //}

        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Em_Que_Não_Possua_Meio_De_Transporte_Aéreo_E_Ônibus_E_A_Alçada_De_Aprovação_Não_Possua_Mais_Aprovadores_Pendentes_De_Aprovação_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = DiariaSolicitacaoValidaParaAprovacao();

            solicitacao.Aprovar(_usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA));
        }

        //[Test]
        //public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Em_Que_Possua_Meio_De_Transporte_Aéreo_E_A_Alçada_De_Aprovação_Não_Possua_Mais_Aprovadores_Pendentes_De_Aprovação_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        //{
        //    var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
        //    solicitacao.RoteirosAtivos.First().MeioTransporteValorID = EMeioTransporte.Aéreo;

        //    solicitacao.Aprovar(_usuarioLogado);

        //    Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        //    Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_COTAÇÃO));
        //}

        //[Test]
        //public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Em_Que_Possua_Meio_De_Transporte_Ônibus_E_A_Alçada_De_Aprovação_Não_Possua_Mais_Aprovadores_Pendentes_De_Aprovação_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        //{
        //    var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
        //    solicitacao.RoteirosAtivos.First().MeioTransporteValorID = EMeioTransporte.Ônibus;

        //    solicitacao.Aprovar(_usuarioLogado);

        //    Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        //    Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_COTAÇÃO));
        //}

        private DiariaSolicitacao DiariaSolicitacaoValidaParaAprovacao()
        {
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .Criar();
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComDiariaAlcadaAprovacaoAprovadorID(1)
                .ComOrdem(1)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                .ComCargoID(_usuarioLogado.PessoaAreas.Last().CargoID ?? 0)
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .Criar();
            var alcadaAprovacao = DiariaAlcadaAprovacaoBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComDiariaAlcadaAprovacaoID(1)
                .AdicionarAprovador(aprovador)
                .Criar();
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO)
                .AdicionarRoteiro(roteiroIda)
                .ComProtocolo(protocolo)
                .ComOrdemAprovadorAtual(aprovador.Ordem)
                .ComAlcadaAprovacao(alcadaAprovacao)
                .Criar();
        }
    }
}