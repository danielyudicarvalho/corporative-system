namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Informar_Pagamento_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Seja_Autorizada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO;

            solicitacao.InformarPagamento(Now,AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Pagamento_Em_Que_O_Processo_Administrativo_Da_Solicitação_De_Diária_Não_Esteja_No_Setor_Financeiro_Contábil_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();
            solicitacao.ProcessoAdministrativo.AreaAtualID = (int)EArea.DEPARTAMENTO_ADMINISTRATIVO;

            solicitacao.InformarPagamento(Now, AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Pagamento_Em_Que_O_Anexo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();

            solicitacao.InformarPagamento(Now,null, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Pagamento_Em_Que_O_Sumário_Anexo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();
            var anexo = AnexoPagamento();
            anexo.SumarioAnexo = null;

            solicitacao.InformarPagamento(Now, anexo, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Informar_Pagamento_Da_Solicitação_De_Diária_Deve_E_Informar_Uma_Data_De_Pagamento_Invalida_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();

            solicitacao.InformarPagamento(MinValue, AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());            
        }


        [Test]
        public void Dado_Informar_Pagamento_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Anexo_Ativo_Do_Tipo_Pagamento()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();

            solicitacao.InformarPagamento(Now, AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnexoSolicitacaoDiaria.Pagamento, solicitacao.AnexosAtivos.Last().TipoAnexoValorID);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Prestação_De_Contas()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();

            solicitacao.InformarPagamento(Now, AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_A_Data_De_Pagamento_Da_Solicitação_De_Diária_Deve_Estar_Preenchida_E_Deve_Ser_Válida()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();

            solicitacao.InformarPagamento(Now, AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DataPagamento.HasValue);
            Assert.AreEqual(Today, solicitacao.DataPagamento.Value.Date);
        }

        [Test]
        public void Dado_Informar_Pagamento_Realizado_Os_Campos_De_Atualização_Da_Solicitação_De_Diária_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();

            solicitacao.InformarPagamento(Now, AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Ao_Informar_Pagamento_Da_Solicitação_De_Diária_A_Data_De_Pagamento_Deve_Ser_Igual_A_Informada()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();

            var data = Today.AddDays(-5);

            solicitacao.InformarPagamento(data, AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(data, solicitacao.DataPagamento);
        }


        [Test]
        public void Dado_Informar_Pagamento_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Válido()
        {
            var solicitacao = DiariaSolicitacaoValidaParaInformarPagamento();

            solicitacao.InformarPagamento(Now, AnexoPagamento(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS));
        }

        private DiariaSolicitacao DiariaSolicitacaoValidaParaInformarPagamento()
        {
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            var usuarioCadastro = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física")
                .ComPessoaID(_usuarioLogado.PessoaID)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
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
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AUTORIZADA)
                .ComPessoaFisica(pessoaFisica)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComProtocolo(protocolo)
                .ComUsuarioCadastro(usuarioCadastro)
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