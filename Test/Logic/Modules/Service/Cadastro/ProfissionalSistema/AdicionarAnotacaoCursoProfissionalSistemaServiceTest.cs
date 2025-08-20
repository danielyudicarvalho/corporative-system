namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ProfissionalSistemaServiceTest
    {
        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Em_Que_O_Profissional_Do_Sistema_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var profissionalSistema = _service.AdicionarAnotacaoCurso(AnotacaoCursoValida(), _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Realizada_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            profissionalSistema = _service.AdicionarAnotacaoCurso(AnotacaoCursoValida(), _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Válida_O_Profissional_Deve_Possuir_Cursos_Ativos()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            profissionalSistema = _service.AdicionarAnotacaoCurso(AnotacaoCursoValida(), _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.True(profissionalSistema.CursosAtivos.Any());
        }

        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Válida_O_Profissional_Deve_Possuir_Curso_Ativo_Correspondente_Ao_Informado_Pelo_Usuário()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();
            var anotacaoCurso = AnotacaoCursoValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            profissionalSistema = _service.AdicionarAnotacaoCurso(anotacaoCurso, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.AreEqual(anotacaoCurso.TipoValorID, profissionalSistema.CursosAtivos.Last().TipoValorID);
            Assert.AreEqual(anotacaoCurso.DataInicio, profissionalSistema.CursosAtivos.Last().DataInicio);
            Assert.AreEqual(anotacaoCurso.DataConclusao, profissionalSistema.CursosAtivos.Last().DataConclusao);
            Assert.AreEqual(anotacaoCurso.NomeCurso, profissionalSistema.CursosAtivos.Last().NomeCurso);
            Assert.AreEqual(anotacaoCurso.InstituicaoEnsino, profissionalSistema.CursosAtivos.Last().InstituicaoEnsino);
            Assert.AreEqual(anotacaoCurso.Descricao, profissionalSistema.CursosAtivos.Last().Descricao);
        }

        private ProfissionalSistemaAnotacaoCurso AnotacaoCursoValida()
        {
            return ProfissionalSistemaAnotacaoCursoBuilder
                .CriarUmNovoProfissionalSistemaAnotacaoCurso()
                .ComTipoAnotacaoCurso(ETipoAnotacaoCurso.Aperfeiçoamento)
                .ComNomeCurso("Nome Curso")
                .ComInstituicaoEnsino("Instituição de Ensino")
                .ComDescricao("Descrição")
                .ComDataInicio(Today.AddYears(-1))
                .ComDataConclusao(Today.AddMonths(-2))
                .Criar();
        }
    }
}