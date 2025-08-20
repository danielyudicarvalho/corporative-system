namespace Test.Logic.Modules.Service.Cadastro.Estrutura
{
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class InserirEstruturaBasicaTest
    {
        [Test]
        public void Ao_Cancelar_Estrutura_Basica_E_Nao_Encontrala_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var estrutura = service.Cancelar(1,   usuarioLogado);

            Assert.False(estrutura.EhValido,estrutura.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Estrutura_Basica_E_A_Mesma_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaFinalizarValida();
            estruturaBD.SituacaoValorID = ESituacaoEstruturaBasica.CANCELADA;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);

            var estrutura = service.Cancelar(1, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Estrutura_Basica_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EstruturaBasicaFinalizarValida());

            var estrutura = service.Cancelar(1,  usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Estrutura_Basica_Todas_Pessoas_Areas_Devem_Estar_Finalizadas()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EstruturaBasicaFinalizarValida());

            var estrutura = service.Cancelar(1, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
            Assert.True(estrutura.Integrantes.All(x=>x.PessoaArea.DataFinal.HasValue));
        }


        [Test]
        public void Ao_Cancelar_Estrutura_Basica_A_Situacao_Deve_Ser_Cancelada()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EstruturaBasicaFinalizarValida());

            var estrutura = service.Cancelar(1, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEstruturaBasica.CANCELADA,estrutura.SituacaoValorID);
        }

        [Test]
        public void Ao_Cancelar_Estrutura_Basica_A_Situacao_Dos_Integrantes_Deve_Ser_Finalizado_E_Usuario_E_Data_De_Atualizacao_Devem_Estar_Preenchidos()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EstruturaBasicaFinalizarValida());

            var estrutura = service.Cancelar(1, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, estrutura.UsuarioAtualizacaoID);
            
            Assert.True( estrutura.Integrantes.All(x=>x.SituacaoValorID == ESituacaoEstruturaBasicaPessoa.FINALIZADO
                                                  && x.DataAtualizacao.Value.Date == Today && x.UsuarioAtualizacaoID == usuarioLogado.UsuarioID));
            
        }


        [Test]
        public void Ao_Cancelar_Estrutura_Basica_A_Data_Final_E_Usuario_E_Data_De_Atualizacao_Devem_Estar_Preenchidos()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EstruturaBasicaFinalizarValida());

            var estrutura = service.Cancelar(1,  usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, estrutura.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, estrutura.DataAtualizacao.Value.Date);
            Assert.AreEqual(Today, estrutura.Integrantes.Last().PessoaArea.DataFinal.Value.Date);
            Assert.AreEqual(Today, estrutura.Integrantes.Last().PessoaArea.DataAtualizacao.Value.Date);
            Assert.AreEqual(usuarioLogado.UsuarioID, estrutura.Integrantes.Last().PessoaArea.UsuarioAtualizacaoID);
        }

    }
}
