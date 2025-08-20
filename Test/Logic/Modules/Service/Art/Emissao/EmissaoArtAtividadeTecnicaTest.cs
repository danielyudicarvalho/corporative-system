namespace Test.Logic.Modules.Service.Art.Emissao
{
    using Commons.Util;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Art;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Art;
    public partial class EmissaoArtTest
    {
        [Test]
        public void Ao_Informar_A_Atividade_Tecnica_E_Nao_Encontrar_A_ART_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var art = service.AdicionarAtividade(AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Atividade_Tecnica_E_A_ART_Nao_For_Do_Profissional_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtAtividadeValida();
            artBD.ProfissionalID = 8;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.AdicionarAtividade(AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Atividade_Tecnica_E_A_ART_Nao_Estiver_Pendente_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtAtividadeValida();
            artBD.SituacaoValorID = ESituacaoART.ATIVA;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.AdicionarAtividade(AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Atividade_Tecnica_E_A_Atividade_Informada_Ja_Foi_Cadastrada_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtAtividadeValida();

            var tela = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArtID(2)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComNivelOperacaoArtID(9)
                .ComQuantidade(66)
                .ComArtID(4)
                .Criar();

            artBD.AtividadesTecnicas.Add(tela);

            tipoObraServicoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                    .ComTipoObraServicoArtID(4)
                    .ComDescricao("Obra")
                    .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.AdicionarAtividade(tela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Atividade_Tecnica_Para_ART_De_Cargo_E_Funcao_E_A_Atividade_Informada_Ja_Foi_Cadastrada_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtAtividadeValida();
            artBD.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            var tela = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArtID(2)
                .ComQuantidade(1)
                .ComUnidadeMedidaAtividadeArtID(5)
                .Criar();

            artBD.AtividadesTecnicas.Add(AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(1)
                .ComAtividadeArtID(2)
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.AdicionarAtividade(tela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Atividade_Tecnica_E_A_Atividade_E_O_Estado_Nao_Estiver_Valido_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtAtividadeValida();

            var tela = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComNivelOperacaoArtID(9)
                .ComQuantidade(66)
                .ComArtID(4)
                .Criar();

            tipoObraServicoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(4)
                .ComDescricao("Obra")
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.AdicionarAtividade(tela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Atividade_Tecnica_Para_Art__Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var artBD = ObterArtAtividadeValida();
            var tela = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArtID(5)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComNivelOperacaoArtID(9)
                .ComQuantidade(66)
                .ComArtID(4)
                .Criar();

            tipoObraServicoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(4)
                .ComDescricao("Obra")
                .ComCONFEAID(6)
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            atividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(2)
                .ComCodigoCONFEA(2)
                .Criar());

            nivelOperacaoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(new NivelOperacaoArt { NivelOperacaoArtID = 9, CodigoCONFEA = 9 });
            unidadeAtividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComCodigoCONFEA(5)
                .ComUnidadeAtividadeArtID(1)
                .Criar());

            var art = service.AdicionarAtividade(tela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            
        }
        [Test]
        public void Ao_Informar_A_Atividade_Tecnica_De_Art_De_Obra_E_Servico_O_Passo_Atual_De_Ser_Passo_5________Atividade_Técnica()
        {
            var artBD = ObterArtAtividadeValida();
            var tela = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArtID(5)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComNivelOperacaoArtID(9)
                .ComQuantidade(66)
                .ComArtID(4)
                .Criar();
            tipoObraServicoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(4)
                .ComDescricao("Obra")
                .ComCONFEAID(6)
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            atividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(2)
                .ComCodigoCONFEA(2)
                .Criar());

            nivelOperacaoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(new NivelOperacaoArt { NivelOperacaoArtID = 9, CodigoCONFEA = 9 });
            unidadeAtividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComCodigoCONFEA(5)
                .ComUnidadeAtividadeArtID(1)
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.AdicionarAtividade(tela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoArtObraServico.Passo_5________Atividade_Técnica.ToInt32(), art.PassoAtual);
            Assert.AreEqual(EPassoArtObraServico.Passo_5________Atividade_Técnica.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Ao_Informar_A_Atividade_Tecnica_De_Art_De_MULTIPLA_MENSAL_O_Passo_Atual_De_Ser_Passo_2________Atividade_Técnica()
        {
            var artBD = ObterArtAtividadeValida();
            artBD.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;

            var tela = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArtID(5)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComNivelOperacaoArtID(9)
                .ComQuantidade(66)
                .ComArtID(4)
                .Criar();

            tipoObraServicoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(4)
                .ComDescricao("Obra")
                .ComCONFEAID(6)
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            atividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(2)
                .ComCodigoCONFEA(2)
                .Criar());

            nivelOperacaoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(new NivelOperacaoArt { NivelOperacaoArtID = 9, CodigoCONFEA = 9 });
            unidadeAtividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComCodigoCONFEA(5)
                .ComUnidadeAtividadeArtID(1)
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.AdicionarAtividade(tela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_2________Atividade_Técnica.ToInt32(), art.PassoAtual);
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_2________Atividade_Técnica.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Ao_Informar_A_Atividade_Tecnica_De_Art_De_CARGO__FUNÇÃO_O_Passo_Atual_De_Ser_Passo_3________Atividade_Técnica()
        {
            var artBD = ObterArtAtividadeValida();
            artBD.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            var tela = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArtID(5)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComNivelOperacaoArtID(9)
                .ComQuantidade(66)
                .ComArtID(4)
                .Criar();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            atividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(2)
                .ComCodigoCONFEA(2)
                .Criar());

            nivelOperacaoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(new NivelOperacaoArt { NivelOperacaoArtID = 9, CodigoCONFEA = 9 });
            unidadeAtividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComCodigoCONFEA(5)
                .ComUnidadeAtividadeArtID(1)
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.AdicionarAtividade(tela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_3________Atividade_Técnica.ToInt32(), art.PassoAtual);
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_3________Atividade_Técnica.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Ao_Editar_Atividade_Tecnica_E_Nao_Encontrar_A_ART_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var art = service.EditarAtividade(AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_A_Atividade_Tecnica_E_A_ART_Nao_For_Do_Profissional_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtAtividadeValida();
            artBD.ProfissionalID = 8;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.EditarAtividade(AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_A_Atividade_Tecnica_E_A_ART_Nao_Estiver_Pendente_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtAtividadeValida();
            artBD.SituacaoValorID = ESituacaoART.ATIVA;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.EditarAtividade(AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_A_Atividade_Tecnica_E_A_Atividade_Informada_Nao_For_Da_ART_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtAtividadeValida();

            var tela = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(8)
                .ComAtividadeArtID(2)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComNivelOperacaoArtID(9)
                .ComQuantidade(66)
                .ComArtID(4)
                .Criar();


            tipoObraServicoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                    .ComTipoObraServicoArtID(4)
                    .ComDescricao("Obra")
                    .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.EditarAtividade(tela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Editar_A_Atividade_Tecnica_E_A_Atividade_Informada_Ja_Foi_Cadastrada_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtAtividadeValida();

            var tela = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(8)
                .ComAtividadeArtID(2)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComNivelOperacaoArtID(9)
                .ComQuantidade(66)
                .ComArtID(4)
                .Criar();

            var bd = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(8)
                .ComAtividadeArtID(2)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComNivelOperacaoArtID(1)
                .ComQuantidade(6)
                .ComArtID(4)
                .ComArt(artBD)
                .Criar();


            var bd2 = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(12)
                .ComAtividadeArtID(2)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComNivelOperacaoArtID(9)
                .ComQuantidade(66)
                .ComArtID(4)
                .ComArt(artBD)
                .Criar();

            artBD.AtividadesTecnicas.Add(bd);
            artBD.AtividadesTecnicas.Add(bd2);

            tipoObraServicoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                    .ComTipoObraServicoArtID(4)
                    .ComDescricao("Obra")
                    .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.EditarAtividade(tela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Editar_A_Atividade_Tecnica_E_A_Atividade_E_O_Estado_Nao_Estiver_Valido_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtAtividadeValida();

            var tela = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(8)
                .ComAtividadeArtID(2)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComQuantidade(66)
                .ComArtID(4)
                .Criar();

            var bd = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(8)
                .ComAtividadeArtID(2)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComNivelOperacaoArtID(1)
                .ComQuantidade(6)
                .ComArtID(4)
                .ComArt(artBD)
                .Criar();

            artBD.AtividadesTecnicas.Add(bd);
            tipoObraServicoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(4)
                .ComDescricao("Obra")
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.EditarAtividade(tela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_A_Atividade_Tecnica_Para_Art__Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var artBD = ObterArtAtividadeValida();

            var tela = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(8)
                .ComAtividadeArtID(2)
                .ComNivelOperacaoArtID(3)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComQuantidade(66)
                .ComArtID(4)
                .Criar();

            var bd = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(8)
                .ComAtividadeArtID(2)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComNivelOperacaoArtID(1)
                .ComQuantidade(6)
                .ComArtID(4)
                .ComArt(artBD)
                .Criar();

            artBD.AtividadesTecnicas.Add(bd);

            tipoObraServicoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(4)
                .ComDescricao("Obra")
                .ComCONFEAID(6)
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            atividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(2)
                .ComCodigoCONFEA(2)
                .Criar());

            nivelOperacaoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(new NivelOperacaoArt { NivelOperacaoArtID = 9, CodigoCONFEA = 9 });
            unidadeAtividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComCodigoCONFEA(5)
                .ComUnidadeAtividadeArtID(1)
                .Criar());

            var art = service.EditarAtividade(tela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_A_Atividade_Tecnica_De_Art_De_Obra_E_Servico_O_Passo_Atual_De_Ser_Passo_5________Atividade_Técnica()
        {
            var artBD = ObterArtAtividadeValida();

            var tela = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(8)
                .ComAtividadeArtID(2)
                .ComNivelOperacaoArtID(3)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComQuantidade(66)
                .ComArtID(4)
                .Criar();

            var bd = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(8)
                .ComAtividadeArtID(2)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComNivelOperacaoArtID(1)
                .ComQuantidade(6)
                .ComArtID(4)
                .ComArt(artBD)
                .Criar();

            artBD.AtividadesTecnicas.Add(bd);

            tipoObraServicoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(4)
                .ComDescricao("Obra")
                .ComCONFEAID(6)
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            atividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(2)
                .ComCodigoCONFEA(2)
                .Criar());

            nivelOperacaoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(new NivelOperacaoArt { NivelOperacaoArtID = 9, CodigoCONFEA = 9 });
            unidadeAtividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComCodigoCONFEA(5)
                .ComUnidadeAtividadeArtID(1)
                .Criar());

            var art = service.EditarAtividade(tela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoArtObraServico.Passo_5________Atividade_Técnica.ToInt32(), art.PassoAtual);
            Assert.AreEqual(EPassoArtObraServico.Passo_5________Atividade_Técnica.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Ao_Editar_A_Atividade_Tecnica_De_Art_De_MULTIPLA_MENSAL_O_Passo_Atual_De_Ser_Passo_2________Atividade_Técnica()
        {
            var artBD = ObterArtAtividadeValida();
            artBD.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;

            var tela = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(8)
                .ComAtividadeArtID(2)
                .ComNivelOperacaoArtID(3)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComArtID(4)
                .Criar();

            var bd = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(8)
                .ComAtividadeArtID(2)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComTipoObraServicoArtID(4)
                .ComNivelOperacaoArtID(1)
                .ComArtID(4)
                .ComArt(artBD)
                .Criar();

            artBD.AtividadesTecnicas.Add(bd);

            tipoObraServicoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(4)
                .ComDescricao("Obra")
                .ComCONFEAID(6)
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            atividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(2)
                .ComCodigoCONFEA(2)
                .Criar());

            nivelOperacaoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(new NivelOperacaoArt { NivelOperacaoArtID = 9, CodigoCONFEA = 9 });
            unidadeAtividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComCodigoCONFEA(5)
                .ComUnidadeAtividadeArtID(1)
                .Criar());

            var art = service.EditarAtividade(tela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_2________Atividade_Técnica.ToInt32(), art.PassoAtual);
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_2________Atividade_Técnica.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Ao_Editar_A_Atividade_Tecnica_De_Art_De_CARGO__FUNCAO_O_Passo_Atual_De_Ser_Passo_3________Atividade_Técnica()
        {
            var artBD = ObterArtAtividadeValida();
            artBD.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            var tela = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(8)
                .ComAtividadeArtID(2)
                .ComNivelOperacaoArtID(3)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComQuantidade(1)
                .ComArtID(4)
                .Criar();

            var bd = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeTecnicaArtID(8)
                .ComAtividadeArtID(2)
                .ComUnidadeMedidaAtividadeArtID(1)
                .ComNivelOperacaoArtID(1)
                .ComArtID(4)
                .ComQuantidade(6)
                .ComArt(artBD)
                .Criar();

            artBD.AtividadesTecnicas.Add(bd);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            atividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(2)
                .ComCodigoCONFEA(2)
                .Criar());

            nivelOperacaoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(new NivelOperacaoArt { NivelOperacaoArtID = 9, CodigoCONFEA = 9 });
            unidadeAtividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComCodigoCONFEA(5)
                .ComUnidadeAtividadeArtID(1)
                .Criar());

            var art = service.EditarAtividade(tela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_3________Atividade_Técnica.ToInt32(), art.PassoAtual);
            Assert.AreEqual(EPassoArtCargoFuncao.Passo_3________Atividade_Técnica.Descricao(), art.PassoAtualDescricao);
        }
        
        private Art ObterArtAtividadeValida()
        {
            return ArtBuilder.CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.PENDENTE)
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .ComProfissional(ProfissionalSistemaValido())
                .Criar();
        }

    }
}
