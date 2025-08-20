namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema.Conselheiro
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Cadastro.RenovacaoTerco;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Cadastro.PJ;
    using global::Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class ConselheiroProfissionalSistemaServiceTest
    {
        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_Nao_For_Possivel_Obter_O_Profissional_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_Nao_For_Possivel_Obter_O_Calendario_Da_Renovacao_Do_Terco_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValido());
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_Nao_For_Possivel_Obter_A_Pessoa_Juridica_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValido());
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_O_Profissional_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaValido();
            profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_O_Profissional_Nao_Possuir_Titulo_Valido_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaValido();
            profissional.Titulos.Clear();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_O_Profissional_Estiver_Com_Debito_De_Anuidade_Retornar_Quebra_De_Regra()
        {
            var anuidade = AnuidadeProfissionalBuilder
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
                .Criar();
            var profissional = ProfissionalSistemaValido();
            profissional.AnuidadesProfissional.Add(anuidade);
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_O_Profissional_Possuir_Um_Registro_De_Conselheiro_Ativo_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaValido();
            profissional.Conselheiros.Add(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO).Criar());
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_O_Profissional_Possuir_Um_Registro_De_Conselheiro_Licenciado_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaValido();
            profissional.Conselheiros.Add(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComSituacao(ESituacaoProfissionalSistemaConselheiro.LICENCIADO).Criar());
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_Nao_Informar_A_Data_Efetiva_Do_Mandato_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComAreaID(5).Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_Nao_Informar_A_Area_Da_Camara_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComDataInicioMandato(Today).Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_Nao_Informar_A_Modalidade_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComDataInicioMandato(Today).ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16()).Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_Informar_Uma_Modalidade_Diferente_Do_Titulo_do_Profissional_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComDataInicioMandato(Today).ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16()).ComModalidadeCurso(EModalidadeCurso.GEOLOGIA_E_MINAS).Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_Informar_Uma_Camara_Diferente_Do_Titulo_do_Profissional_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComDataInicioMandato(Today).ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_ENGENHARIA_CIVIL_E_AGRIMENSURA.ToInt16()).ComModalidadeCurso(EModalidadeCurso.AGRONOMIA).Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_Informar_Uma_Data_Efetiva_De_Mandato_Menor_Que_A_Data_De_Inicio_Do_Calendario_Da_Renovacao_Terco_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComDataInicioMandato(Today.AddYears(-2)).ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16()).ComModalidadeCurso(EModalidadeCurso.AGRONOMIA).Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_Informar_Uma_Data_Efetiva_De_Mandato_Maior_Que_A_Data_De_Termino_Do_Calendario_Da_Renovacao_Terco_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComDataInicioMandato(Today.AddYears(2)).ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16()).ComModalidadeCurso(EModalidadeCurso.AGRONOMIA).Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_O_Tipo_Da_Empresa_For_Diferente_De_Entidade_De_Classe_Ou_Instituicao_De_Ensino_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaValido();
            var pj = PessoaJuridicaValida();
            pj.TipoEmpresaValorID = ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pj);

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComDataInicioMandato(Today).ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16()).ComModalidadeCurso(EModalidadeCurso.AGRONOMIA).Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_O_Tipo_Da_Empresa_For_Entidade_De_Classe_E_A_Mesma_Nao_Possuir_A_Modalidade_Informada_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaValido();
            var pj = PessoaJuridicaValida();
            pj.TipoEmpresaValorID = ETipoEmpresa.Entidade_de_Classe;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pj);

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComDataInicioMandato(Today).ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16()).ComModalidadeCurso(EModalidadeCurso.AGRONOMIA).Criar(), _usuarioLogado);

            Assert.False(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_Que_Satisfaca_Todas_Regras_Do_Negocio__Retornar_Sucesso()
        {
            var profissional = ProfissionalSistemaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComDataInicioMandato(Today).ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16()).ComModalidadeCurso(EModalidadeCurso.AGRONOMIA).Criar(), _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_O_Profissional_Deve_Possuir_Um_Conselheiro_Ativo()
        {
            var profissional = ProfissionalSistemaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComDataInicioMandato(Today).ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16()).ComModalidadeCurso(EModalidadeCurso.AGRONOMIA).Criar(), _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistemaConselheiro.ATIVO, profissional.Conselheiros.Last().SituacaoValorID);
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_O_Profissional_Deve_Possuir_Um_Conselheiro_Ativo_Com_As_Informacaoes_Correspondente_As_Informadas()
        {
            var profissional = ProfissionalSistemaValido();
            var conselheiroTela = ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                .ComDataInicioMandato(Today)
                .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16())
                .ComModalidadeCurso(EModalidadeCurso.AGRONOMIA)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(conselheiroTela, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProfissionalSistemaConselheiro.ATIVO, profissional.Conselheiros.Last().SituacaoValorID);
            Assert.AreEqual(conselheiroTela.DataInicioMandato, profissional.Conselheiros.Last().DataInicioMandato);
            Assert.AreEqual(conselheiroTela.AreaID, profissional.Conselheiros.Last().AreaID);
            Assert.AreEqual(conselheiroTela.ModalidadeCursoValorID, profissional.Conselheiros.Last().ModalidadeCursoValorID);
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_O_Profissional_Deve_Possuir_Um_Registro_Na_Pessoa_Area_Com_Cargo_De_Conselherio_E_Camara_Informado()
        {
            var profissional = ProfissionalSistemaValido();
            var conselheiroTela = ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                .ComDataInicioMandato(Today)
                .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16())
                .ComModalidadeCurso(EModalidadeCurso.AGRONOMIA)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(conselheiroTela, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Profissional.PessoasAreasValidas.Any(a => a.AreaID == conselheiroTela.AreaID && a.CargoID == (int)ECargo.CONSELHEIRO && a.DataInicio == conselheiroTela.DataInicioMandato && a.DataPrevisaoTermino == conselheiro.CalendarioRenovacaoTerco.DataFimMandato));
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_O_Profissional_Deve_Possuir_Um_Registro_Na_Pessoa_Area_Com_Cargo_De_Conselherio_No_Plenario_Informado()
        {
            var profissional = ProfissionalSistemaValido();
            var conselheiroTela = ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                .ComDataInicioMandato(Today)
                .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16())
                .ComModalidadeCurso(EModalidadeCurso.AGRONOMIA)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(conselheiroTela, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(conselheiro.Profissional.PessoasAreasValidas.Any(a => a.AreaID == (int)EArea.PLENÁRIO && a.CargoID == (int)ECargo.CONSELHEIRO && a.DataInicio == conselheiroTela.DataInicioMandato && a.DataPrevisaoTermino == conselheiro.CalendarioRenovacaoTerco.DataFimMandato));
        }

        [Test]
        public void Ao_Inserir_Um_Novo_Conselheiro_E_O_Profissional_Ja_Estiver_Lotado_Na_Camara_Eesta_Lotacao_Deve_Ser_Finalizada_E_Uma_Nova_Deve_Ser_Criada()
        {
            var profissional = ProfissionalSistemaValido();
            profissional.PessoasAreas.Add(PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16())
                .ComDataInicio(Today.AddMonths(-5))
                .ComDataPrevisaoTermino(Today.AddMonths(5))
                .ComCargoID(ECargo.CONSELHEIRO_SUPLENTE.ToInt32())
                .ComDataCadastro(Now.AddMonths(-5))
                .ComUsuarioCadastroID(5)
                .Criar());
            var conselheiroTela = ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                .ComDataInicioMandato(Today)
                .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16())
                .ComModalidadeCurso(EModalidadeCurso.AGRONOMIA)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _calendarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());
            _pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PessoaJuridicaValida());

            var conselheiro = _service.Inserir(conselheiroTela, _usuarioLogado);

            Assert.True(conselheiro.EhValido, conselheiro.ObterMensagensPorExtenso());
            Assert.True(profissional.PessoasAreas.Any(x => x.DataFinal != null && x.CargoID == ECargo.CONSELHEIRO_SUPLENTE.ToInt32()));
        }

        private CalendarioRenovacaoTerco CalendarioValido()
        {
            return CalendarioRenovacaoTercoBuilder
                .CriarUmNovoCalendario()
                .ComSituacao(ESituacaoCalendarioRenovacaoTerco.ATIVO)
                .ComCalendarioRenovacaoTercoID(99)
                .ComDataInicioMandato(Today.AddYears(-1))
                .ComDataFimMandato(Today.AddYears(1))
                .Criar();
        }
        private PessoaJuridica PessoaJuridicaValida()
        {
            return PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComCnpj("35306162000137")
                .ComRazaoSocial("Razao")
                .ComNome("Nome")
                .ComPessoaID(15)
                .ComTipoEmpresa(ETipoEmpresa.Instituição_de_Ensino)
                .Criar();
        }
        private ProfissionalSistema ProfissionalSistemaValido()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(10)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDataDeRegistroEm(Today.AddDays(-100))
                .ComTipoProfissional(ETipoProfissional.Registro)
                .ComNumeroDeRegistro("123456")
                .ComPontuacao(10)
                .ComUfRegistro(EUF.MS)
                .ComRegistroNacionalProfissional("123456")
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
                .ComNumeroTituloEleitoral("663311781902")
                .ComOrgaoEmissorID(1)
                .ComPaisNacionalidade(EPais.Brasil)
                .ComPaisNaturalidade(EPais.Brasil)
                .ComRg("139118871")
                .ComSecaoEleitoral(048)
                .ComSexo(ETipoSexo.MASCULINO)
                .ComTipoNecessidadeEspecial(ETipoNecessidadeEspecial.NENHUMA)
                .ComTipoSanguineo(ETipoSanguineo.O)
                .ComUfRG(EUF.MS)
                .ComZonaEleitoral(123)
                .ComPessoa(PessoaBuilder
                    .CriarUmaNovaPessoa()
                    .ComPessoaID(10)
                    .ComCpfCnpj("94235276808")
                    .ComEmail("email@gmail.com")
                    .ComNome("Nome")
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

            profissionalSistema.Titulos.ToList().ForEach(t => t.Profissional = profissionalSistema);
            return profissionalSistema;
        }
    }
}