namespace Test.Logic.Modules.Domain.Cadastro.PF.ProfSistema
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class ProfissionalSistemaTest
    {
        private const int ProfissionalSistemaAnotacaoCursoID = 1;

        [Test]
        public void Dado_Cancelar_Anotação_De_Curso_Em_Que_O_Profissional_Não_Possua_Anotação_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivoComAnotacaoAtiva();
            profissionalSistema.Cursos.Clear();

            profissionalSistema.CancelarAnotacaoCurso(ProfissionalSistemaAnotacaoCursoID, _usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Anotação_De_Curso_Em_Que_A_Anotação_Não_Exista_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivoComAnotacaoAtiva();

            profissionalSistema.CancelarAnotacaoCurso(ProfissionalSistemaAnotacaoCursoID + 10, _usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Anotação_De_Curso_Em_Que_A_Anotação_Esteja_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivoComAnotacaoAtiva();
            profissionalSistema.Cursos.First(c => c.ProfissionalSistemaAnotacaoCursoID == ProfissionalSistemaAnotacaoCursoID).SituacaoValorID = ESituacaoProfissionalSistemaAnotacaoCurso.CANCELADO;

            profissionalSistema.CancelarAnotacaoCurso(ProfissionalSistemaAnotacaoCursoID + 10, _usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Anotação_De_Curso_Válida_O_Profissional_Deve_Possuir_Cursos_Cancelados()
        {
            var profissionalSistema = ProfissionalSistemaAtivoComAnotacaoAtiva();

            profissionalSistema.CancelarAnotacaoCurso(ProfissionalSistemaAnotacaoCursoID, _usuarioLogado.UsuarioID);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.True(profissionalSistema.CursosCancelados.Any(c => c.ProfissionalSistemaAnotacaoCursoID == ProfissionalSistemaAnotacaoCursoID));
        }

        private ProfissionalSistema ProfissionalSistemaAtivoComAnotacaoAtiva()
        {
            var profissionalSistema = ProfissionalSistemaAtivo();
            var anotacaoCurso = ProfissionalSistemaAnotacaoCursoBuilder
                .CriarUmNovoProfissionalSistemaAnotacaoCurso()
                .ComProfissionalSistemaAnotacaoCursoID(ProfissionalSistemaAnotacaoCursoID)
                .ComProfissionalSistema(profissionalSistema)
                .ComSituacao(ESituacaoProfissionalSistemaAnotacaoCurso.ATIVO)
                .Criar();

            profissionalSistema.Cursos.Add(anotacaoCurso);
            return profissionalSistema;
        }
    }
}