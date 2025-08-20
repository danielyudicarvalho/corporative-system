namespace Test.Logic.Modules.Service.DividaAtiva.TermoConfissao
{
    using Builders.Cadastro;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using global::Domain.Logic.Entities.Galera.Financeiro;
    using global::Domain.Logic.Entities.Poco.DividaAtiva;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaTermoConfissaoNovoServiceTest
    {
        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_O_Número_Do_Protocolo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            dividaAtivaTermoConfissaoTela.NumeroProtocolo = null;
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_O_Valor_Do_Termo_De_Confissão_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            dividaAtivaTermoConfissaoTela.ValorTermoConfissao = null;
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_A_Data_Da_Celebração_Do_Termo_De_Confissão_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            dividaAtivaTermoConfissaoTela.DataCelebracaoTermoConfissao = null;
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_A_Data_Da_Celebração_Do_Termo_De_Confissão_Seja_Futura_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            dividaAtivaTermoConfissaoTela.DataCelebracaoTermoConfissao = Today.AddDays(1);
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_A_Quantidade_De_Parcelas_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            dividaAtivaTermoConfissaoTela.QuantidadeParcelas = null;
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_Nenhuma_Parcela_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            dividaAtivaTermoConfissaoTela.ParcelasSistemaLegado.Clear();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_O_Número_Da_Parcela_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            dividaAtivaTermoConfissaoTela.ParcelasSistemaLegado.First().NumeroParcela = 0;
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_O_Nosso_Número_Da_Parcela_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            dividaAtivaTermoConfissaoTela.ParcelasSistemaLegado.First().NossoNumeroParcela = null;
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_O_Nosso_Número_Da_Parcela_Não_Seja_De_Boleto_Do_Sistema_ECrea_Nem_Do_Legado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns((Boleto)null);
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((BoletoGaleraPoco)null).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(DividaAtivaTermoConfissaoSistemaLegadoTela(), usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_O_Boleto_Do_Sistema_Legado_Não_Seja_Do_Interessado_Da_Dívida_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var boleto = BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado());
            boleto.Cpf = dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj + "9";
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boleto).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(DividaAtivaTermoConfissaoSistemaLegadoTela(), usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_O_Boleto_Do_Sistema_ECrea_Não_Seja_Do_Interessado_Da_Dívida_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var boleto = BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado());
            boleto.PagadorPessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("999999999")
                .ComNome("Teste")
                .ComPessoaID(159786)
                .Criar();
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(boleto);
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(DividaAtivaTermoConfissaoSistemaLegadoTela(), usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_As_Parcelas_Estejam_Duplicadas_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            dividaAtivaTermoConfissaoTela.ParcelasSistemaLegado.ToList().ForEach(parcela => parcela.NumeroParcela = 1);
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_O_Vencimento_Da_Parcela_Posterior_Seja_Menor_Que_Da_Anterior_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var boleto = BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado());
            var boletoSistemaLegado = BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado());
            boleto.DataVencimento = (boletoSistemaLegado.Vencimento ?? Today).AddDays(-1);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(boleto);
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boletoSistemaLegado).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(DividaAtivaTermoConfissaoSistemaLegadoTela(), usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_O_Número_Do_Protocolo_Já_Exista_Para_Um_Termo_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(true);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_Seja_Informado_Processos_Em_Fases_Diferentes_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaExecucaoFiscal = DividaAtivaValida(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Executiva, ETipoCobrancaDividaAtiva.Execução_Fiscal);
            var dividaAtivaCartaCobrancaAdm = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaExecucaoFiscal, dividaAtivaCartaCobrancaAdm }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobrancaAdm.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobrancaAdm.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Em_Que_Seja_Informado_Mais_De_Um_Processo_Em_Fase_Executiva_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaExecucaoFiscal = DividaAtivaValida(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Executiva, ETipoCobrancaDividaAtiva.Execução_Fiscal);
            var dividaAtivaExecucaoFiscal2 = DividaAtivaValida(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Executiva, ETipoCobrancaDividaAtiva.Execução_Fiscal);
            dividaAtivaExecucaoFiscal2.DividaAtivaCobrancaValida.ExecucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID++;
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaExecucaoFiscal, dividaAtivaExecucaoFiscal2 }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaExecucaoFiscal.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaExecucaoFiscal.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_Os_Campos_CpfCnpj_Nome_PessoaID_Do_Termo_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Interessado_Do_Processo_Administrativo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(dividaAtivaTermoConfissao.CpfCnpjInteressado));
            Assert.False(string.IsNullOrWhiteSpace(dividaAtivaTermoConfissao.NomeInteressado));
            Assert.AreNotEqual(0, dividaAtivaTermoConfissao.PessoaInteressadoID);
            Assert.AreEqual(dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaTermoConfissao.CpfCnpjInteressado);
            Assert.AreEqual(dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaTermoConfissao.NomeInteressado);
            Assert.AreEqual(dividaAtivaCartaCobranca.ObterInteressado().PessoaID, dividaAtivaTermoConfissao.PessoaInteressadoID);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_Em_Que_Possua_Parcela_Ativa_Com_Boleto_Do_ECrea_Vazio_As_Mesmas_Devem_Possuir_Nosso_Número()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.Any(p => p.Boleto == null));
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.Where(p => p.Boleto == null).All(p => p.ParcelaDoSistemaLegado));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_Em_Que_Possua_Parcela_Ativa_Com_Boleto_Do_ECrea_Os_Mesmos_Devem_Ser_Marcados_Para_Não_Permitir_Segunda_Via_Pela_Manutenção_De_Boleto()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.Any(p => p.Boleto != null));
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.Where(p => p.Boleto != null).All(p => p.Boleto.BloqueiaSegundaViaManutencao));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_O_Termo_Deve_Ter_Histórico_Com_A_Situação_Ativo_E_Com_Ação_Novo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.Historicos.Any(h => h.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.ATIVO && h.AcaoValorID == EAcaoDividaAtivaTermoConfissao.Novo));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_O_Termo_Deve_Ter_Parcelas_Ativas()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.Any());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_A_Situação_Do_Termo_Deve_Ser_Ativo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaTermoConfissao.ATIVO, dividaAtivaTermoConfissao.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_O_Total_De_Parcelas_Do_Termo_Deve_Ser_O_Total_De_Parcelas_Ativas()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaTermoConfissao.ParcelasAtivas.Count(), dividaAtivaTermoConfissao.QuantidadeParcela);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_O_Total_De_Parcelas_Pagas_Do_Termo_Deve_Ser_O_Total_De_Parcelas_Ativas_Pagas()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaTermoConfissao.ParcelasAtivas.Count(p => p.ParcelaEstaPaga), dividaAtivaTermoConfissao.TotalParcelasPagas);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_O_Número_Do_Termo_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(dividaAtivaTermoConfissao.Numero));
            Assert.AreEqual(dividaAtivaTermoConfissaoTela.NumeroProtocolo, dividaAtivaTermoConfissao.Numero);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_O_Valor_Do_Termo_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaTermoConfissaoTela.ValorTermoConfissao, dividaAtivaTermoConfissao.Valor);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_A_Quantidade_De_Parcelas_Do_Termo_Deve_Ser_O_Total_Informado_Pelo_Usuário()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaTermoConfissaoTela.QuantidadeParcelas, dividaAtivaTermoConfissao.QuantidadeParcela);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_A_Data_De_Emissão_Do_Termo_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaTermoConfissaoTela.DataCelebracaoTermoConfissao, dividaAtivaTermoConfissao.DataEmissao);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_O_Termo_Deve_Possuir_Memória_De_Cálculo_E_Os_Valores_Devem_Corresponder_Ao_Valor_Do_Termo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.MemoriaCalculo != null);
            Assert.AreEqual(dividaAtivaTermoConfissao.Valor, dividaAtivaTermoConfissao.MemoriaCalculo.ValorOriginal);
            Assert.AreEqual(dividaAtivaTermoConfissao.Valor, dividaAtivaTermoConfissao.MemoriaCalculo.ValorOriginal);
            Assert.AreEqual("Sem memória de cálculo", dividaAtivaTermoConfissao.MemoriaCalculo.Calculo);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_O_Termo_Deve_Possuir_Dívida_Ativa_Pagamento_Ativo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_O_Termo_Deve_Possuir_Dívida_Ativa_Pagamento_Ativo_Com_Termo_De_Confissão()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.DividaAtivaTermoConfissao != null));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_O_Termo_Deve_Possuir_Dívida_Ativa_Pagamento_Ativo_Com_Cobrança_Ativa_E_Deve_Corresponder_A_Cobrança_Válida_Da_Dívida_Ativa()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.Any()));
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.All(ca => ca.DividaAtivaCobrancaID == dividaAtivaCartaCobranca.DividaAtivaCobrancaValidaID)));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_Em_Que_Todas_As_Parcelas_Tenham_Sido_Pagas_A_Situação_Do_Pagamento_Das_Dívida_Devem_Ser_Pago()
        {
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var boleto = BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado());
            boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
            boleto.Guias.ToList().ForEach(guia =>
            {
                var movimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComValor(guia.Valor)
                    .ComDataPagamento(guia.DataVencimento)
                    .ComDataCredito(Now)
                    .ComGuia(guia)
                    .Criar();
                guia.Movimentos.Add(movimento);
            });
            var boletoSistemaLegado = BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado());
            boletoSistemaLegado.ValorPago = boletoSistemaLegado.Valor;
            boletoSistemaLegado.DataPagamento = boletoSistemaLegado.Vencimento;
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(boleto);
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(boletoSistemaLegado).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(DividaAtivaTermoConfissaoSistemaLegadoTela(), usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.All(ca => ca.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PAGO)));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_Em_Que_Todas_As_Parcelas_Não_Tenham_Sido_Pagas_A_Situação_Do_Pagamento_Das_Dívidas_Devem_Ser_Parcelado()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.All(ca => ca.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PARCELADO)));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_As_Dívidas_Devem_Possuir_Histórico_Com_A_Ação_Termo_De_Confissão_Gerado_E_Com_Pagamento_Preenchido()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.All(ca => ca.Cobranca.Dividas.All(d => d.Historicos.Any(h => h.AcaoValorID == EAcaoDividaAtiva.Termo_de_Confissão_de_Dívida_Gerado && h.ControlePagamento != null)))));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_Realizado_Em_Que_A_Cobrança_Válida_Possua_Cobrança_Em_Conta_Única_A_Mesma_Deve_Ser_Cancelada()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var tituloPagamento = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(1)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(300)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComTitulo(tituloPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.ControlesDePagamentos.Add(controlePagamento);
            dividaAtivaCartaCobranca.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaCartaCobranca.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaCartaCobranca.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.Any(cp => cp.Cobranca.ControlesDePagamentosCancelados.Any())));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Do_Sistema_Legado_De_Processo_Executivo_Realizado_Em_Que_A_Cobrança_Válida_Possua_Cobrança_Em_Conta_Única_A_Mesma_Deve_Ser_Cancelada()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoSistemaLegadoTela();
            var dividaAtivaExecucaoFiscal = DividaAtivaValida(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Executiva, ETipoCobrancaDividaAtiva.Execução_Fiscal);
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .AdicionarCobranca(dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida)
                .Criar();
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComDividaAtivaCobranca(dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida)
                .AdicionarCertidao(certidaoDividaAtiva)
                .Criar();
            dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida.ExecucaoFiscal = execucaoFiscal;
            var tituloPagamento = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(1)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(300)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComTitulo(tituloPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida.ControlesDePagamentos.Add(controlePagamento);
            dividaAtivaExecucaoFiscal.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaExecucaoFiscal }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            boletoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns((Boleto)null).Returns(BoletoParcela2SistemaCrea(dividaAtivaExecucaoFiscal.ObterInteressado()));
            boletoSistemaLegadoRepository.SetupSequence(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoParcela1SistemaLegado(dividaAtivaExecucaoFiscal.ObterInteressado())).Returns((BoletoGaleraPoco)null);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.Any(cp => cp.Cobranca.ControlesDePagamentosCancelados.Any())));
        }

        private GerarDividaAtivaTermoConfissaoPoco DividaAtivaTermoConfissaoSistemaLegadoTela()
        {
            var parcela1 = GerarDividaAtivaTermoConfissaoParcelaPocoBuilder
                .CriarUmaNovaGerarDividaAtivaTermoConfissaoParcelaPoco()
                .ComNumero(1)
                .ComNossoNumero("123456465465")
                .Criar();
            var parcela2 = GerarDividaAtivaTermoConfissaoParcelaPocoBuilder
                .CriarUmaNovaGerarDividaAtivaTermoConfissaoParcelaPoco()
                .ComNumero(2)
                .ComNossoNumero("2548455646548")
                .Criar();
            return GerarDividaAtivaTermoConfissaoPocoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoPoco()
                .AdicionarDividaAtivaID(10)
                .AdicionarDividaAtivaID(20)
                .ComNumeroProtocolo("1564325645500000006")
                .ComParcelamentoJaRealizado()
                .ComParcelamentoRealizadoNoSistemaLegado()
                .ComQuantidadeDeParcelas(2)
                .ComDataCelebracaoTermoConfissao(Today.AddDays(-60))
                .ComValorTermoConfissao(200)
                .AdicionarParcelasSistemaLegado(parcela1)
                .AdicionarParcelasSistemaLegado(parcela2)
                .Criar();
        }
        private BoletoGaleraPoco BoletoParcela1SistemaLegado(ProcessoAdmInteressado interessado)
        {
            return new BoletoGaleraPoco
            {
                NossoNumero = "147852369",
                Vencimento = Today.AddDays(-30),
                Valor = 100,
                Cpf = interessado.CpfCnpj
            };
        }
        private Boleto BoletoParcela2SistemaCrea(ProcessoAdmInteressado interessado)
        {
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComNumeroDeParcela(2)
                .ComDataVencimento(Today.AddDays(30))
                .ComValor(100)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComNossoNumero("369852147")
                .ComBoletoID(100)
                .ComPagadorPessoa(interessado.Pessoa)
                .ComDataVencimento(guia.DataVencimento)
                .ComValor(guia.Valor)
                .AdicionarGuia(guia)
                .Criar();

            guia.Boleto = boleto;
            guia.BoletoID = boleto.BoletoID;
            return boleto;
        }
    }
}