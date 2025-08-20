namespace Test.Logic.Modules.Service.Processo.Atendimento
{
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using Test.Logic.Builders.Administracao;
    using Test.Logic.Builders.Atendimento.Processo;
    using Test.Logic.Builders.Atendimento.Solicitacao;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using global::Domain.Logic.Entities.Atendimento;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class ProcessoAtendimentoTest
    {

        [Test]
        public void Ao_Gerar_Um_Processo_Administrativo_Do_Processo_Do_Atendimento_E_Nao_Encontralo_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            var processo = service.GerarProcessoAdm(1,usuarioLogado);

            Assert.False(processo.EhValido,processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Processo_Administrativo_Do_Processo_Do_Atendimento_E_O_Mesmo_Ja_Foi_Gerado_Retornar_Quebra_De_Regra()
        {

            var processoBD = ProcessoParaGerarAdm();
            processoBD.ProcessoAdministrativoID = 1;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoBD);

            var processo = service.GerarProcessoAdm(1, usuarioLogado);


            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Processo_Administrativo_Do_Processo_Do_Atendimento_E_A_Siutacao_Do_Mesmo_Nao_For_Distribuido_Ou_Finalizado_Ou_Gerado_Retornar_Quebra_De_Regra()
        {

            var processoBD = ProcessoParaGerarAdm();
            processoBD.SituacaoValorID = ESituacaoProcessoAtendimento.CANCELADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoBD);

            var processo = service.GerarProcessoAdm(1, usuarioLogado);


            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Gerar_Um_Processo_Administrativo_Do_Processo_Do_Atendimento_E_Nao_For_Possivel_Gerar_O_Porocesso_ADM_Retornar_Quebra_De_Regra()
        {

            var processoBD = ProcessoParaGerarAdm();
           
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoBD);

            processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(),It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAdministrativo {EhValido = false});

            var processo = service.GerarProcessoAdm(1, usuarioLogado);


            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Processo_Administrativo_Do_Processo_Do_Atendimento_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var processoBD = ProcessoParaGerarAdm();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoBD);

            processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAdministrativo { ProcessoAdministrativoID =  1});

            var processo = service.GerarProcessoAdm(1, usuarioLogado);


            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Processo_Administrativo_Do_Processo_Do_Atendimento_O_Campo_ProcessoAdministrativoID_Deve_Estar_Preenchido()
        {
            var processoBD = ProcessoParaGerarAdm();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoBD);

            processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAdministrativo { ProcessoAdministrativoID = 1 });

            var processo = service.GerarProcessoAdm(1, usuarioLogado);


            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.True(processo.ProcessoAdministrativoID.HasValue);
        }

        [Test]
        public void Ao_Gerar_Um_Processo_Administrativo_Do_Processo_Do_Atendimento_A_Data_De_Atualizacao_Deve_Ser_A_Atual()
        {
            var processoBD = ProcessoParaGerarAdm();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoBD);

            processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAdministrativo { ProcessoAdministrativoID = 1 });

            var processo = service.GerarProcessoAdm(1, usuarioLogado);


            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(Today.Date, processo.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Ao_Gerar_Um_Processo_Administrativo_Do_Processo_Do_Atendimento_O_Usuario_De_Atualizacao_Deve_Ser_O_Logado()
        {
            var processoBD = ProcessoParaGerarAdm();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoBD);

            processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<Protocolo>(), It.IsAny<UsuarioLogado>()))
                .Returns(new ProcessoAdministrativo { ProcessoAdministrativoID = 1 });

            var processo = service.GerarProcessoAdm(1, usuarioLogado);


            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, processo.UsuarioAtualizacaoID);
        }


        private Processo ProcessoParaGerarAdm()
        {
            return ProcessoBuilder
                .CriarUmNovoProcesso()
                .ComSolicitacao(SolicitacaoBuilder
                    .CriarUmaNovaSolicitacao()
                    .ComProtocolo(ProtocoloBuilder.CriarUmNovoProtocolo()
                        .ComTipoProtocolo(ETipoProtocolo.Pessoa_Física)
                        .ComNumeroProtocolo($"{Today.Year}0000157")
                        .Criar())
                    .ComServico(ServicoBuilder.CriarUmNovoServico()
                        .ComSituacao(ESituacao.ATIVO)
                        .ComDescricao(EServicoPF.Registro.Descricao())
                        .ComServicoID(EServicoPF.Registro.ToInt32())
                        .ComAreaID(EArea.DEPARTAMENTO_DE_ATENDIMENTO_E_REGISTRO.ToInt32())
                        .Criar()
                    )
                    .ComPessoa(PessoaFisicaBuilder
                        .CriarUmaNovaPessoaFisica()
                        .ComPessoa(PessoaBuilder
                            .CriarUmaNovaPessoa()
                            .ComPessoaID(6)
                            .ComEmail("test@teste.com")
                            .ComNome("Nome")
                            .ComCpfCnpj("29819370655")
                            .Criar())
                        .Criar())
                    .Criar())
                .ComProcessoID(1)
                .ComSituacao(ESituacaoProcessoAtendimento.DISTRIBUÍDO)
                .Criar();
        }
    }
}
