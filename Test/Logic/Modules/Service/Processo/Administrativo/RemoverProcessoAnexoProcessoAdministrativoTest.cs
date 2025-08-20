namespace Test.Logic.Modules.Service.Processo.Administrativo
{
    using Builders.Administracao;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class AnexarProcessoAdministrativoTest
    {

        [Test]
        public void Ao_Remover_Um_Processo_Anexo_E_Informar_Um_ProcessoAdministrativoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Anexar_Processo_Retornar_Quebra_De_Regra()
        {

            var processo = service.RemoverProcessoAnexo(0,0, string.Empty, usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Remover_Um_Processo_Anexo_E_O_Mesmo_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var retornoProcesso = ProcessoAdministrativoValidoRemover();
            retornoProcesso.SituacaoValorID = ESituacaoProcessoAdministrativo.INTERROMPIDO;

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = service.RemoverProcessoAnexo(1, 2, "20186333333333", usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Remover_Um_Processo_Anexo_E_O_Processo_Não_Foi_Recebido_Retornar_Quebra_De_Regra()
        {

            var retornoProcesso = ProcessoAdministrativoValidoRemover();
            retornoProcesso.UsuarioRecebimentoAtualID = null;

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = service.RemoverProcessoAnexo(1, 2, "20186333333333", usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Remover_Um_Processo_Anexo_Em_Um_Processo_Cujo_Usuario_Não_Pertence_A_Area_Atual_Do_Processo_Retornar_Quebra_De_Regra()
        {

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();

            var retornoProcesso = ProcessoAdministrativoValidoRemover();
            retornoProcesso.AreaAtual = areaAtual;
            retornoProcesso.AreaAtualID =areaAtual.AreaID;


            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = service.RemoverProcessoAnexo(1, 2, "20186333333333", usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Remover_Um_Processo_Anexo_Em_Um_Processo_E_Restrito_E_O_Usuario_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
        {

            var retornoProcesso = ProcessoAdministrativoValidoRemover();
            retornoProcesso.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = service.RemoverProcessoAnexo(1, 2, "20186333333333", usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Remover_Um_Processo_Anexo_Em_Um_Processo_E_ProcessoAnexoID_Nao_Estiver_Anexo_Ao_Processo_Retornar_Quebra_De_Regra()
        {

            var retornoProcesso = ProcessoAdministrativoValidoRemover();

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = service.RemoverProcessoAnexo(1, 3, "20186333333333", usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Remover_Um_Processo_Anexo_Em_Um_Processo_E_O_Processo_Anexado_Nao_Esta_Com_A_Situacao_Anexado_Retornar_Quebra_De_Regra()
        {
            var retornoProcesso = ProcessoAdministrativoValidoRemover();
            retornoProcesso.ProcessosAnexos.First().SituacaoValorID = ESituacaoProcessoAdministrativo.ATIVO;

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = service.RemoverProcessoAnexo(1, 2, "20186333333333", usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Remover_Um_Processo_Anexo_Em_Um_Processo_E_O_Processo_Anexado_Não_Foi_Recebido_Retornar_Quebra_De_Regra()
        {
            var retornoProcesso = ProcessoAdministrativoValidoRemover();
            retornoProcesso.ProcessosAnexos.First().UsuarioRecebimentoAtualID = null;

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = service.RemoverProcessoAnexo(1, 2, "20186333333333", usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Remover_Processo_Anexo_Em_Um_Processo_E_O_Processo_Anexado_Cujo_A_Area_Atual_Não_E_Do_Usuario_Logado_Retornar_Quebra_De_Regra()
        {

            var areaAtualAnexado = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoValidoRemover();
            retornoProcesso.ProcessosAnexos.First().AreaAtual = areaAtualAnexado;
            retornoProcesso.ProcessosAnexos.First().AreaAtualID = areaAtualAnexado.AreaID;

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = service.RemoverProcessoAnexo(1, 2, "20186333333333", usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());


        }

        [Test]
        public void Ao_Remover_Processo_Anexo_Em_Um_Processo_E_O_Processo_Anexado_E_Restrito_E_O_Usuario_Não_Esta_No_Nivel_De_Acesso_Retornar_Quebra_De_Regra()
        {

            var areaAtualAnexado = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(2)
                .ComDescricao("Teste")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoValidoRemover();
            retornoProcesso.ProcessosAnexos.First().NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
           

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);

            var processo = service.RemoverProcessoAnexo(1, 2, "20186333333333", usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Remover_Processo_Anexo_Em_Um_Processo_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAdministrativoValidoRemover());

            var processo = service.RemoverProcessoAnexo(1, 2, "20186333333333", usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Remover_Processo_Anexo_Em_Um_Processo_O_Os_Documentos_Que_foram_Anexados_Devem_Ser_Excluidos()
        {

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAdministrativoValidoRemover());

            var processoAnexadoID = 2;

            var processo = service.RemoverProcessoAnexo(1, processoAnexadoID, "20186333333333", usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());

            Assert.True(processo.Documentos.Where(x=>x.ProcessoAdministrativoOrigemID == processoAnexadoID).All(t=>t.SituacaoValorID == ESituacaoProcessoAdmDocumento.EXCLUÍDO));

        }

        [Test]
        public void Ao_Remover_Processo_Anexo_Em_Um_Processo_O_Processo_Anexado_Dever_Ser_Removido_Da_Colecao_ProcessosAnexos()
        {

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAdministrativoValidoRemover());

            var processoAnexadoID = 2;

            var processo = service.RemoverProcessoAnexo(1, processoAnexadoID, "20186333333333", usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());

            Assert.False(processo.ProcessosAnexos.First(x => x.ProcessoAdministrativoID == processoAnexadoID).ProcessoAdministrativoAnexadoID.HasValue);

        }

        [Test]
        public void Ao_Remover_Processo_Anexo_Em_Um_Processo_O_Processo_Anexado_Deve_Ficar_Com_A_Situacao_Ativo()
        {

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAdministrativoValidoRemover());

            var processoAnexadoID = 2;

            var processo = service.RemoverProcessoAnexo(1, processoAnexadoID, "20186333333333", usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());

            Assert.AreEqual(ESituacaoProcessoAdministrativo.ATIVO, processo.ProcessosAnexos.First(x => x.ProcessoAdministrativoID == processoAnexadoID).SituacaoValorID);

        }

        [Test]
        public void Ao_Remover_Processo_Anexo_Em_Um_Processo_O_Processo_Anexado_Deve_Possuir_Um_Historico_Com_A_Acao_Situacao_Ativo()
        {

            processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProcessoAdministrativoValidoRemover());

            var processoAnexadoID = 2;

            var processo = service.RemoverProcessoAnexo(1, processoAnexadoID, "20186333333333", usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());

            Assert.AreEqual(ESituacaoProcessoAdministrativo.ATIVO, processo.ProcessosAnexos.First(x => x.ProcessoAdministrativoID == processoAnexadoID).SituacaoValorID);
            Assert.AreEqual(EAcaoProcessoAdministrativo.Anexo_Removido, processo.ProcessosAnexos.First(x => x.ProcessoAdministrativoID == processoAnexadoID).Historicos.Last().AcaoValorID);
            Assert.AreEqual(ESituacaoProcessoAdministrativo.ATIVO, processo.ProcessosAnexos.First(x => x.ProcessoAdministrativoID == processoAnexadoID).Historicos.Last().SituacaoValorID);
            Assert.AreEqual(processo.NumeroProtocolo, processo.ProcessosAnexos.First(x => x.ProcessoAdministrativoID == processoAnexadoID).Historicos.Last().Descricao);
        }



        private ProcessoAdministrativo ProcessoAdministrativoValidoRemover()
        {
            int processoID = 1;

            var areaAtual = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Teste")
                .Criar();

            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(1)
                .ComPessoaID(1)
                .ComCpfCnpj("89456158900")
                .ComNome("Interessado")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var interessado2 = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(2)
                .ComPessoaID(1)
                .ComCpfCnpj("45773816059")
                .ComNome("Interessado 2")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

          var processo = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(processoID)
                .ComAreaOrigemID(65)
                .ComDataCadastro(DateTime.Now.AddHours(-1))
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("201865656565")
                .ComAreaAtual(areaAtual)
                .AdicionarDocumento(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                    .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                    .ComTitulo("TESTE")
                    .ComProcessoAdministrativoID(processoID)
                    .ComProcessoAdministrativoOrigemID(2)
                    .ComTexto("Teste teste teste")
                    .Criar())
                .ComUsuarioRecebimentoAtualID(5)
                .AdicionarInteressado(interessado)
                .AdicionarInteressado(interessado2)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .AdicionarProcessoAnexo(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                    .ComProcessoAdministrativoID(2)
                    .ComProcessoAdministrativoAnexadoID(processoID)
                    .ComAreaOrigemID(65)
                    .ComDataCadastro(DateTime.Now)
                    .ComSituacao(ESituacaoProcessoAdministrativo.ANEXADO)
                    .ComNumeroProtocolo("20186333333333")
                    .ComUsuarioRecebimentoAtualID(8)
                    .ComAreaAtual(areaAtual)
                    .AdicionarInteressado(interessado)
                    .AdicionarInteressado(interessado2)
                    .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                    .AdicionarDocumento(ProcessoAdmDocumentoBuilder.CriarUmNovoProcessoAdmDocumento()
                        .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                        .ComTitulo("TESTE")
                        .ComProcessoAdministrativoID(2)
                        .ComTexto("Teste teste teste")
                        .Criar())
                    .Criar())
                .Criar();


          processo.ProcessosAnexos.First().ProcessoAdministrativoAnexado = processo;

          return processo;
        }
    }
}
