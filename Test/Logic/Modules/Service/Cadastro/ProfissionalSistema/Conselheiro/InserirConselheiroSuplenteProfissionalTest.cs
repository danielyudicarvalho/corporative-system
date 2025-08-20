namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema.Conselheiro
{
    using System;
    using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using System.Linq;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Test.Logic.Builders.Cadastro.PessoaJuridica;
    using Test.Logic.Builders.Cadastro.RenovacaoTerco;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.Endereco;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;
    public partial class ConselheiroProfissionalSistemaServiceTest
    {
        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_E_Nao_For_Possivel_Obter_O_Efetivo_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>()));

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_E_Nao_For_Possivel_Obter_O_Suplente_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaEfetivoValido());

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_E_O_Conselherio_Efetivo_Informado_Nao_For_Conselheiro_Retornar_Quebra_De_Regra()
        {
            var efetivo = ProfissionalSistemaEfetivoValido();
            efetivo.Conselheiros.Clear();

            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(efetivo).Returns(ProfissionalSistemaValido());

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_E_O_Conselherio_Efetivo_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var efetivo = ProfissionalSistemaEfetivoValido();
            efetivo.Conselheiros.First().SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.CANCELADO;

            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(efetivo).Returns(ProfissionalSistemaValido());

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);



            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_E_O_Conselherio_Efetivo_For_Suplente_Retornar_Quebra_De_Regra()
        {
            var efetivo = ProfissionalSistemaEfetivoValido();
            efetivo.Conselheiros.First().ProfissionalSistemaConselheiroEfetivoID = 5;

            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(efetivo).Returns(ProfissionalSistemaValido());

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_E_O_Mandato_Do_Conselherio_Efetivo_Estiver_Vencido_Retornar_Quebra_De_Regra()
        {
            var efetivo = ProfissionalSistemaEfetivoValido();
            efetivo.Conselheiros.First().CalendarioRenovacaoTerco.DataFimMandato = Today.AddDays(-1);

            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(efetivo).Returns(ProfissionalSistemaValido());

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_E_O_Conselherio_Efetivo_Ja_Possuir_Um_Suplente_Ativo_Retornar_Quebra_De_Regra()
        {
            var efetivo = ProfissionalSistemaEfetivoValido();
            efetivo.Conselheiros.First().Suplentes.Add(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO).Criar());

            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(efetivo).Returns(ProfissionalSistemaValido());

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_E_O_Suplente_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var suplente = ProfissionalSistemaValido();

            suplente.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaEfetivoValido()).Returns(suplente);

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_E_O_Suplente_Nao_Possuir_Titulo_Valido_Retornar_Quebra_De_Regra()
        {
            var suplente = ProfissionalSistemaValido();

            suplente.Titulos.Clear();

            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaEfetivoValido()).Returns(suplente);

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_E_O_Suplente_Estiver_Com_Debito_De_Anuidade_Retornar_Quebra_De_Regra()
        {
            var suplente = ProfissionalSistemaValido();

            suplente.AnuidadesProfissional.Add(AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(Now.Year - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTotalDeParcelas(1)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .AdicionarParcela(AnuidadeProfissionalParcelaBuilder
                    .CriarUmaNovaAnuidadeProfissionalParcela()
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .ComDataVencimento(Today.AddMonths(-1))
                    .ComNumeroParcela(1)
                    .Criar())
                .Criar());

            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaEfetivoValido()).Returns(suplente);

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_E_O_Suplente_For_Conselheiro_Efetivo_Retornar_Quebra_De_Regra()
        {
            var suplente = ProfissionalSistemaValido();

            suplente.Conselheiros.Add(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO).Criar());

            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaEfetivoValido()).Returns(suplente);

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_E_O_Suplente_For_Conselheiro_Licenciado_Retornar_Quebra_De_Regra()
        {
            var suplente = ProfissionalSistemaValido();

            suplente.Conselheiros.Add(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComSituacao(ESituacaoProfissionalSistemaConselheiro.LICENCIADO).Criar());

            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaEfetivoValido()).Returns(suplente);

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_E_O_Suplente_Nao_Possuir_Titulo_Da_Camara_Do_Efetivo_Retornar_Quebra_De_Regra()
        {
            var suplente = ProfissionalSistemaValido();

            suplente.Titulos.First().TituloProfissional.ModalidadeCurso.AreasModalidadesCurso.First().AreaID =
                EArea.CÂMARA_ESPECIALIZADA_DE_ENGENHARIA_DE_SEGURANÇA_DO_TRABALHO.ToInt16();

            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaEfetivoValido()).Returns(suplente);

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_E_O_Suplente_Nao_Possuir_Titulo_Da_Modalidade_Do_Efetivo_Retornar_Quebra_De_Regra()
        {
            var suplente = ProfissionalSistemaValido();

            suplente.Titulos.First().TituloProfissional.ModalidadeCursoValorID = EModalidadeCurso.QUÍMICA.ToInt16();

            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaEfetivoValido()).Returns(suplente);

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var suplente = ProfissionalSistemaValido();
            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaEfetivoValido()).Returns(suplente);

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_O_Mesmo_Deve_Ficar_Ativo_Vinculado_Ao_Efetivo()
        {
            var suplente = ProfissionalSistemaValido();

            var efetivo = ProfissionalSistemaEfetivoValido();
            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(efetivo).Returns(suplente);

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistemaConselheiro.ATIVO, efetivo.Conselheiros.Last().Suplentes.Last().SituacaoValorID);
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_O_Mesmo_Deve_Possuir_As_Informacoes_Correspondente_Ao_Efetivo()
        {
            var suplente = ProfissionalSistemaValido();

            var efetivo = ProfissionalSistemaEfetivoValido();
            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(efetivo).Returns(suplente);

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistemaConselheiro.ATIVO, efetivo.Conselheiros.Last().Suplentes.Last().SituacaoValorID);
            Assert.AreEqual(efetivo.Conselheiros.Last().DataInicioMandato, efetivo.Conselheiros.Last().Suplentes.Last().DataInicioMandato);
            Assert.AreEqual(efetivo.Conselheiros.Last().AreaID, efetivo.Conselheiros.Last().Suplentes.Last().AreaID);
            Assert.AreEqual(efetivo.Conselheiros.Last().ModalidadeCursoValorID, efetivo.Conselheiros.Last().Suplentes.Last().ModalidadeCursoValorID);
            Assert.AreEqual(efetivo.Conselheiros.Last().PessoaJuridicaID, efetivo.Conselheiros.Last().Suplentes.Last().PessoaJuridicaID);
            Assert.AreEqual(efetivo.Conselheiros.Last().Nome, efetivo.Conselheiros.Last().Suplentes.Last().Nome);
            Assert.AreEqual(efetivo.Conselheiros.Last().RazaoSocial, efetivo.Conselheiros.Last().Suplentes.Last().RazaoSocial);
            Assert.AreEqual(efetivo.Conselheiros.Last().TipoEmpresaValorID, efetivo.Conselheiros.Last().Suplentes.Last().TipoEmpresaValorID);
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_O_Mesmo_Deve_Possuir_Deve_Possuir_Um_Registro_Na_Pessoa_Area_Com_Cargo_De_Conselherio_Suplente_E_Camara_Informado()
        {
            var suplente = ProfissionalSistemaValido();

            var efetivo = ProfissionalSistemaEfetivoValido();
            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(efetivo).Returns(suplente);

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());

            Assert.True(suplente.PessoasAreasValidas.Any(a => a.AreaID == efetivo.Conselheiros.Last().AreaID && a.CargoID == ECargo.CONSELHEIRO_SUPLENTE.ToInt32()));
        }

        [Test]
        public void Ao_Inserir_Um_Conselheiro_Suplente_O_Mesmo_Deve_Possuir_Deve_Possuir_Um_Registro_Na_Pessoa_Area_Com_Cargo_De_Conselherio_Suplente_No_Plenario()
        {
            var suplente = ProfissionalSistemaValido();

            var efetivo = ProfissionalSistemaEfetivoValido();
            _repository.SetupSequence(x => x.ObterPorID(It.IsAny<int>())).Returns(efetivo).Returns(suplente);

            var conselheiro = _service.InserirSuplente(0, 1, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());

            Assert.True(suplente.PessoasAreasValidas.Any(a => a.AreaID == EArea.PLENÁRIO.ToInt16() && a.CargoID == ECargo.CONSELHEIRO_SUPLENTE.ToInt32()));
        }

        private ProfissionalSistema ProfissionalSistemaEfetivoValido()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(10)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDataDeRegistroEm(Today.AddDays(-100))
                .ComTipoProfissional(ETipoProfissional.Registro)
                .ComNumeroDeRegistro("645454")
                .ComPontuacao(10)
                .ComUfRegistro(EUF.MS)
                .ComRegistroNacionalProfissional("65656")
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioQuitada(Today.Year, 600, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .AdicionarPessoaFisica(PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComDataEmissaoRG(Today.AddYears(-50))
                .ComDataNascimento(Today.AddYears(-60))
                .ComEstadoCivil(ETipoEstadoCivil.SOLTEIRO)
                .ComFatorRH(EFatorRH.POSITIVO)
                .ComMunicipioEleitoralID(1)
                .ComMunicipioNaturalidadeID(1)
                .ComNaturalidade("Naturalidade")
                .ComNomeMae("Nome mãe")
                .ComNomePai("Nome pai")
                .ComNumeroTituloEleitoral("22222")
                .ComOrgaoEmissorID(1)
                .ComPaisNacionalidade(EPais.Brasil)
                .ComPaisNaturalidade(EPais.Brasil)
                .ComRg("6565656")
                .ComSecaoEleitoral(048)
                .ComSexo(ETipoSexo.MASCULINO)
                .ComTipoNecessidadeEspecial(ETipoNecessidadeEspecial.NENHUMA)
                .ComTipoSanguineo(ETipoSanguineo.O)
                .ComUfRG(EUF.MS)
                .ComZonaEleitoral(123)
                .ComPessoa(PessoaBuilder
                    .CriarUmaNovaPessoa()
                    .ComPessoaID(898)
                    .ComCpfCnpj("62751537170")
                    .ComEmail("email@gmail.com")
                    .ComNome("Efetivo")
                    .ComSituacao(ESituacaoPessoa.ATIVO)
                    .AdicionarTelefone(TelefoneBuilder.CriarUmNovoTelefone()
                        .ComSituacao(ESituacaoTelefone.ATIVO)
                        .ComTipoTelefone(ETipoTelefone.CELULAR)
                        .ComDDD("067")
                        .ComNumero("99998877")
                        .Criar())
                    .AdicionarEndereco(EnderecoBuilder
                        .CriarUmNovoEndereco()
                        .ComBairro("Bairro")
                        .ComCaixaPostal("123")
                        .ComCep("12345789")
                        .ComEnderecoID(1)
                        .ComLogradouro("Logradouro")
                        .ComMunicipio(MunicipioBuilder
                            .CriarUmNovoMunicipio()
                            .ComNome("Municipio")
                            .ComMunicipioID(1)
                            .ComUnidadeFederativa(UnidadeFederativaBuilder
                                .CriarUmaNovaUnidadeFederativa()
                                .ComConselhoRegionalID(EConselhoRegional.CREA___MS)
                                .ComUf(EUF.MS.Descricao())
                                .ComUnidadeFederativaID((int)EUF.MS)
                                .Criar())
                            .Criar())
                        .ComNumero("123")
                        .ComPaisID(1)
                        .ComSituacao(ESituacaoEndereco.ATIVO)
                        .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                        .Criar())
                    .Criar())
                .Criar())
                .Criar();

            var conselheiro = ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16())
                .ComModalidadeCurso(EModalidadeCurso.AGRONOMIA)
                .ComPessoaJuridica(PessoaJuridicaBuilder
                    .CriarUmaNovaPessoaJuridica()
                    .ComSituacao(ESituacaoPessoa.ATIVO)
                    .ComCnpj("35306162000137")
                    .ComRazaoSocial("Razao")
                    .ComNome("Nome")
                    .ComPessoaID(15)
                    .ComTipoEmpresa(ETipoEmpresa.Instituição_de_Ensino)
                    .Criar())
                .ComCalendarioRenovacaoTerco(CalendarioRenovacaoTercoBuilder
                    .CriarUmNovoCalendario()
                    .ComSituacao(ESituacaoCalendarioRenovacaoTerco.ATIVO)
                    .ComCalendarioRenovacaoTercoID(99)
                    .ComDataInicioMandato(Today.AddYears(-1))
                    .ComDataFimMandato(Today.AddYears(1))
                    .Criar())
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .ComProfissional(profissionalSistema)
                .ComTipoEmpresa(ETipoEmpresa.Instituição_de_Ensino)
                .ComDataInicioMandato(Today.AddYears(-1))
                .Criar();

            profissionalSistema.Conselheiros.Add(conselheiro);
            profissionalSistema.Titulos.ToList().ForEach(t => t.Profissional = profissionalSistema);
            return profissionalSistema;
        }
    }


}
