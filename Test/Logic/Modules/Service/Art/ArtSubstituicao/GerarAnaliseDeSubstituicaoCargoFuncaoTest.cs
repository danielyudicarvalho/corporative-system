namespace Test.Logic.Modules.Service.Art.ArtSubstituicao
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class ArtSubstituicaoTeste
    {
        [Test]
        public void Dada_Uma_Art_De_Cargo_Função_Substituída_Pela_Primeira_Vez_Que_Não_Tenha_Trocado_Os_Dados_De_Nome_Cpf_Cnpj_Do_Contratante_Ou_Endereço_Não_Deve_Gerar_Análise()
        {
            var artSubstituta = CriarUmaArtSubstituida(ETipoArt.CARGO__FUNÇÃO, false);

            artSubstituta = _service.GerarAnaliseDeSubstituicao(artSubstituta, _usuarioLogado);

            Assert.False(artSubstituta.EhValido, artSubstituta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Art_De_Cargo_Função_Substituída_Pela_Primeira_Vez_Que_Tenha_Trocado_Os_Dados_De_Nome_Cpf_Cnpj_Do_Contratante_Ou_Endereço_Deve_Gerar_Análise()
        {
            var artSubstituta = CriarUmaArtSubstituida(ETipoArt.CARGO__FUNÇÃO, true);

            artSubstituta = _service.GerarAnaliseDeSubstituicao(artSubstituta, _usuarioLogado);

            Assert.True(artSubstituta.EhValido, artSubstituta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Art_De_Cargo_Função_Substituída_Mais_De_Uma_Vez_Deve_Gerar_Análise()
        {
            var artSubstituta = CriarUmaArtSubstituida(ETipoArt.CARGO__FUNÇÃO, false);
            artSubstituta.ArtSubstituida.NumeroSubstituicoes = 1;

            artSubstituta = _service.GerarAnaliseDeSubstituicao(artSubstituta, _usuarioLogado);

            Assert.True(artSubstituta.EhValido, artSubstituta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Art_De_Cargo_Função_Antiga_Substituída_Mais_De_Uma_Vez_Deve_Gerar_Análise()
        {
            var artSubstituta = CriarUmaArtSubstituida(ETipoArt.CARGO__FUNÇÃO, false);
            artSubstituta.ArtSubstituida.ArtSubstituidaID = 1;

            artSubstituta = _service.GerarAnaliseDeSubstituicao(artSubstituta, _usuarioLogado);

            Assert.True(artSubstituta.EhValido, artSubstituta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Análise_De_Cargo_Função_Gerada_A_ART_Ativa_Deve_Ficar_Com_A_Situação_Em_Análise()
        {
            var artSubstituta = CriarUmaArtSubstituida(ETipoArt.CARGO__FUNÇÃO, true);

            artSubstituta = _service.GerarAnaliseDeSubstituicao(artSubstituta, _usuarioLogado);

            Assert.AreEqual(artSubstituta.ArtSubstituida.SituacaoValorID, ESituacaoART.EM_ANÁLISE);
        }

        [Test]
        public void Dada_Uma_Análise_De_Cargo_Função_Gerada_A_ART_Substituta_Deve_Ficar_Com_A_Situação_Aguardando_Aprovação()
        {
            var artSubstituta = CriarUmaArtSubstituida(ETipoArt.CARGO__FUNÇÃO, true);

            artSubstituta = _service.GerarAnaliseDeSubstituicao(artSubstituta, _usuarioLogado);

            Assert.AreEqual(artSubstituta.SituacaoValorID, ESituacaoART.AGUARDANDO_APROVAÇÃO);
        }

        [Test]
        public void Dada_Uma_Análise_De_Cargo_Função_Gerada_A_Situação_Deve_Ser_Aguardando_Aprovação()
        {
            var artSubstituta = CriarUmaArtSubstituida(ETipoArt.CARGO__FUNÇÃO, true);

            artSubstituta = _service.GerarAnaliseDeSubstituicao(artSubstituta, _usuarioLogado);

            Assert.AreEqual(artSubstituta.ArtSubstituicao.SituacaoAnaliseValorID, ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO);
        }

        [Test]
        public void Dada_Uma_Análise_De_Cargo_Função_Gerada_A_Data_De_Cadastro_Deve_Ser_Válida()
        {
            var artSubstituta = CriarUmaArtSubstituida(ETipoArt.CARGO__FUNÇÃO, true);

            artSubstituta = _service.GerarAnaliseDeSubstituicao(artSubstituta, _usuarioLogado);

            Assert.AreNotEqual(artSubstituta.ArtSubstituicao.DataCadastro, MinValue);
        }

        [Test]
        public void Dada_Uma_Análise_De_Cargo_Função_Gerada_O_Usuário_De_Cadastro_Deve_Ser_Válida()
        {
            var artSubstituta = CriarUmaArtSubstituida(ETipoArt.CARGO__FUNÇÃO, true);

            artSubstituta = _service.GerarAnaliseDeSubstituicao(artSubstituta, _usuarioLogado);

            Assert.AreNotEqual(artSubstituta.ArtSubstituicao.UsuarioCadastroID, 0);
        }       
    }
}