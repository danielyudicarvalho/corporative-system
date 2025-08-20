namespace Test.Logic.Modules.Domain.Art.Atividade
{
    using Builders.Art;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;

    [TestFixture]
    public class AtividadeTecnicaArtTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_AtividadeArtID_Nao_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.AtividadeArtID = 0;

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_Atividade_Nao_Possui_Codigo_CONFEA_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.AtividadeArt.CodigoCONFEA = null;

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_UnidadeMedidaAtividadeArtID_Nao_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.UnidadeMedidaAtividadeArtID = 0;

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_UnidadeMedidaAtividade_Nao_Possuir_Codigo_Do_CONFEA_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.UnidadeMedidaAtividadeArt.CodigoCONFEA = null;

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_Obra_E_Servico_E_NivelOperacaoArtID_Nao_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.NivelOperacaoArtID = 0;

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_Obra_E_Servico_E_NivelOperacao_Nao_Possuir_Codigo_Do_CONFEA_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.NivelOperacaoArt.CodigoCONFEA = null;

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_Obra_E_Servico_E_TipoObraServicoArtID_Nao_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.TipoObraServicoArtID = 0;

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_Multipla_Mensal_E_NivelOperacaoArtID_Nao_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.Art.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;
            atividade.NivelOperacaoArtID = null;

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_Multipla_Mensal_E_TipoObraServicoArtID_Nao_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.Art.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;
            atividade.TipoObraServicoArtID = null;

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_Cargo_E_Funcao_E_Quantidade_Nao_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.Art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            atividade.Quantidade = null;

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_OBRA_SERVICO_E_Quantidade_Nao_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.Art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;
            atividade.Quantidade = null;

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_MULTIPLA_MENSAL_E_Quantidade_Nao_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.Art.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;
            atividade.Quantidade = null;

            Assert.True(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_OBRA_SERVICO_E_CubAtividadeTipoObraServicoArtID_Foi_Informada_E_A_Unidade_Nao_E_Metro_Quadrado_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.Art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;
            atividade.UnidadeMedidaAtividadeArtID = EUnidadeAtividadeArt.hectare.ToInt32();
            atividade.CubAtividadeTipoObraServicoArtID = 10;

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_OBRA_SERVICO_E_CubAtividadeTipoObraServicoArtID_Foi_Informada_E_A_Unidade_É_Metro_Quadrado_Não_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.Art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;
            atividade.UnidadeMedidaAtividadeArtID = EUnidadeAtividadeArt.METRO_QUADRADO.ToInt32();
            atividade.CubAtividadeTipoObraServicoArtID = 10;

            Assert.True(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_OBRA_SERVICO_E_CubAtividadeTipoObraServicoArtID_Foi_Informada_E_A_Unidade_É_metro_quadrado_Não_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.Art.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;
            atividade.UnidadeMedidaAtividadeArtID = EUnidadeAtividadeArt.metro_quadrado.ToInt32();
            atividade.CubAtividadeTipoObraServicoArtID = 10;

            Assert.True(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_OBRA_SERVICO_E_Informar_A_Obra_Ou_Servico_Que_Possua_Complemento_E_Nao_Informala_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.TipoObraServicoComplementoArtID = 0;
            atividade.TipoObraServicoArt.TipoObraServicoArtFilhos.Add(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtPaiID(4)
                .ComTipoObraServicoArtID(6)
                .ComDescricao("Complemento")
                .Criar());

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_OBRA_SERVICO_E_Informar_A_Obra_Ou_Servico_Que_Possua_Complemento_E_Nao_Possuir_Codigo_Do_CONFEA_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.TipoObraServicoComplementoArtID = 6;
            atividade.TipoObraServicoArtComplemento = TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtPaiID(4)
                .ComTipoObraServicoArtID(6)
                .ComDescricao("Complemento")
                .Criar();
            atividade.TipoObraServicoArt.TipoObraServicoArtFilhos.Add(atividade.TipoObraServicoArtComplemento);

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_OBRA_SERVICO_E_Informar_A_Obra_Ou_Servico_Que_Possua_Complemento_E_O_Mesmo_Nao_For_Da_Obra_Servico_Retornar_Quebra_De_Regra()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.TipoObraServicoComplementoArtID = 6;
            atividade.TipoObraServicoArtComplemento = TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtPaiID(66)
                .ComTipoObraServicoArtID(6)
                .ComCONFEAID(9)
                .ComDescricao("Complemento")
                .Criar();
            atividade.TipoObraServicoArt.TipoObraServicoArtFilhos.Add(atividade.TipoObraServicoArtComplemento);

            Assert.False(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_OBRA_SERVICO_E_Informar_A_Obra_Ou_Servico_Que_Possua_Complemento_E_Informar_O_Mesmo_Retornar_Sucesso()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.TipoObraServicoComplementoArtID = 6;
            atividade.TipoObraServicoArtComplemento = TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtPaiID(4)
                .ComTipoObraServicoArtID(6)
                .ComCONFEAID(9898)
                .ComDescricao("Complemento")
                .Criar();
            atividade.TipoObraServicoArt.TipoObraServicoArtFilhos.Add(atividade.TipoObraServicoArtComplemento);

            Assert.True(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_Cargo_Funcao_E_NivelOperacaoArtID_Nao_Foi_Informada_Retornar_Sucesso()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.Art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            atividade.NivelOperacaoArtID = null;

            Assert.True(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Tipo_Da_Art_For_Cargo_Funcao_E_TipoObraServicoArtID_Nao_Foi_Informada_Retornar_Sucesso()
        {
            var atividade = AtividadeTecnicaValida();
            atividade.Art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            atividade.TipoObraServicoArtID = null;

            Assert.True(atividade.EstadoValido(), atividade.ObterMensagensPorExtenso());

        }

        private AtividadeTecnicaArt AtividadeTecnicaValida()
        {
            return AtividadeTecnicaArtBuilder
                .CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArt(AtividadeArtBuilder
                    .CriarUmaNovaAtividadeArt()
                    .ComAtividadeArtID(2)
                    .ComCodigoCONFEA(2)
                    .Criar())
                .ComUnidadeMedidaAtividadeArt(UnidadeAtividadeArtBuilder
                    .CriarUmaNovaUnidadeAtividadeArt()
                    .ComCodigoCONFEA(5)
                    .ComUnidadeAtividadeArtID(1)
                    .Criar())
                .ComTipoObraServicoArt(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                    .ComTipoObraServicoArtID(4)
                    .ComCodigoCONFEA("1224545")
                    .ComCONFEAID(5)
                    .ComDescricao("Obra")
                    .Criar())
                .ComNivelOperacaoArt(new NivelOperacaoArt { NivelOperacaoArtID = 9, CodigoCONFEA = 9 })
                .ComQuantidade(66)
                .ComArt(ArtBuilder
                    .CriarUmaNovaArt()
                    .ComArtID(4)
                    .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                    .Criar())
                .Criar();

        }
    }
}