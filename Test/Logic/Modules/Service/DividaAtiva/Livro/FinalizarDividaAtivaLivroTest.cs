namespace Test.Logic.Modules.Service.DividaAtiva.Livro
{
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Test.Logic.Builders.Administracao;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using Test.Logic.Builders.DividaAtiva;
    using Test.Logic.Builders.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaLivroTest
    {
        [Test]
        public void Ao_Finalizar_Um_Livro_E_Nao_Encontrar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            repository.Setup(x => x.ExisteTermoAguardandoAssinatura(It.IsAny<int>())).Returns(false);

            var livro = service.Finalizar(1, usuarioLogado);

            Assert.False(livro.EhValido, livro.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Finalizar_Livro_E_A_Situacao_Nao_For_Ativa_Retornar_Quebra_De_Regra()
        {
            var livroBD = LivroParaFinalizar();
            livroBD.SituacaoValorID = ESituacaoDividaAtivaLivro.FINALIZADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(livroBD);

            repository.Setup(x => x.ExisteTermoAguardandoAssinatura(It.IsAny<int>())).Returns(false);

            var livro = service.Finalizar(1, usuarioLogado);

            Assert.False(livro.EhValido, livro.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Finalizar_Livro_E_O_Processo_ADM_Nao_Estiver_Com_A_Situacao_Ativa_Retornar_Quebra_De_Regra()
        {
            var livroBD = LivroParaFinalizar();
            livroBD.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(livroBD);

            repository.Setup(x => x.ExisteTermoAguardandoAssinatura(It.IsAny<int>())).Returns(false);

            var livro = service.Finalizar(1, usuarioLogado);

            Assert.False(livro.EhValido, livro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Livro_E_O_Processo_ADM_Nao_Foi_Recebido_Retornar_Quebra_De_Regra()
        {
            var livroBD = LivroParaFinalizar();
            livroBD.ProcessoAdministrativo.UsuarioRecebimentoAtualID = null;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(livroBD);

            repository.Setup(x => x.ExisteTermoAguardandoAssinatura(It.IsAny<int>())).Returns(false);

            var livro = service.Finalizar(1, usuarioLogado);

            Assert.False(livro.EhValido, livro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Livro_E_O_Usuario_Logado_Nao_Pertencer_A_Area_Atual_Do_Processo_ADM_Retornar_Quebra_De_Regra()
        {
            var livroBD = LivroParaFinalizar();
            livroBD.ProcessoAdministrativo.AreaAtual.PessoasAreas.First().Pessoa.Usuarios.First().UsuarioID = 9999;

            repository.Setup(x => x.ExisteTermoAguardandoAssinatura(It.IsAny<int>())).Returns(false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(livroBD);

            var livro = service.Finalizar(1, usuarioLogado);

            Assert.False(livro.EhValido, livro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Finalizar_Livro_E_O_Mesmo_Possuir_Termo_De_Inscricao_Ativo_Aguardando_Assinatura_Retornar_Quebra_De_Regra()
        {
            var livroBD = LivroParaFinalizar();
            livroBD.Termos.Add(DividaAtivaTermoInscricaoBuilder
                .CriarNovoTermo()
                .ComProcessoAdmDocumento(ProcessoAdmDocumentoBuilder
                    .CriarUmNovoProcessoAdmDocumento()
                    .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                    .AdicionarControleAssinatura(ProcessoAdmControleAssinaturaBuilder
                        .CriarUmNovoProcessoAdmControleAssinatura()
                        .ComSituacaoValorID(ESituacao.ATIVO)
                        .ComUsuarioDeveAssinarID(68)
                        .Criar())
                    .Criar())
                .ComCobranca(DividaAtivaCobrancaBuilder
                    .CriarUmaNovaDividaAtivaCobranca()
                    .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                    .ComTipoCobranca(ETipoCobrancaDividaAtiva.Termo_de_Inscrição)
                    .Criar())
                .Criar());

            repository.Setup(x=>x.ExisteTermoAguardandoAssinatura(It.IsAny<int>())).Returns(true);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(livroBD);

            var livro = service.Finalizar(1, usuarioLogado);

            Assert.False(livro.EhValido, livro.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Finalizar_Livro_E_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var livroBD = LivroParaFinalizar();
           
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(livroBD);

            repository.Setup(x => x.ExisteTermoAguardandoAssinatura(It.IsAny<int>())).Returns(false);

            var livro = service.Finalizar(1, usuarioLogado);

            Assert.True(livro.EhValido, livro.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Finalizar_Livro_Sua_Situacao_Deve_Ser_Finalizada()
        {
            var livroBD = LivroParaFinalizar();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(livroBD);

            repository.Setup(x => x.ExisteTermoAguardandoAssinatura(It.IsAny<int>())).Returns(false);

            var livro = service.Finalizar(1, usuarioLogado);

            Assert.True(livro.EhValido, livro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaLivro.FINALIZADO,livro.SituacaoValorID);
        }

        [Test]
        public void Ao_Finalizar_Livro_A_Data_Final_Deve_Corresponder_A_Atual()
        {
            var livroBD = LivroParaFinalizar();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(livroBD);

            repository.Setup(x => x.ExisteTermoAguardandoAssinatura(It.IsAny<int>())).Returns(false);

            var livro = service.Finalizar(1, usuarioLogado);

            Assert.True(livro.EhValido, livro.ObterMensagensPorExtenso());
            Assert.AreEqual(Today.Date, livro.DataFinalizacao.Value.Date);
        }

        [Test]
        public void Ao_Finalizar_Livro_O_Campo_UsuarioFinalizacaoID_Deve_Corresponder_Ao_Usuario_Logado()
        {
            var livroBD = LivroParaFinalizar();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(livroBD);

            repository.Setup(x => x.ExisteTermoAguardandoAssinatura(It.IsAny<int>())).Returns(false);

            var livro = service.Finalizar(1, usuarioLogado);

            Assert.True(livro.EhValido, livro.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, livro.UsuarioFinalizacaoID);
        }

        private DividaAtivaLivro LivroParaFinalizar()
        {

            return DividaAtivaLivroBuilder
                .CrirNovoLivro()
                .ComSituacaoValorID(ESituacaoDividaAtivaLivro.ATIVO)
                .ComDividaAtivaLivroID(1)
                .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .ComUsuarioRecebimentoAtualID(1)
                    .ComAreaAtual(AreaBuilder
                        .CriarUmaNovaArea()
                        .ComAreaID(1)
                        .AdicionarPessoaArea(PessoaAreaBuilder
                            .CriarUmaNovaPessoaArea()
                            .ComDataInicio(Today.AddDays(-360))
                            .ComPessoa(PessoaFisicaBuilder
                                .CriarUmaNovaPessoaFisica()
                                .ComUsuario()
                                .Criar())
                            .Criar())
                        .Criar())
                    .Criar())
                .Criar();
        }

    }
}
