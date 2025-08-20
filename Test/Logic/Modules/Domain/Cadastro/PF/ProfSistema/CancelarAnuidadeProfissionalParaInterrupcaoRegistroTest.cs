namespace Test.Logic.Modules.Domain.Cadastro.PF.ProfSistema
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class CancelarAnuidadeProfissionalParaInterrupcaoRegistroTest
    {
        private int _exercicioInterrupcao => Today.Year;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };

        [Test]
        public void Dado_Cancelar_Anuidade_Profissional_Para_Interrupção_De_Registro_Realizada_As_Anuidades_Posteriores_Ao_Exercício_Da_Interrupção_Devem_Ser_Canceladas()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComAnuidadeDoExercicioEmAberto(500, _exercicioInterrupcao + 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            profissionalSistema.CancelarAnuidadeProfissionalParaInterrupcaoRegistro(_exercicioInterrupcao, _usuarioLogado.UsuarioID);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.False(profissionalSistema.AnuidadesProfissionalValidas.Any(a => a.Ano > _exercicioInterrupcao));
        }

        [Test]
        public void Dado_Cancelar_Anuidade_Profissional_Para_Interrupção_De_Registro_Realizada_As_Anuidades_Do_Exercício_Gerada_Sem_Boleto_Devem_Ser_Canceladas()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComAnuidadeDoExercicioSemBoleto(_exercicioInterrupcao, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            profissionalSistema.CancelarAnuidadeProfissionalParaInterrupcaoRegistro(_exercicioInterrupcao, _usuarioLogado.UsuarioID);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.False(profissionalSistema.PossuiAnuidadeDoExercicioGeradaAtivaSemBoleto( _exercicioInterrupcao));
        }

        //[Test]
        //public void Dado_Cancelar_Anuidade_Profissional_Para_Interrupção_De_Registro_Realizada_As_Anuidades_De_Renegociação_Do_Exercício_Devem_Ser_Canceladas()
        //{
        //    var profissionalSistema = ProfissionalSistemaBuilder
        //        .CriarUmNovoProfissional()
        //        .ComRenegociacaoEmAberto(_exercicioInterrupcao, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
        //        .ComTituloSuperiorDefinitivoValido()
        //        .Criar();

        //    profissionalSistema.CancelarAnuidadeProfissionalParaInterrupcaoRegistro(_exercicioInterrupcao, _usuarioLogado.UsuarioID);

        //    Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        //    Assert.False(profissionalSistema.AnuidadesProfissionalValidas.Any(a => a.Ano == _exercicioInterrupcao && a.Titulo.EhRenegociacao));
        //}

        [Test]
        public void Dado_Cancelar_Anuidade_Profissional_Para_Interrupção_De_Registro_Realizada_As_Anuidades_De_Renegociação_De_Exercícios_Posteriores_Devem_Ser_Canceladas()
        {
            var exercicioRenegociacao = _exercicioInterrupcao + 1;
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComRenegociacaoEmAberto(exercicioRenegociacao, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            profissionalSistema.CancelarAnuidadeProfissionalParaInterrupcaoRegistro(_exercicioInterrupcao, _usuarioLogado.UsuarioID);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.False(profissionalSistema.AnuidadesProfissionalValidas.Any(a => a.Ano == exercicioRenegociacao));
        }
    }
}