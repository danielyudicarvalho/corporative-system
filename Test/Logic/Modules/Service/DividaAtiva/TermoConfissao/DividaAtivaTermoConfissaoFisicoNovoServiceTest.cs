namespace Test.Logic.Modules.Service.DividaAtiva.TermoConfissao
{
    using Builders.Cadastro;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Financeiro;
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
        private const int QuantidadeMaximaParcelamento = 12;

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_A_Data_Da_Celebração_Do_Termo_De_Confissão_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            dividaAtivaTermoConfissaoTela.DataCelebracaoTermoConfissao = null;
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_A_Data_Da_Celebração_Do_Termo_De_Confissão_Seja_Futura_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            dividaAtivaTermoConfissaoTela.DataCelebracaoTermoConfissao = Today.AddDays(1);
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_O_Número_Do_Protocolo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            dividaAtivaTermoConfissaoTela.NumeroProtocolo = null;
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_O_Número_Do_Protocolo_Já_Exista_Para_Um_Termo_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(true);
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_O_Nosso_Número_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_O_Nosso_Número_Não_Seja_Válido_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            titulo.Cancelar(usuarioLogado.UsuarioID);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_O_Nosso_Número_Não_Seja_Manual_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            titulo.Guias.First().Boleto.GeradoManual = false;
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_O_Nosso_Número_Já_Tenha_Sido_Utilizado_Para_Um_Termo_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(true);
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_O_Nosso_Número_Não_Seja_De_Parcelamento_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloSemParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_O_Nosso_Número_Seja_De_Parcelamento_Superior_À_12_Parcelas_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento + 1);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_O_Nosso_Número_Não_Pertença_Ao_Interessado_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, "15975325874", dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_Tipo_Critério_Cobrança_Do_Nosso_Número_Não_Corresponda_A_Fase_Da_Dívida_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Auto_de_infração, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, EFaseDividaAtiva.Executiva, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_Tipo_Critério_Cobrança_Do_Nosso_Número_Não_Corresponda_Ao_Tipo_Da_Dívida_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaExecucaoFiscal = DividaAtivaValida(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Executiva, ETipoCobrancaDividaAtiva.Execução_Fiscal);
            var titulo = TituloDeParcelamentoValido(dividaAtivaExecucaoFiscal.ObterInteressado().PessoaID ?? 0, dividaAtivaExecucaoFiscal.ObterInteressado().Nome, dividaAtivaExecucaoFiscal.ObterInteressado().CpfCnpj, dividaAtivaExecucaoFiscal.FaseValorID, ETipoProcessoDividaAtiva.Auto_de_infração, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaExecucaoFiscal }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_Seja_Informado_Processos_Em_Fases_Diferentes_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaExecucaoFiscal = DividaAtivaValida(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Executiva, ETipoCobrancaDividaAtiva.Execução_Fiscal);
            var dividaAtivaCartaCobrancaAdm = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaExecucaoFiscal.ObterInteressado().PessoaID ?? 0, dividaAtivaExecucaoFiscal.ObterInteressado().Nome, dividaAtivaExecucaoFiscal.ObterInteressado().CpfCnpj, dividaAtivaExecucaoFiscal.FaseValorID, dividaAtivaExecucaoFiscal.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaExecucaoFiscal, dividaAtivaCartaCobrancaAdm }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Em_Que_Seja_Informado_Mais_De_Um_Processo_Em_Fase_Executiva_Deve_Retornar_Quebra_De_Regra()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaExecucaoFiscal = DividaAtivaValida(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Executiva, ETipoCobrancaDividaAtiva.Execução_Fiscal);
            var dividaAtivaExecucaoFiscal2 = DividaAtivaValida(ESituacaoDividaAtiva.EXECUÇÃO_FISCAL, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Executiva, ETipoCobrancaDividaAtiva.Execução_Fiscal);
            dividaAtivaExecucaoFiscal2.DividaAtivaCobrancaValida.ExecucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID++;
            var titulo = TituloDeParcelamentoValido(dividaAtivaExecucaoFiscal.ObterInteressado().PessoaID ?? 0, dividaAtivaExecucaoFiscal.ObterInteressado().Nome, dividaAtivaExecucaoFiscal.ObterInteressado().CpfCnpj, dividaAtivaExecucaoFiscal.FaseValorID, dividaAtivaExecucaoFiscal.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaExecucaoFiscal, dividaAtivaExecucaoFiscal2 }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.False(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_Os_Campos_CpfCnpj_Nome_PessoaID_Do_Termo_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Interessado_Do_Processo_Administrativo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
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
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_O_Termo_Deve_Ter_Histórico_Com_A_Situação_Ativo_E_Com_Ação_Novo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.Historicos.Any(h => h.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.ATIVO && h.AcaoValorID == EAcaoDividaAtivaTermoConfissao.Novo));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_O_Termo_Deve_Ter_Parcelas_Ativas()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.Any());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_Todas_As_Parcelas_Ativas_Do_Termo_Devem_Possuir_Boleto()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.All(p => p.Boleto != null));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_Todos_Os_Boletos_Das_Parcels_Ativas_Do_Termo_Devem_Estar_Marcados_Para_Não_Permitir_2ª_Via_Pela_Manutenção_De_Boleto()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.ParcelasAtivas.All(p => p.Boleto.BloqueiaSegundaViaManutencao));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_O_Total_De_Parcelas_Ativas_Do_Termo_Deve_Ser_O_Total_De_Parcelas_Ativas_Do_Título()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            var totalParcelasAtivas = titulo.Guias.First().Boleto.ObterBoletosParcela().Count;
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(totalParcelasAtivas, dividaAtivaTermoConfissao.ParcelasAtivas.Count());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_O_Numero_Da_Parcela_Deve_Ser_O_Número_Da_Guia_Do_Boleto()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.First().Boleto.ObterBoletosParcela().All(boleto => dividaAtivaTermoConfissao.ParcelasAtivas.Any(p => p.BoletoID == boleto.BoletoID && p.Numero == boleto.Guias.First().NumeroParcela)));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_A_Data_De_Vencimento_Da_Parcela_Deve_Ser_A_Data_De_Vencimento_Da_Guia_Do_Boleto()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.First().Boleto.ObterBoletosParcela().All(boleto => dividaAtivaTermoConfissao.ParcelasAtivas.Any(p => p.BoletoID == boleto.BoletoID && p.DataVencimento == boleto.Guias.First().DataVencimento)));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_A_Data_De_Pagamento_Da_Parcela_Deve_Ser_A_Data_De_Pagamento_Da_Guia_Do_Boleto()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Take(1).ToList().ForEach(guia =>
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComDataPagamento(Today)
                    .Criar();
                guia.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
                guia.Movimentos.Add(tituloMovimento);
                titulo.Movimentos.Add(tituloMovimento);
                titulo.Saldo -= guia.Valor;
            });
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.First().Boleto.ObterBoletosParcela().All(boleto => dividaAtivaTermoConfissao.ParcelasAtivas.Any(p => p.BoletoID == boleto.BoletoID && p.DataPagamento == boleto.Guias.First().DataPagamentoArquivoDeRetorno)));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_O_Valor_Da_Parcela_Deve_Ser_O_Valor_Do_Boleto()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.First().Boleto.ObterBoletosParcela().All(boleto => dividaAtivaTermoConfissao.ParcelasAtivas.Any(p => p.BoletoID == boleto.BoletoID && p.Valor == boleto.Valor)));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_O_Valor_Pago_Da_Parcela_Deve_Ser_O_Valor_Pago__Das_Guias_Do_Boleto()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Take(1).ToList().ForEach(guia =>
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComDataPagamento(Today)
                    .Criar();
                guia.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
                guia.Movimentos.Add(tituloMovimento);
                titulo.Movimentos.Add(tituloMovimento);
                titulo.Saldo -= guia.Valor;
            });
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.First().Boleto.ObterBoletosParcela().All(boleto => dividaAtivaTermoConfissao.ParcelasAtivas.Any(p => p.BoletoID == boleto.BoletoID && p.ValorPago == (boleto.GuiasComSituacao(ESituacaoGuia.ATIVO).Sum(g => g.ValorPagoComArquivoDeRetornoComDesconto) > 0 ? boleto.GuiasComSituacao(ESituacaoGuia.ATIVO).Sum(g => g.ValorPagoComArquivoDeRetornoComDesconto) : (decimal?)null))));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_A_Situação_Do_Termo_Deve_Ser_Ativo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaTermoConfissao.ATIVO, dividaAtivaTermoConfissao.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_O_Total_De_Parcelas_Do_Termo_Deve_Ser_O_Total_De_Parcelas_Ativas()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaTermoConfissao.ParcelasAtivas.Count(), dividaAtivaTermoConfissao.QuantidadeParcela);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_O_Total_De_Parcelas_Pagas_Do_Termo_Deve_Ser_O_Total_De_Parcelas_Ativas_Pagas()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Take(1).ToList().ForEach(guia =>
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComDataPagamento(Today)
                    .Criar();
                guia.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
                guia.Movimentos.Add(tituloMovimento);
                titulo.Movimentos.Add(tituloMovimento);
                titulo.Saldo -= guia.Valor;
            });
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaTermoConfissao.ParcelasAtivas.Count(p => p.ParcelaEstaPaga), dividaAtivaTermoConfissao.TotalParcelasPagas);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_O_Valor_Do_Termo_Deve_Ser_O_Valor_Do_Título()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(titulo.Valor, dividaAtivaTermoConfissao.Valor);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_O_Número_Do_Termo_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(dividaAtivaTermoConfissao.Numero));
            Assert.AreEqual(dividaAtivaTermoConfissaoTela.NumeroProtocolo, dividaAtivaTermoConfissao.Numero);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_A_Data_De_Emissão_Do_Termo_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaTermoConfissaoTela.DataCelebracaoTermoConfissao, dividaAtivaTermoConfissao.DataEmissao);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_O_Termo_Deve_Possuir_Memória_De_Cálculo_E_Os_Valores_Devem_Corresponder_Ao_Valor_Do_Termo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.MemoriaCalculo != null);
            Assert.AreEqual(dividaAtivaTermoConfissao.Valor, dividaAtivaTermoConfissao.MemoriaCalculo.ValorOriginal);
            Assert.AreEqual(dividaAtivaTermoConfissao.Valor, dividaAtivaTermoConfissao.MemoriaCalculo.ValorOriginal);
            Assert.AreEqual("Sem memória de cálculo", dividaAtivaTermoConfissao.MemoriaCalculo.Calculo);
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_O_Termo_Deve_Possuir_Dívida_Ativa_Pagamento_Ativo()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any());
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_O_Termo_Deve_Possuir_Dívida_Ativa_Pagamento_Ativo_Com_Termo_De_Confissão()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.DividaAtivaTermoConfissao != null));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_O_Termo_Deve_Possuir_Dívida_Ativa_Pagamento_Ativo_Com_Cobrança_Ativa_E_Deve_Corresponder_A_Cobrança_Válida_Da_Dívida_Ativa()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.Any()));
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.All(ca => ca.DividaAtivaCobrancaID == dividaAtivaCartaCobranca.DividaAtivaCobrancaValidaID)));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_Em_Que_Todas_As_Parcelas_Tenham_Sido_Pagas_A_Situação_Do_Pagamento_Das_Dívida_Devem_Ser_Pago()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).ToList().ForEach(guia =>
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComDataPagamento(Today)
                    .Criar();
                guia.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
                guia.Movimentos.Add(tituloMovimento);
                titulo.Movimentos.Add(tituloMovimento);
                titulo.Saldo -= guia.Valor;
            });
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.All(ca => ca.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PAGO)));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_Em_Que_Todas_As_Parcelas_Não_Tenham_Sido_Pagas_A_Situação_Do_Pagamento_Das_Dívidas_Devem_Ser_Parcelado()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.All(ca => ca.Cobranca.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PARCELADO)));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_As_Dívidas_Devem_Possuir_Histórico_Com_A_Ação_Termo_De_Confissão_Gerado_E_Com_Pagamento_Preenchido()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
            var dividaAtivaCartaCobranca = DividaAtivaValida(ESituacaoDividaAtiva.CDA_GERADA, ETipoProcessoDividaAtiva.Anuidade, EFaseDividaAtiva.Administrativa, ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.All(ca => ca.Cobranca.Dividas.All(d => d.Historicos.Any(h => h.AcaoValorID == EAcaoDividaAtiva.Termo_de_Confissão_de_Dívida_Gerado && h.ControlePagamento != null)))));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_Realizado_Em_Que_A_Cobrança_Válida_Possua_Cobrança_Em_Conta_Única_A_Mesma_Deve_Ser_Cancelada()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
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
            var titulo = TituloDeParcelamentoValido(dividaAtivaCartaCobranca.ObterInteressado().PessoaID ?? 0, dividaAtivaCartaCobranca.ObterInteressado().Nome, dividaAtivaCartaCobranca.ObterInteressado().CpfCnpj, dividaAtivaCartaCobranca.FaseValorID, dividaAtivaCartaCobranca.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaCartaCobranca }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.Any(cp => cp.Cobranca.ControlesDePagamentosCancelados.Any())));
        }

        [Test]
        public void Dada_Uma_Geração_De_Termo_Físico_De_Processo_Executivo_Realizado_Em_Que_A_Cobrança_Válida_Possua_Cobrança_Em_Conta_Única_A_Mesma_Deve_Ser_Cancelada()
        {
            var dividaAtivaTermoConfissaoTela = DividaAtivaTermoConfissaoTela();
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
            var titulo = TituloDeParcelamentoValido(dividaAtivaExecucaoFiscal.ObterInteressado().PessoaID ?? 0, dividaAtivaExecucaoFiscal.ObterInteressado().Nome, dividaAtivaExecucaoFiscal.ObterInteressado().CpfCnpj, dividaAtivaExecucaoFiscal.FaseValorID, dividaAtivaExecucaoFiscal.TipoProcessoValorID, QuantidadeMaximaParcelamento);
            dividaAtivaRepository.Setup(_ => _.ObterPorIds(It.IsAny<List<int>>())).Returns(new List<DividaAtiva> { dividaAtivaExecucaoFiscal }.AsQueryable());
            boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(titulo.Guias.First().Boleto);
            repository.Setup(_ => _.ExisteTermoAtivoPorNumeroProtocolo(It.IsAny<string>())).Returns(false);
            repository.Setup(_ => _.ExisteTermoAtivoPorTitulo(It.IsAny<int>())).Returns(false);
            novoProcessoAdministrativoService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTermoConfissao());

            var dividaAtivaTermoConfissao = service.Gerar(dividaAtivaTermoConfissaoTela, usuarioLogado);

            Assert.True(dividaAtivaTermoConfissao.EhValido, dividaAtivaTermoConfissao.ObterMensagensPorExtenso());
            Assert.True(dividaAtivaTermoConfissao.PagamentosAtivos.Any(p => p.ControlesDePagamentosAtivos.Any(cp => cp.Cobranca.ControlesDePagamentosCancelados.Any())));
        }

        private GerarDividaAtivaTermoConfissaoPoco DividaAtivaTermoConfissaoTela()
        {
            return GerarDividaAtivaTermoConfissaoPocoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoPoco()
                .AdicionarDividaAtivaID(1)
                .AdicionarDividaAtivaID(2)
                .ComNumeroProtocolo("156432564556")
                .ComNossoNumero("123456")
                .ComDataCelebracaoTermoConfissao(Today.AddDays(-30))
                .ComParcelamentoJaRealizado()
                .Criar();
        }
        private Titulo TituloSemParcelamentoValido(int pessoaID, string nome, string cpfCnpj, EFaseDividaAtiva faseValorID, ETipoProcessoDividaAtiva tipoProcessoValorID)
        {
            var tipoCriterioCobrancaID = ObterTipoCriterioCobranca(faseValorID, tipoProcessoValorID);
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(pessoaID)
                .ComNome(nome)
                .ComCpfCnpj(cpfCnpj)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)tipoCriterioCobrancaID)
                .ComDescricao(tipoCriterioCobrancaID.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boleto)
                .ComNumeroDeParcela(1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boleto.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guia)
                .ComTotalDeParcelas(1)
                .Criar();
            guia.Titulo = titulo;
            boleto.Guias.Add(guia);

            return titulo;
        }
        private Titulo TituloDeParcelamentoValido(int pessoaID, string nome, string cpfCnpj, EFaseDividaAtiva faseValorID, ETipoProcessoDividaAtiva tipoProcessoValorID, int totalParcelas)
        {
            var tipoCriterioCobrancaID = ObterTipoCriterioCobranca(faseValorID, tipoProcessoValorID);
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(pessoaID)
                .ComNome(nome)
                .ComCpfCnpj(cpfCnpj)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)tipoCriterioCobrancaID)
                .ComDescricao(tipoCriterioCobrancaID.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComQuantidadeMaximaParcelamento(QuantidadeMaximaParcelamento)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComPessoa(pagador)
                .ComTotalDeParcelas(totalParcelas)
                .Criar();

            var valorParcela = new decimal(500 / totalParcelas);
            for (var i = 1; i <= totalParcelas; i++)
            {
                var boleto = BoletoBuilder
                    .CriarUmNovoBoleto()
                    .ComBoletoID(i)
                    .ComDataVencimento(Today.AddMonths(i))
                    .ComValor(valorParcela)
                    .ComSituacao(ESituacaoBoleto.PENDENTE)
                    .ComNossoNumero("123456668779878978" + i)
                    .ComPagadorPessoa(pagador)
                    .SendoGeradoManual()
                    .Criar();
                var guia = GuiaBuilder
                    .CriarUmaGuia()
                    .ComGuiaID(i)
                    .ComBoleto(boleto)
                    .ComNumeroDeParcela(i)
                    .ComSituacao(ESituacaoGuia.ATIVO)
                    .ComCriterioCobranca(criterioCobranca)
                    .ComValor(boleto.Valor)
                    .ComDataVencimento(boleto.DataVencimento)
                    .ComExercicio(criterioCobranca.AnoReferencia)
                    .Criar();
                guia.Titulo = titulo;
                boleto.Guias.Add(guia);
                titulo.Guias.Add(guia);
            }

            titulo.Valor = titulo.Guias.Sum(g => g.Valor);
            titulo.Saldo = titulo.Valor;
            titulo.DataVencimento = titulo.Guias.Max(g => g.DataVencimento);
            return titulo;
        }
        private ETipoCriterioCobranca ObterTipoCriterioCobranca(EFaseDividaAtiva faseValorID, ETipoProcessoDividaAtiva tipoProcessoValorID)
        {
            ETipoCriterioCobranca tipoCriterioCobrancaID;
            if (faseValorID == EFaseDividaAtiva.Administrativa)
                tipoCriterioCobrancaID = tipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração ? ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________ : ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________;
            else
                tipoCriterioCobrancaID = tipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração ? ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Executiva_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________ : ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Executiva_PF_Tributária_____Anuidades_________;

            return tipoCriterioCobrancaID;
        }
        private DividaAtiva DividaAtivaValida(ESituacaoDividaAtiva situacaoValorID, ETipoProcessoDividaAtiva tipoProcessoValorID, EFaseDividaAtiva faseValorID, ETipoCobrancaDividaAtiva tipoCobrancaValorID)
        {
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(situacaoValorID)
                .ComTipoProcesso(tipoProcessoValorID)
                .ComFase(faseValorID)
                .ComProcessoAdministrativo(ProcessoAdministrativo())
                .Criar();

            if (tipoCobrancaValorID != ETipoCobrancaDividaAtiva.CDA)
            {
                dividaAtiva.Cobrancas.Add(DividaAtivaCobrancaBuilder
                    .CriarUmaNovaDividaAtivaCobranca()
                    .ComDividaAtivaCobrancaID(55)
                    .ComFase(EFaseDividaAtiva.Administrativa)
                    .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                    .ComOrdem(2)
                    .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                    .Criar());
            }



            var dividaAtivaCobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(591)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(tipoCobrancaValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .Criar();

            if (faseValorID == EFaseDividaAtiva.Executiva)
            {
                dividaAtivaCobranca.ExecucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                    .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                    .ComDividaAtivaCobrancaExecucaoFiscalID(10)
                    .Criar();
            }

            dividaAtivaCobranca.Dividas.Add(dividaAtiva);
            dividaAtiva.DividaAtivaCobrancaValida = dividaAtivaCobranca;
            dividaAtiva.DividaAtivaCobrancaValidaID = dividaAtivaCobranca.DividaAtivaCobrancaID;
            dividaAtiva.Cobrancas.Add(dividaAtivaCobranca);
            return dividaAtiva;
        }
    }
}