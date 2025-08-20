namespace Test.Logic.Modules.Domain.Receituario.Credenciamento
{
    using Builders.Receituario.Credenciamento;
    using global::Domain.Logic.ConstantTypes;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class ReceitaAgroCredenciamentoTest
    {
        private const int ProfissionalID = 5;

        [Test]
        public void Ao_Invocar_O_Método_Autorizar_E_Não_Possuir_Solicitacao_Para_O_Profissional_Informado_Retornar_Quebra_De_Regra()
        {
            var credenciamento = ReceitaAgroCredenciamento();

            credenciamento.Autorizar(5, true);

            Assert.False(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_Autorizar_E_A_Situação_Estiver_Diferente_De_Ativo_Retornar_Quebra_De_Regra()
        {
            var credenciamento = ReceitaAgroCredenciamento();
            credenciamento.SituacaoValorID = ESituacaoReceitaAgroCredenciamento.CANCELADO;

            credenciamento.Autorizar(5, true);

            Assert.False(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_Autorizar_E_Atendendo_As_Regras_De_Negocio_Retornar_Sucesso()
        {
            var credenciamento = ReceitaAgroCredenciamento();
            var credenciamentoProfissional = ReceitaAgroCredenciamentoProfissionalBuilder
                .CriarUmaNovaReceitaAgroCredenciamentoProfissional()
                .ComProfissionalSistemaID(5)
                .ComSituacao(ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO)
                .Criar();
            credenciamento.Profissionais.Add(credenciamentoProfissional);
            credenciamento.SituacaoValorID = ESituacaoReceitaAgroCredenciamento.ATIVO;

            credenciamento.Autorizar(5, true);

            Assert.True(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_Autorizar_E_Autorizar_A_Situação_Da_Solicitacao_Deve_Ser_Ativa()
        {
            var credenciamento = ReceitaAgroCredenciamento();
            var credenciamentoProfissional = ReceitaAgroCredenciamentoProfissionalBuilder
                .CriarUmaNovaReceitaAgroCredenciamentoProfissional()
                .ComProfissionalSistemaID(ProfissionalID)
                .ComSituacao(ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO)
                .Criar();
            credenciamento.Profissionais.Add(credenciamentoProfissional);
            credenciamento.SituacaoValorID = ESituacaoReceitaAgroCredenciamento.ATIVO;

            credenciamento.Autorizar(ProfissionalID, true);

            Assert.True(credenciamento.Profissionais.Any(x => x.SituacaoValorID == ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO && x.ProfissionalSistemaID == ProfissionalID));
            Assert.True(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_Autorizar_E_Não_Autorizar_A_Situação_Da_Solicitacao_Deve_Ser_Não_Autorizado()
        {
            var credenciamento = ReceitaAgroCredenciamento();
            var credenciamentoProfissional = ReceitaAgroCredenciamentoProfissionalBuilder
                .CriarUmaNovaReceitaAgroCredenciamentoProfissional()
                .ComProfissionalSistemaID(ProfissionalID)
                .ComSituacao(ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO)
                .Criar();
            credenciamento.Profissionais.Add(credenciamentoProfissional);
            credenciamento.SituacaoValorID = ESituacaoReceitaAgroCredenciamento.ATIVO;

            credenciamento.Autorizar(ProfissionalID, false);

            Assert.True(credenciamento.Profissionais.Any(x => x.SituacaoValorID == ESituacaoReceitaAgroCredenciamentoProfissional.NÃO_AUTORIZADO && x.ProfissionalSistemaID == ProfissionalID));
            Assert.True(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Método_Autorizar_A_DataAtivacaoRejeicao_Deve_Estar_Preenchida()
        {
            var credenciamento = ReceitaAgroCredenciamento();
            var credenciamentoProfissional = ReceitaAgroCredenciamentoProfissionalBuilder
                .CriarUmaNovaReceitaAgroCredenciamentoProfissional()
                .ComProfissionalSistemaID(ProfissionalID)
                .ComSituacao(ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO)
                .Criar();
            credenciamento.Profissionais.Add(credenciamentoProfissional);
            credenciamento.SituacaoValorID = ESituacaoReceitaAgroCredenciamento.ATIVO;

            credenciamento.Autorizar(ProfissionalID, false);

            Assert.True(credenciamento.Profissionais.Any(x => x.SituacaoValorID == ESituacaoReceitaAgroCredenciamentoProfissional.NÃO_AUTORIZADO && x.ProfissionalSistemaID == ProfissionalID && x.DataAtivacaoRejeicao.HasValue));
            Assert.True(credenciamento.EstadoValido(), credenciamento.ObterMensagensPorExtenso());
        }
    }
}