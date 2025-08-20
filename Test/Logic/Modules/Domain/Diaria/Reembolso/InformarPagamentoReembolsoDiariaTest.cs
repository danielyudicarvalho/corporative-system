namespace Test.Logic.Modules.Domain.Diaria.Reembolso
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Diaria.Reembolso;
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Reembolso;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public partial class DiariaReembolsoTest
    {
        [Test]
        public void Dado_Informar_Pagamento_Em_Que_A_Situação_Do_Reembolso_Não_Seja_Autorizada_Deve_Retornar_Quebra_De_Regra()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();
            reembolso.SituacaoValorID = ESituacaoDiariaReembolso.REJEITADO;

            reembolso.InformarPagamento(AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Pagamento_Em_Que_O_Processo_Administrativo_Da_Solicitação_De_Diária_Do_Reembolso_Não_Esteja_No_Setor_Financeiro_Contábil_Deve_Retornar_Quebra_De_Regra()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();
            reembolso.Solicitacao.ProcessoAdministrativo.AreaAtualID = (int)EArea.DEPARTAMENTO_ADMINISTRATIVO;

            reembolso.InformarPagamento(AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Pagamento_Em_Que_O_Anexo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();

            reembolso.InformarPagamento(null, _usuarioLogado.UsuarioID);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Pagamento_Em_Que_O_Sumário_Anexo_Pagamento_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();
            var anexo = AnexoPagamento();
            anexo.SumarioAnexo = null;

            reembolso.InformarPagamento(anexo, _usuarioLogado.UsuarioID);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_A_Situação_Do_Reembolso_Deve_Ser_Finalizado()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();

            reembolso.InformarPagamento(AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaReembolso.FINALIZADO, reembolso.SituacaoValorID);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_O_Usuário_Informou_Pagamento_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();

            reembolso.InformarPagamento(AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.UsuarioInformouPagamentoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reembolso.UsuarioInformouPagamentoID);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_A_Data_Informou_Pagamento_Deve_Estar_Preenchida_E_Deve_Ser_Valida()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();

            reembolso.InformarPagamento(AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.DataInformouPagamento.HasValue);
            Assert.AreEqual(Today, reembolso.DataInformouPagamento.Value.Date);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_Os_Campos_De_Atualização_Do_Reembolso_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();

            reembolso.InformarPagamento(AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.DataAtualizacao.HasValue);
            Assert.True(reembolso.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reembolso.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, reembolso.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_O_Reembolso_Deve_Possuir_Histórico_Válido()
        {
            var reembolso = DiariaReembolsoValidoParaInformarPagamento();

            reembolso.InformarPagamento(AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaReembolso.Pagamento_de_Reembolso_Realizado && h.SituacaoValorID == ESituacaoDiariaReembolso.FINALIZADO));
        }

        private DiariaReembolso DiariaReembolsoValidoParaInformarPagamento()
        {
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.SETOR_FINANCEIRO_E_CONTÁBIL)
                .ComDescricao(EArea.SETOR_FINANCEIRO_E_CONTÁBIL.Descricao())
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComProcessoAdministrativoID(10)
                .Criar();
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            return DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComSituacao(ESituacaoDiariaReembolso.AUTORIZADO)
                .ComSolicitacao(solicitacao)
                .ComProtocolo(protocolo)
                .Criar();
        }
        private Anexo AnexoPagamento()
        {
            return AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo("Anexo.pdf")
                .ComSumarioAnexo(new SumarioAnexo { SumarioAnexoID = 55 })
                .Criar();
        }
    }
}