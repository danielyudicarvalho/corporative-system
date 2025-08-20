namespace Test.Logic.Modules.Service.Reuniao.Pauta
{
    using Builders.Reuniao.Pauta;
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public partial class ReuniaoPautaServiceTest
    {
        [Test]
        public void Ao_Inserir_Item_Para_Pauta_E_Nao_Localizar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var pauta = _service.InserirItem(itemView, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Item_Em_Que_A_Pauta_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var pautaBD = PautaValidaParaMoverItemOuSubItem();
            pautaBD.ReuniaoValida = reuniao;
            pautaBD.ReuniaoValidaID = reuniao.ReuniaoID;
            pautaBD.Reunioes.Add(reuniao);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComProcessoAdministrativoID(1)
                .ComResumo("globo um")
                .Criar();

            var pauta = _service.InserirItem(itemView, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Item_Para_Pauta_E_Nao_Informar_Resumo_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaMoverItemOuSubItem);
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .Criar();

            var pauta = _service.InserirItem(itemView, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Item_Para_Pauta_E_Informar_Um_Resumo_Ja_Cadastrado_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaParaMoverItemOuSubItem());
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComResumo(PautaValidaParaMoverItemOuSubItem().ItensAtivos.First().Resumo)
                .Criar();

            var pauta = _service.InserirItem(itemView, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Item_Para_Pauta_E_Informar_Um_ProcessoAdmDocumentoID_Ja_Cadastrado_Retornar_Quebra_De_Regra()
        {
            var pautaBD = PautaValidaParaMoverItemOuSubItem();
            pautaBD.ItensAtivos.First().ProcessoAdmDocumentoID = 1;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComProcessoAdmDocumentoID(1)
                .ComResumo("globo um")
                .Criar();

            var pauta = _service.InserirItem(itemView, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Item_Para_Pauta_E_Informar_Um_ProcessoAdministrativoID_Ja_Cadastrado_Retornar_Quebra_De_Regra()
        {
            var pautaBD = PautaValidaParaMoverItemOuSubItem();
            pautaBD.ItensAtivos.First().ProcessoAdministrativoID = 1;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComProcessoAdministrativoID(1)
                .ComResumo("globo um")
                .Criar();

            var pauta = _service.InserirItem(itemView, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Item_Para_Pauta_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var pautaBD = PautaValidaParaMoverItemOuSubItem();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComProcessoAdministrativoID(1)
                .ComResumo("globo um")
                .Criar();

            var pauta = _service.InserirItem(itemView, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Item_Para_Pauta_O_Mesmo_Deve_Ser_Adicionado_Como_Ativo_E_Corresponder_As_Informacoes()
        {
            var pautaBD = PautaValidaParaMoverItemOuSubItem();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComProcessoAdministrativoID(1)
                .ComResumo("globo um")
                .Criar();

            var pauta = _service.InserirItem(itemView, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(itemView.Resumo, pauta.ItensAtivos.Last().Resumo);
            Assert.AreEqual(itemView.ProcessoAdministrativoID, pauta.ItensAtivos.Last().ProcessoAdministrativoID);
            Assert.AreEqual(ESituacaoReuniaoPautaItem.ATIVO, pauta.ItensAtivos.Last().SituacaoValorID);
            Assert.AreEqual(Today, pauta.ItensAtivos.Last().DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.ItensAtivos.Last().UsuarioCadastroID);
            Assert.AreEqual(1, pauta.ItensAtivos.Last().Nivel);
        }

        [Test]
        public void Ao_Inserir_Item_Para_Pauta_E_O_Mesmo_For_Um_Item_O_Seu_Nivel_Deve_Ser_Um()
        {
            var pautaBD = PautaValidaParaMoverItemOuSubItem();
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComProcessoAdministrativoID(1)
                .ComResumo("globo um")
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);

            var pauta = _service.InserirItem(itemView, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(1, pauta.ItensAtivos.Last().Nivel);
        }

        [Test]
        public void Ao_Inserir_Item_Para_Pauta_E_O_Mesmo_For_Um_Item_A_Sua_Ordem_Deve_Corresponder_A_Maior_Ordem_Dos_Itens_Sem_Pais()
        {
            var pautaBD = PautaValidaParaMoverItemOuSubItem();
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComProcessoAdministrativoID(1)
                .ComResumo("globo um")
                .Criar();
            var ordem = pautaBD.ItensAtivos.Where(x => !x.ReuniaoPautaItemPaiID.HasValue).Max(x => x.Ordem) + 1;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);

            var pauta = _service.InserirItem(itemView, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordem, pauta.ItensAtivos.Last().Ordem);
        }

        [Test]
        public void Ao_Inserir_Item_Para_Pauta_E_O_Mesmo_For_Um_Item_A_Sua_Ordem_Completa_Deve_Corresponder_A_Maior_Ordem_Dos_Itens_Sem_Pais()
        {
            var pautaBD = PautaValidaParaMoverItemOuSubItem();
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComProcessoAdministrativoID(1)
                .ComResumo("globo um")
                .Criar();
            var ordemCompleta = $"{pautaBD.ItensAtivos.Where(x => !x.ReuniaoPautaItemPaiID.HasValue).Max(x => x.Ordem) + 1}";
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);

            var pauta = _service.InserirItem(itemView, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemCompleta, pauta.ItensAtivos.Last().OrdemCompleta);
        }

        [Test]
        public void Ao_Inserir_Item_Para_Pauta_E_O_Mesmo_For_Um_Sub_Item_O_Seu_Nivel_Deve_Corresponder_Ao_Incremento_Do_Pai()
        {
            var pautaBD = PautaValidaParaMoverItemOuSubItem();
            var itemPai = pautaBD.Itens.First(i => i.ReuniaoPautaItemID == _reuniaoPautaItemPaiID);
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComReuniaoPautaItemPai(itemPai)
                .ComProcessoAdministrativoID(1)
                .ComResumo("globo um")
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);

            var pauta = _service.InserirItem(itemView, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(itemView.Resumo, pauta.ItensAtivos.Last().Resumo);
            Assert.AreEqual(itemView.ProcessoAdministrativoID, pauta.ItensAtivos.Last().ProcessoAdministrativoID);
            Assert.AreEqual(ESituacaoReuniaoPautaItem.ATIVO, pauta.ItensAtivos.Last().SituacaoValorID);
            Assert.AreEqual(Today, pauta.ItensAtivos.Last().DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.ItensAtivos.Last().UsuarioCadastroID);
            Assert.AreEqual(PautaValidaParaMoverItemOuSubItem().ItensAtivos.First(x => x.ReuniaoPautaItemID == itemPai.ReuniaoPautaItemID).Nivel + 1, pauta.ItensAtivos.Last().Nivel);
        }

        [Test]
        public void Ao_Inserir_Item_Para_Pauta_E_O_Mesmo_For_Um_Sub_Item_A_Sua_Ordem_Deve_Corresponder_A_Maior_Ordem_Dos_Filhos_Mais_Um()
        {
            var pautaBD = PautaValidaParaMoverItemOuSubItem();
            var itemPai = pautaBD.Itens.First(i => i.ReuniaoPautaItemID == _reuniaoPautaItemPaiID);
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComReuniaoPautaItemPai(itemPai)
                .ComProcessoAdministrativoID(1)
                .ComResumo("globo um")
                .Criar();
            var ordem = pautaBD.ItensAtivos.Where(x => x.ReuniaoPautaItemPaiID == itemPai.ReuniaoPautaItemID).Max(x => x.Ordem) + 1;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);

            var pauta = _service.InserirItem(itemView, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordem, pauta.ItensAtivos.Last().Ordem);
        }

        [Test]
        public void Ao_Inserir_Item_Para_Pauta_E_O_Mesmo_For_Um_Sub_Item_A_Sua_Ordem_Completa_Deve_Corresponder_As_Ordens_Dos_Seus_Pais_Concatenada_Com_Sua_Ordem()
        {
            var pautaBD = PautaValidaParaMoverItemOuSubItem();
            var itemPai = pautaBD.Itens.First(i => i.ReuniaoPautaItemID == _reuniaoPautaItemPaiID);
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComReuniaoPautaItemPai(itemPai)
                .ComProcessoAdministrativoID(1)
                .ComResumo("globo um")
                .Criar();
            var ordemCompleta = $"{itemPai.Ordem}.{pautaBD.ItensAtivos.Where(x => x.ReuniaoPautaItemPaiID == itemPai.ReuniaoPautaItemID).Max(x => x.Ordem) + 1}";
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);

            var pauta = _service.InserirItem(itemView, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemCompleta, pauta.ItensAtivos.Last().OrdemCompleta);
        }
    }
}