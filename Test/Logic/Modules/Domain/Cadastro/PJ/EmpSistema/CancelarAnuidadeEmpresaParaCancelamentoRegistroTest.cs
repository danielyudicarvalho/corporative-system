namespace Test.Logic.Modules.Domain.Cadastro.PJ.EmpSistema
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Anuidade;
    using global::Domain.Logic.Entities.Autenticacao;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class CancelarAnuidadeEmpresaParaCancelamentoRegistroTest
    {
        private int _exercicioInterrupcao => Today.Year;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };

        [Test]
        public void Dado_Cancelar_Anuidade_Empresa_Para_Cancelamento_De_Registro_Realizada_As_Anuidades_Posteriores_Ao_Exercício_Da_Cancelamento_Devem_Ser_Canceladas()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComAnuidadeDoExercicioEmAberto(500, _exercicioInterrupcao + 1)
                .Criar();

            empresaSistema.CancelarAnuidadeEmpresaParaCancelamentoRegistro(_exercicioInterrupcao, _usuarioLogado.UsuarioID);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
            Assert.False(empresaSistema.AnuidadesEmpresaValidas.Any(a => a.Ano > _exercicioInterrupcao));
        }

        [Test]
        public void Dado_Cancelar_Anuidade_Empresa_Para_Cancelamento_De_Registro_Realizada_As_Anuidades_Do_Exercício_Gerada_Sem_Boleto_Devem_Ser_Canceladas()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComAnuidadeDoExercicioEmAberto(500, _exercicioInterrupcao + 1)
                .Criar();

            empresaSistema.CancelarAnuidadeEmpresaParaCancelamentoRegistro(_exercicioInterrupcao, _usuarioLogado.UsuarioID);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
            Assert.False(new AnuidadeEmpresa().PossuiAnuidadeDoExercicioGeradaAtivaSemBoleto(empresaSistema, _exercicioInterrupcao));
        }

        //[Test]
        //public void Dado_Cancelar_Anuidade_Empresa_Para_Cancelamento_De_Registro_Realizada_As_Anuidades_De_Renegociação_Do_Exercício_Devem_Ser_Canceladas()
        //{
        //    var empresaSistema = EmpresaSistemaBuilder
        //        .CriarUmaNovaEmpresa()
        //        .ComAnuidadeRenegociacaoEmAberto(_exercicioInterrupcao, 500)
        //        .Criar();

        //    empresaSistema.CancelarAnuidadeEmpresaParaCancelamentoRegistro(_exercicioInterrupcao, _usuarioLogado.UsuarioID);

        //    Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
        //    Assert.False(empresaSistema.AnuidadesEmpresaValidas.Any(a => a.Ano == _exercicioInterrupcao && a.Titulo.EhRenegociacao));
        //}

        [Test]
        public void Dado_Cancelar_Anuidade_Empresa_Para_Cancelamento_De_Registro_Realizada_As_Anuidades_De_Renegociação_De_Exercícios_Posteriores_Ao_Exercício_Da_Cancelamento_Devem_Ser_Canceladas()
        {
            var exercicioRenegociacao = _exercicioInterrupcao + 1;
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComAnuidadeRenegociacaoEmAberto(exercicioRenegociacao, 500)
                .Criar();

            empresaSistema.CancelarAnuidadeEmpresaParaCancelamentoRegistro(_exercicioInterrupcao, _usuarioLogado.UsuarioID);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
            Assert.False(empresaSistema.AnuidadesEmpresaValidas.Any(a => a.Ano == exercicioRenegociacao && a.Titulo.EhRenegociacao));
        }
    }
}