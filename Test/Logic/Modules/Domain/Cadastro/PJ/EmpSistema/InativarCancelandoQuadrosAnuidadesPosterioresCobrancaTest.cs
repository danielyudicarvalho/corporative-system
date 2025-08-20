namespace Test.Logic.Modules.Domain.Cadastro.PJ.EmpSistema
{
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using NUnit.Framework;
    using Test.Logic.Builders.Art;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using static System.DateTime;

    [TestFixture]
    public class InativarCancelandoQuadrosAnuidadesPosterioresCobrancaTest
    {
        private int usuarioID = 999;

        [Test]
        public void Ao_Inativar_E_Não_Informar_O_Motivo_Da_Inativacao_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = ObterEmpresaValida();
               
            empresaSistema.InativarCancelandoQuadrosAnuidadesPosterioresCobranca(0,usuarioID,Today.Year);

            Assert.False(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
           
        }

        [Test]
        public void Ao_Inativar_A_Situação_Deve_Ser_Inativa()
        {
            var empresaSistema = ObterEmpresaValida();

            empresaSistema.InativarCancelandoQuadrosAnuidadesPosterioresCobranca(EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO, usuarioID, Today.Year);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.INATIVA, empresaSistema.SituacaoEmpresaSistemaValorID);

        }

        [Test]
        public void Ao_Inativar_Uma_Empresa_Ativa_O_Motivo_De_Ser_O_Informadao()
        {
            var empresaSistema = ObterEmpresaValida();

            var motivo = EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO;

            empresaSistema.InativarCancelandoQuadrosAnuidadesPosterioresCobranca(motivo, usuarioID, Today.Year);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
            Assert.AreEqual(motivo, empresaSistema.MotivoSituacaoValorID);

        }

        [Test]
        public void Ao_Inativar_Uma_Empresa_Inativa_O_Motivo_Deve_Ser_Mantido()
        {
            var empresaSistema = ObterEmpresaValida();
            empresaSistema.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.INATIVA;
            empresaSistema.MotivoSituacaoValorID = EMotivoSituacaoEmpresaSistema.CANCELAMENTO_DE_REGISTRO;

            var motivo = EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO;

            empresaSistema.InativarCancelandoQuadrosAnuidadesPosterioresCobranca(motivo, usuarioID, Today.Year);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
            Assert.AreNotEqual(motivo, empresaSistema.MotivoSituacaoValorID);
            Assert.AreEqual(EMotivoSituacaoEmpresaSistema.CANCELAMENTO_DE_REGISTRO, empresaSistema.MotivoSituacaoValorID);

        }

        [Test]
        public void Ao_Inativar_Uma_Empresa_O_Quadro_Tecnico_Deve_Ser_Inativadao()
        {
            var empresaSistema = ObterEmpresaValida();

            var motivo = EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO;

            empresaSistema.InativarCancelandoQuadrosAnuidadesPosterioresCobranca(motivo, usuarioID, Today.Year);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
            Assert.True(empresaSistema.ProfissionaisQuadroTecnico.All(x=>x.SituacaoValorID == ESituacao.INATIVO));

        }


        [Test]
        public void Ao_Inativar_Uma_Empresa_A_ART_De_Cargo_E_Funcao_Deve_Ser_Baixada()
        {
            var empresaSistema = ObterEmpresaValida();

            var motivo = EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO;

            empresaSistema.InativarCancelandoQuadrosAnuidadesPosterioresCobranca(motivo, usuarioID, Today.Year);

            Assert.True(empresaSistema.EhValido, empresaSistema.ObterMensagensPorExtenso());
            Assert.True(empresaSistema.ProfissionaisQuadroTecnico.All(x => x.SituacaoValorID == ESituacao.INATIVO && x.Art.SituacaoValorID == ESituacaoART.BAIXADA));

        }


        private EmpresaSistema ObterEmpresaValida()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(15)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 560, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.ATIVA)
                .ComTipoArt(ETipoArt.CARGO__FUNÇÃO)
                .ComArtID(25)
                .ComProfissional(profissional)
                .Criar();

            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComSituacao(ESituacao.ATIVO)
                .ComDataInicio(Today.AddYears(-1))
                .ComProfissionalSistema(profissional)
                .ComArt(art)
                .Criar();

          var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComNome("Teste")
                .AdicionarQuadroTecnico(quadroTecnico)
                .ComAnuidadeDoExercicioEmAberto(500, Today.AddYears(-2).Year)
                .ComAnuidadeDoExercicioEmAberto(500, Today.AddYears(-1).Year)
                .ComAnuidadeDoExercicioEmAberto(500, Today.Year)
                .Criar();

          quadroTecnico.EmpresaSistema = empresa;

          return empresa;
        }
    }
}
