namespace Test.Logic.Modules.Domain.Cadastro.PF.ProfSistema
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ProfissionalSistemaTest
    {
        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Em_Que_O_Tipo_Nâo_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();
            var anotacaoCurso = AnotacaoCursoValida();
            anotacaoCurso.TipoValorID = 0;

            profissionalSistema.AdicionarAnotacaoCurso(anotacaoCurso, _usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Em_Que_O_Curso_Nâo_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();
            var anotacaoCurso = AnotacaoCursoValida();
            anotacaoCurso.NomeCurso = null;

            profissionalSistema.AdicionarAnotacaoCurso(anotacaoCurso, _usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Em_Que_A_Instituição_De_Ensino_Nâo_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();
            var anotacaoCurso = AnotacaoCursoValida();
            anotacaoCurso.InstituicaoEnsino = null;

            profissionalSistema.AdicionarAnotacaoCurso(anotacaoCurso, _usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Em_Que_A_Descrição_Nâo_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();
            var anotacaoCurso = AnotacaoCursoValida();
            anotacaoCurso.Descricao = null;

            profissionalSistema.AdicionarAnotacaoCurso(anotacaoCurso, _usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Em_Que_A_Data_De_Início_Nâo_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();
            var anotacaoCurso = AnotacaoCursoValida();
            anotacaoCurso.DataInicio = MinValue;

            profissionalSistema.AdicionarAnotacaoCurso(anotacaoCurso, _usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Em_Que_A_Data_De_Início_Seja_Futura_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();
            var anotacaoCurso = AnotacaoCursoValida();
            anotacaoCurso.DataInicio = Today.AddDays(1);

            profissionalSistema.AdicionarAnotacaoCurso(anotacaoCurso, _usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Em_Que_A_Data_Da_Conclusão_Nâo_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();
            var anotacaoCurso = AnotacaoCursoValida();
            anotacaoCurso.DataConclusao = MinValue;

            profissionalSistema.AdicionarAnotacaoCurso(anotacaoCurso, _usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Em_Que_A_Data_Da_Conclusão_Seja_Futura_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();
            var anotacaoCurso = AnotacaoCursoValida();
            anotacaoCurso.DataConclusao = Today.AddDays(1);

            profissionalSistema.AdicionarAnotacaoCurso(anotacaoCurso, _usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Em_Que_A_Data_Da_Conclusão_Seja_Menor_Que_A_Data_De_Início_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();
            var anotacaoCurso = AnotacaoCursoValida();
            anotacaoCurso.DataConclusao = anotacaoCurso.DataInicio.AddDays(-1);

            profissionalSistema.AdicionarAnotacaoCurso(anotacaoCurso, _usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Realizada_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();

            profissionalSistema.AdicionarAnotacaoCurso(AnotacaoCursoValida(), _usuarioLogado.UsuarioID);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Anotação_De_Curso_Válida_O_Profissional_Deve_Possuir_Cursos_Ativos()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();

            profissionalSistema.AdicionarAnotacaoCurso(AnotacaoCursoValida(), _usuarioLogado.UsuarioID);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.True(profissionalSistema.CursosAtivos.Any());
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