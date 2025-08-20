namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class ProfissionalSistemaServiceTest
    {
        private const int ProfissionalSistemaAnotacaoCursoID = 1;

        [Test]
        public void Dado_Cancelar_Anotação_De_Curso_Em_Que_O_Profissional_Do_Sistema_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var profissionalSistema = _service.CancelarAnotacaoCurso(1, ProfissionalSistemaAnotacaoCursoID, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Anotação_De_Curso_Realizada_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaAtivoComAnotacaoAtiva();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            profissionalSistema = _service.CancelarAnotacaoCurso(profissionalSistema.PessoaID, ProfissionalSistemaAnotacaoCursoID, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Anotação_De_Curso_Válida_O_Profissional_Deve_Possuir_Cursos_Cancelados()
        {
            var profissionalSistema = ProfissionalSistemaAtivoComAnotacaoAtiva();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            profissionalSistema = _service.CancelarAnotacaoCurso(profissionalSistema.PessoaID, ProfissionalSistemaAnotacaoCursoID, _usuarioLogado);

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