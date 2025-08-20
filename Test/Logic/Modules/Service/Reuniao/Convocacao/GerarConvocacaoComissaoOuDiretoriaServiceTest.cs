namespace Test.Logic.Modules.Service.Reuniao.Convocacao
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ReuniaoConvocacaoServiceTest
    {
        [Test]
        public void Dado_Gerar_Convocação_De_Comissão_Ou_Diretoria_Em_Que_Nenhum_Integrante_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaComissaoOuDiretoriaValidaParaGerarConvocacao());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int>(), null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_De_Comissão_Ou_Diretoria_Em_Que_O_Integrante_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaComissaoOuDiretoriaValidaParaGerarConvocacao());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_De_Comissão_Ou_Diretoria_Em_Que_O_Integrante_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            var integrante = Integrante();
            integrante.DataFinal = Today.AddDays(-1);
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaComissaoOuDiretoriaValidaParaGerarConvocacao());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(integrante);

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_De_Comissão_Ou_Diretoria_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaComissaoOuDiretoriaValidaParaGerarConvocacao());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_De_Comissão_Ou_Diretoria_Realizada_Em_Que_O_Convocado_Seja_Integrante_O_Nome_Do_Convocado_Deve_Ser_O_Nome_Do_Integrante()
        {
            var convocacaoTela = ConvocacaoTela();
            var integrante = Integrante();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaComissaoOuDiretoriaValidaParaGerarConvocacao());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(integrante);

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(integrante.PessoaNome, convocacao.ConvocadosAtivos.First(c => c.Integrante != null).Nome);
        }

        [Test]
        public void Dado_Gerar_Convocação_De_Comissão_Ou_Diretoria_Realizada_Em_Que_O_Convocado_Seja_Integrante_O_Email_Do_Convocado_Deve_Ser_O_Email_Do_Integrante()
        {
            var convocacaoTela = ConvocacaoTela();
            var integrante = Integrante();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaComissaoOuDiretoriaValidaParaGerarConvocacao());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(integrante.Pessoa.Email, convocacao.ConvocadosAtivos.First(c => c.Integrante != null).Email);
        }

        [Test]
        public void Dado_Gerar_Convocação_De_Comissão_Ou_Diretoria_Realizada_Em_Que_O_Convocado_Seja_Integrante_O_Cargo_Do_Convocado_Deve_Ser_O_Cargo_Do_Integrante()
        {
            var convocacaoTela = ConvocacaoTela();
            var integrante = Integrante();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaComissaoOuDiretoriaValidaParaGerarConvocacao());
            _pessoaAreaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Integrante());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(integrante.Cargo.CargoID, convocacao.ConvocadosAtivos.First(c => c.Integrante != null).CargoID);
        }

        private ReuniaoPauta PautaComissaoOuDiretoriaValidaParaGerarConvocacao()
        {
            var pauta = PautaValidaParaGerarConvocacao();
            pauta.Agenda.FinalidadeValorID = EFinalidadeReuniao.Comissão;
            return pauta;
        }
        private PessoaArea Integrante()
        {
            var pessoa = PessoaBuilder
                 .CriarUmaNovaPessoa()
                 .ComPessoaID(10)
                 .ComNome("Nome")
                 .ComEmail("email@gmail.com")
                 .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComUsuario()
                .ComPessoa(pessoa)
                .Criar();
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComNome(ECargo.CONSELHEIRO.Descricao())
                .Criar();
            return PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComCargo(cargo)
                .ComDataInicio(Today.AddDays(-10))
                .ComPessoa(pessoaFisica)
                .Criar();
        }
    }
}