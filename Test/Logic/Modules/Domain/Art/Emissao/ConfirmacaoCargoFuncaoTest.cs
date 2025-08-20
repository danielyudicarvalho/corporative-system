namespace Test.Logic.Modules.Domain.Art.Emissao
{
    using Builders.Art;
    using Builders.Cadastro.PessoaJuridica;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Seja_De_Cargo_Função_E_O_Contratante_Seja_Órgão_Governamental_E_Não_Tenha_Informado_Se_Concorda_Com_O_Decreto_5296_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtCargoFuncaoValidaParaConfirmarEmissao();
            var contratanteOrgaoGovernamental = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComTipoEmpresa(ETipoEmpresa.Órgão_Governamental)
                .Criar();
            art.Decreto5296 = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), contratanteOrgaoGovernamental, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Seja_De_Cargo_Função_E_O_Contratante_Seja_Órgão_Governamental_E_Tenha_Informado_Que_Não_Concorda_Com_O_Decreto_5296_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtCargoFuncaoValidaParaConfirmarEmissao();
            var contratanteOrgaoGovernamental = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComTipoEmpresa(ETipoEmpresa.Órgão_Governamental)
                .Criar();
            art.Decreto5296 = false;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), contratanteOrgaoGovernamental, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Seja_De_Cargo_Função_E_O_Tipo_Do_Vinculo_Seja_Empregado_Público_E_Não_Tenha_Informado_Se_Concorda_Com_O_Decreto_5296_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtCargoFuncaoValidaParaConfirmarEmissao();
            art.Contratantes.First().VinculoContratual.TipoVinculoValorID = ETipoVinculo.EMPREGADO_PÚBLICO;
            art.Decreto5296 = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Seja_De_Cargo_Função_E_O_Tipo_Do_Vinculo_Seja_Empregado_Público_E_Tenha_Informado_Que_Não_Concorda_Com_O_Decreto_5296_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtCargoFuncaoValidaParaConfirmarEmissao();
            art.Contratantes.First().VinculoContratual.TipoVinculoValorID = ETipoVinculo.EMPREGADO_PÚBLICO;
            art.Decreto5296 = false;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Seja_De_Cargo_Função_E_O_Tipo_Do_Vinculo_Seja_Servidor_Público_E_Não_Tenha_Informado_Se_Concorda_Com_O_Decreto_5296_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtCargoFuncaoValidaParaConfirmarEmissao();
            art.Contratantes.First().VinculoContratual.TipoVinculoValorID = ETipoVinculo.SERVIDOR_PÚBLICO;
            art.Decreto5296 = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Seja_De_Cargo_Função_E_O_Tipo_Do_Vinculo_Seja_Servidor_Público_E_Tenha_Informado_Que_Não_Concorda_Com_O_Decreto_5296_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtCargoFuncaoValidaParaConfirmarEmissao();
            art.Contratantes.First().VinculoContratual.TipoVinculoValorID = ETipoVinculo.SERVIDOR_PÚBLICO;
            art.Decreto5296 = false;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Cargo_Função_E_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtCargoFuncaoValidaParaConfirmarEmissao();

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        private Art ArtCargoFuncaoValidaParaConfirmarEmissao()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            var cargoFuncao = VinculoContratualBuilder
                .CriarUmaNovaArtDeCargoFuncao()
                .ComDataInicio(Today)
                .ComDesignacaoCargoFuncao("Teste")
                .ComPrevisaoTermino(Today.AddYears(5))
                .ComTipoVinculo(ETipoVinculo.EMPREGADO)
                .ComUnidadeAdministrativaID(5)
                .ComEnderecoArt(art.Contratantes.First().EnderecoArt)
                .Criar();
            art.Contratantes.First().VinculoContratual = cargoFuncao;
            cargoFuncao.ContratanteArt = art.Contratantes.First();
            art.ConfigurarCamposConclusao(_numeroArt, _usuarioLogado.UsuarioID);
            return art;
        }
    }
}