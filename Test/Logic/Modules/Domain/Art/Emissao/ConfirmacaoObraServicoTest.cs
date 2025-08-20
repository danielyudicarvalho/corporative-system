namespace Test.Logic.Modules.Domain.Art.Emissao
{
    using Builders.Art;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Emissão_Em_Que_A_ART_Seja_De_Obra_Serviço_E_O_Tipo_Da_Participação_Técnica_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.TipoParticipacaoTecnicaValorID = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Obra_Serviço_E_Seja_Substituição_Do_Sistema_Legado_E_Tenha_Informado_O_Número_Do_Visto_Da_Empresa_Contratada_E_Não_Tenha_Informado_A_Razão_Social_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.SubstituicaoDoSistemaLegado = true;
            art.NumeroVistoEmpresaContratada = "123456";
            art.RazaoSocialEmpresaContratada = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Obra_Serviço_E_Seja_Substituição_Do_Sistema_Legado_E_Tenha_Informado_O_Número_Do_Registro_Da_Empresa_Contratada_E_Não_Tenha_Informado_A_Razão_Social_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.SubstituicaoDoSistemaLegado = true;
            art.NumeroRegistroEmpresaContratada = "123456";
            art.RazaoSocialEmpresaContratada = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Obra_Serviço_E_Seja_Substituição_Do_Sistema_Legado_E_Tenha_Informado_O_Nome_Da_Empresa_Contratada_E_Não_Tenha_Informado_A_Razão_Social_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.SubstituicaoDoSistemaLegado = true;
            art.NomeEmpresaContratada = "123456";
            art.RazaoSocialEmpresaContratada = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Obra_Serviço_E_Seja_Substituição_Do_Sistema_Legado_E_Tenha_Informado_O_CNPJ_Da_Empresa_Contratada_E_Não_Tenha_Informado_A_Razão_Social_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.SubstituicaoDoSistemaLegado = true;
            art.CnpjEmpresaContratada = "39965759000144";
            art.RazaoSocialEmpresaContratada = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Obra_Serviço_E_Seja_Substituição_Do_Sistema_Legado_E_Tenha_Informado_O_CNPJ_Da_Empresa_Contratada_E_Não_Tenha_Informado_O_Número_Do_Registro_E_Nem_O_Do_Visto_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.SubstituicaoDoSistemaLegado = true;
            art.CnpjEmpresaContratada = "39965759000144";
            art.RazaoSocialEmpresaContratada = "Razão Social";
            art.NumeroRegistroEmpresaContratada = null;
            art.NumeroVistoEmpresaContratada = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Obra_Serviço_E_Não_Tenha_Informado_Se_Possui_Contratos_De_Sub_Empreitada_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();
            art.PossuiContratosSubEmpreitada = null;

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Confirmar_Em_Que_A_ART_Seja_De_Obra_Serviço_E_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValidaParaConfirmarEmissao();

            art.VerificaSePodeConfirmarEmissao(ReferenciaCalculoCub(), null, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        private Art ArtObraServicoValidaParaConfirmarEmissao()
        {
            var art = ArtValidaParaConfirmarEmissao();
            art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;
            art.PossuiContratosSubEmpreitada = true;
            art.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.INDIVIDUAL;
            var obraServicoArt = ObraServicoArtBuilder
                .CriarUmaNovaObraServico()
                .ComNumeroContrato("123456")
                .ComCustoObraValorContrato(1000)
                .ComDataCelebracaoContrato(Today.AddDays(-10))
                .ComDataInicio(Today.AddDays(-9))
                .ComPrevisaoTermino(Today)
                .ComFinalidade("Finalidade")
                .ComNomeProprietario("Nome Proprietário")
                .ComCpfCnpjProprietario("63378735643")
                .ComTipoProprietario(ETipoContratante.PESSOA_FÍSICA)
                .AdicionarEndereco(art.Contratantes.First().EnderecoArt)
                .Criar();
            art.Contratantes.First().ObraServicoArt = obraServicoArt;
            obraServicoArt.ContratanteArt = art.Contratantes.First();
            art.ConfigurarCamposConclusao(_numeroArt, _usuarioLogado.UsuarioID);
            return art;
        }
    }
}