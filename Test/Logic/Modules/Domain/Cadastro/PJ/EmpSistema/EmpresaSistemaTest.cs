namespace Test.Logic.Modules.Domain.Cadastro.PJ.EmpSistema
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PJ;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class EmpresaSistemaTest
    {
        [Test]
        public void Dado_Adicionar_Quadro_Técnico_Em_Que_A_Empresa_Não_Seja_Eirele_Nem_Consórcio_A_Pontuação_Do_Profissional_Deve_Ser_Somada_Com_A_Da_Empresa()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComPontuacao(EmpresaSistema.PontuacaoEmpresaNormal)
                .ComNaturezaJuridicaID((int)ENaturezaJuridica.ASSOCIAÇÃO_PRIVADA)
                .Criar();
            var quadroTecnico = QuadroTecnicoValido(empresaSistema);
            var novaPontuacaoProfissional = quadroTecnico.ProfissionalSistema.Pontuacao + empresaSistema.ObterPontuacao();

            empresaSistema.AdicionarQuadroTecnico(quadroTecnico);

            Assert.True(empresaSistema.EhValido);
            Assert.AreEqual(novaPontuacaoProfissional, quadroTecnico.ProfissionalSistema.Pontuacao);
        }

        [Test]
        public void Dado_Adicionar_Quadro_Técnico_Em_Que_A_Empresa_Seja_Eirele_E_O_Profissional_Não_Esteja_Como_Sócio_A_Pontuação_Do_Profissional_Deve_Ser_Somada_Com_A_Da_Empresa()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComPontuacao(10)
                .ComNaturezaJuridicaID((int)new NaturezaJuridica().ObterNaturezasEireli().First())
                .Criar();
            var quadroTecnico = QuadroTecnicoValido(empresaSistema);
            var novaPontuacaoProfissional = quadroTecnico.ProfissionalSistema.Pontuacao + empresaSistema.ObterPontuacao();

            empresaSistema.AdicionarQuadroTecnico(quadroTecnico);

            Assert.True(empresaSistema.EhValido);
            Assert.AreEqual(novaPontuacaoProfissional, quadroTecnico.ProfissionalSistema.Pontuacao);
        }

        [Test]
        public void Dado_Adicionar_Quadro_Técnico_Em_Que_A_Empresa_Seja_Consórcio_E_O_Profissional_Não_Esteja_Como_Quadro_Técnico_De_Nenhuma_Empresa_Do_Consórcio_A_Pontuação_Do_Profissional_Deve_Ser_Somada_Com_A_Da_Empresa()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComPontuacao(EmpresaSistema.PontuacaoEmpresaNormal)
                .ComTipoEmpresa(ETipoEmpresa.Consórcio)
                .Criar();
            var quadroTecnico = QuadroTecnicoValido(empresaSistema);
            var novaPontuacaoProfissional = quadroTecnico.ProfissionalSistema.Pontuacao + empresaSistema.ObterPontuacao();

            empresaSistema.AdicionarQuadroTecnico(quadroTecnico);

            Assert.True(empresaSistema.EhValido);
            Assert.AreEqual(novaPontuacaoProfissional, quadroTecnico.ProfissionalSistema.Pontuacao);
        }

        [Test]
        public void Dado_Adicionar_Quadro_Técnico_Em_Que_A_Empresa_Seja_Eirele_E_O_Profissional_Esteja_Como_Sócio_A_Pontuação_Do_Profissional_Não_Deve_Ser_Somada_Com_A_Da_Empresa()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComPontuacao(EmpresaSistema.PontuacaoEmpresaNormal)
                .ComNaturezaJuridicaID((int)new NaturezaJuridica().ObterNaturezasEireli().First())
                .Criar();
            var quadroTecnico = QuadroTecnicoValido(empresaSistema);
            var componenteEmpresa = ComponenteEmpresaBuilder
                .CriarUmNovoComponenteEmpresa()
                .ComProfissionalSistema(quadroTecnico.ProfissionalSistema)
                .ComSituacao(ESituacaoComponenteEmpresa.ATIVO)
                .Criar();
            componenteEmpresa.PessoaJuridica = empresaSistema;
            empresaSistema.Componentes.Add(componenteEmpresa);
            var novaPontuacaoProfissional = quadroTecnico.ProfissionalSistema.Pontuacao;

            empresaSistema.AdicionarQuadroTecnico(quadroTecnico);

            Assert.True(empresaSistema.EhValido);
            Assert.AreEqual(novaPontuacaoProfissional, quadroTecnico.ProfissionalSistema.Pontuacao);
        }

        [Test]
        public void Dado_Adicionar_Quadro_Técnico_Em_Que_A_Empresa_Seja_Consórcio_E_O_Profissional_Esteja_Como_Quadro_Técnico_De_Alguma_Empresa_Componente_Do_Consórcio_A_Pontuação_Do_Profissional_Não_Deve_Ser_Somada_Com_A_Da_Empresa()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComPontuacao(EmpresaSistema.PontuacaoEmpresaNormal)
                .ComTipoEmpresa(ETipoEmpresa.Consórcio)
                .Criar();
            var quadroTecnico = QuadroTecnicoValido(empresaSistema);
            var empresaComponenteConsorcio = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(14752)
                .ComPontuacao(EmpresaSistema.PontuacaoEmpresaNormal)
                .ComNome("Empresa Componente Consórcio")
                .ComCnpj("38075247000140")
                .Criar();
            var componenteEmpresa = ComponenteEmpresaBuilder
                .CriarUmNovoComponenteEmpresa()
                .ComEmpresaSistema(empresaComponenteConsorcio)
                .ComSituacao(ESituacaoComponenteEmpresa.ATIVO)
                .Criar();
            componenteEmpresa.PessoaJuridica = empresaComponenteConsorcio;
            empresaSistema.Componentes.Add(componenteEmpresa);
            var quadroTecnicoEmpresaComponenteConsorcio = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComProfissionalSistema(quadroTecnico.ProfissionalSistema)
                .ComEmpresaSistema(empresaComponenteConsorcio)
                .ComDataInicio(Now)
                .ComNumeroART($"{Today.Year}123456")
                .ComSituacao(ESituacao.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(1)
                .Criar();
            quadroTecnico.ProfissionalSistema.Empresas.Add(quadroTecnicoEmpresaComponenteConsorcio);
            var novaPontuacaoProfissional = quadroTecnico.ProfissionalSistema.Pontuacao;

            empresaSistema.AdicionarQuadroTecnico(quadroTecnico);

            Assert.True(empresaSistema.EhValido);
            Assert.AreEqual(novaPontuacaoProfissional, quadroTecnico.ProfissionalSistema.Pontuacao);
        }

        //[Test]
        //public void Dado_Adicionar_Quadro_Técnico_Em_Que_A_Empresa_Seja_Eirele_E_O_Profissional_Não_Esteja_Como_Sócio_E_A_Nova_Pontuação_Do_Profissional_Exceda_A_Pontuação_Máxima_Não_Deve_Adicionar_Quadro_Técnico()
        //{
        //    var empresaSistema = EmpresaSistemaBuilder
        //        .CriarUmaNovaEmpresa()
        //        .ComPessoaID(159)
        //        .ComPontuacao(EmpresaSistema.PontuacaoEmpresaNormal)
        //        .ComNaturezaJuridicaID((int)new NaturezaJuridica().ObterNaturezasEireli().First())
        //        .Criar();
        //    var quadroTecnico = QuadroTecnicoValido(empresaSistema);
        //    quadroTecnico.ProfissionalSistema.Pontuacao = 47;
        //    var novaPontuacaoProfissional = quadroTecnico.ProfissionalSistema.Pontuacao + empresaSistema.ObterPontuacao();

        //    empresaSistema.AdicionarQuadroTecnico(quadroTecnico);

        //    Assert.False(empresaSistema.EhValido);
        //    Assert.True(novaPontuacaoProfissional > ProfissionalSistema.PontuacaoMaximaProfissional);
        //}

        //[Test]
        //public void Dado_Adicionar_Quadro_Técnico_Em_Que_A_Empresa_Seja_Consórcio_E_O_Profissional_Não_Esteja_Como_Quadro_Técnico_De_Nenhuma_Empresa_Do_Consórcio_E_A_Nova_Pontuação_Do_Profissional_Exceda_A_Pontuação_Máxima_Não_Deve_Adicionar_Quadro_Técnico()
        //{
        //    var empresaSistema = EmpresaSistemaBuilder
        //        .CriarUmaNovaEmpresa()
        //        .ComPessoaID(159)
        //        .ComPontuacao(EmpresaSistema.PontuacaoEmpresaNormal)
        //        .ComTipoEmpresa(ETipoEmpresa.Consórcio)
        //        .Criar();
        //    var quadroTecnico = QuadroTecnicoValido(empresaSistema);
        //    quadroTecnico.ProfissionalSistema.Pontuacao = 47;
        //    var novaPontuacaoProfissional = quadroTecnico.ProfissionalSistema.Pontuacao + empresaSistema.ObterPontuacao();

        //    empresaSistema.AdicionarQuadroTecnico(quadroTecnico);

        //    Assert.False(empresaSistema.EhValido);
        //    Assert.True(novaPontuacaoProfissional > ProfissionalSistema.PontuacaoMaximaProfissional);
        //}

        private QuadroTecnico QuadroTecnicoValido(EmpresaSistema empresaSistema)
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPontuacao(12)
                .ComPessoaID(40)
                .ComNome("Profissional Sistema")
                .ComCpf("17266125030")
                .Criar();
            return QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComProfissionalSistema(profissionalSistema)
                .ComEmpresaSistema(empresaSistema)
                .ComDataInicio(Now)
                .ComNumeroART($"{Today.Year}123456")
                .ComSituacao(ESituacao.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(1)
                .Criar();
        }
    }
}