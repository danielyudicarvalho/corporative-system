namespace Test.Logic.Modules.Domain.Processo.AutoInfracao.Distribuir
{
    using NUnit.Framework;
    using global::Domain.Logic.ConstantTypes;
    using System.Linq;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;

    [TestFixture]
    public partial class ProcessoAIDistribuicaoLoteTest
    {
        [Test]
        public void Ao_Adicionar_Um_Conselheiro_Que_Ja_Foi_Adiciondo_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();

            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(distribuicao.Profissionais.First().ConselheiroPessoaID)
                .Criar();

            distribuicao.AdicionarProfissional(profissional,1);
            Assert.False(distribuicao.EhValido, distribuicao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Um_Conselheiro_Cujo_Os_Processos_Devem_Ser_Retirados_Da_Sua_Carga_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
            distribuicao.SituacaoProcessoAIValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO;
            distribuicao.ProfissionalPessoaID = 1000;

            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(distribuicao.ProfissionalPessoaID.Value)
                .Criar();

            distribuicao.AdicionarProfissional(profissional, 1);
            Assert.False(distribuicao.EhValido, distribuicao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_Um_Conselheiro_Que_Satisfaca_Todas_Regras_Do_Negocio()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
           

            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(10005)
                .Criar();

            distribuicao.AdicionarProfissional(profissional, 1);
            Assert.True(distribuicao.EhValido, distribuicao.ObterMensagensPorExtenso());
        }

    }
}
