namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo8
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Empresa;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.Financeiro.Boleto;
    using Builders.Fiscalizacao;
    using Builders.Processo.AutoInfracao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using global::Domain.Logic.Factories.Cadastro.Empresa;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaAdmFisicaPasso8ServiceTest
    {
        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Anuidade_Que_Não_Possua_Anuidades_Ativas_Não_Deve_Permitir_Salvar_Passo8()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.Anuidades.Clear();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Auto_de_Infração_Que_Não_Possua_Dados_De_AI_Informados_Não_Deve_Permitir_Salvar_Passo8()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.DividaAtivaAI = null;
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Anuidade_E_Não_Possuir_Anuidades_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            dividaAtiva.Anuidades.Clear();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Anuidade_E_O_Exercício_Informado_For_O_Atual_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            dividaAtiva.AnuidadesAtivas.First().Exercicio = Today.Year;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Anuidade_E_Os_Exercicios_Informados_Não_Forem_Consecutivos_Retornar_Sucesso()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            dividaAtiva.AnuidadesAtivas.First().Exercicio = Today.Year - 5;
            dividaAtiva.AnuidadesAtivas.Last().Exercicio = Today.Year - 8;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Anuidade_E_O_Interessado_For_Profissional_E_Estiver_Quite_Com_Exercício_Informado_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("65035520846")
                .ComPessoaID(5)
                .ComNome("Interessado")
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisica)
                .ComAnuidadeDoExercicioQuitada(2015, 2015, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var dividaAtiva = DividaAtiva();
            dividaAtiva.ObterInteressado().Pessoa = profissional;
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            dividaAtiva.AnuidadesAtivas.First().Exercicio = 2015;
            dividaAtiva.AnuidadesAtivas.Last().Exercicio = 2016;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Anuidade_E_O_Interessado_For_Empresa_E_Estiver_Quite_Com_Exercício_Informado_Retornar_Quebra_De_Regra()
        {
            var empresa = new EmpresaSistemaFactory()
                .EmpresaComAnuidadeDoExercicioPaga;
            empresa.AnuidadesEmpresaValidas.First().Ano = 2015;
            var dividaAtiva = DividaAtiva();
            dividaAtiva.ObterInteressado().Pessoa = empresa;
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            dividaAtiva.AnuidadesAtivas.First().Exercicio = 2015;
            dividaAtiva.AnuidadesAtivas.Last().Exercicio = 2016;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_O_Objeto_DividaAtivaAI_Estiver_Nulo_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_O_Tipo_Processo_Auto_Infração_Não_For_Preenchido_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.TipoProcessoValorID = 0;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_A_Instância_Julgadora_Não_For_Informada_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.ProcessoAIInstanciaJulgadoraID = 0;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_A_DataAutuacao_For_MinValue_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.DataAutuacao = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_ValorDevido_For_Menor_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.ValorDevido = 0;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_O_ValorOriginal_For_Menor_Que_O_ValorDevido_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.ValorOriginal = dividaAtiva.DividaAtivaAI.ValorDevido - 1;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_IrregularidadeFiscalizadaID_For_Menor_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.IrregularidadeFiscalizadaID = 0;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_Não_Possuir_NumeroAR_E_Data_De_Publicacao_DiarioOficial_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.DataPublicacaoDiarioOficial = null;
            dividaAtiva.DividaAtivaAI.TipoPublicacaoDiarioOficialValorID = null;
            dividaAtiva.DividaAtivaAI.NumeroAR = null;
            dividaAtiva.DividaAtivaAI.DataRecebimentoAR = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_Possuir_NumeroAR_E_Possuir_Data_Publicação_Diario_Oficial_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.DataRecebimentoAR = dividaAtiva.DividaAtivaAI.DataAutuacao.AddDays(1);
            dividaAtiva.DividaAtivaAI.NumeroAR = _numeroAR;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_DataAutuacao_For_Maior_Que_Data_Recebimento_Do_Processo_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.DataAutuacao = dividaAtiva.DataRecebimento.AddDays(1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_Data_Recebimento_Do_AR_For_Maior_Que_Data_Atual_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.DataPublicacaoDiarioOficial = null;
            dividaAtiva.DividaAtivaAI.TipoPublicacaoDiarioOficialValorID = null;
            dividaAtiva.DividaAtivaAI.NumeroAR = _numeroAR;
            dividaAtiva.DividaAtivaAI.DataRecebimentoAR = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_DataPublicacaoDiarioOficial_For_Menor_Que_Data_De_Autuação_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.DataPublicacaoDiarioOficial = dividaAtiva.DividaAtivaAI.DataAutuacao.AddDays(-1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_Informou_DataPublicacaoDiarioOficial_E_Não_Informou_O_Tipo_Da_Publicação_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.TipoPublicacaoDiarioOficialValorID = null;
            dividaAtiva.DividaAtivaAI.DataPublicacaoDiarioOficial = Today;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_DataPublicacaoDiarioOficial_For_Maior_Que_A_Data_Atual_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.DataPublicacaoDiarioOficial = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_DataTermoInicial_For_MinValue_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.DataTermoInicial = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_A_Data_Do_Termo_For_Menor_Que_61_Dias_Da_Data_Do_Recebimento_do_AR_E_A_Instância_Julgadora_Não_For_Confea_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.DataPublicacaoDiarioOficial = null;
            dividaAtiva.DividaAtivaAI.TipoPublicacaoDiarioOficialValorID = null;
            dividaAtiva.DividaAtivaAI.DataRecebimentoAR = dividaAtiva.DividaAtivaAI.DataAutuacao.AddDays(1);
            dividaAtiva.DividaAtivaAI.NumeroAR = _numeroAR;
            dividaAtiva.DividaAtivaAI.DataTermoInicial = dividaAtiva.DividaAtivaAI.DataRecebimentoAR.Value.AddDays(60);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_A_Data_Do_Termo_For_Menor_Que_61_Dias_Da_DataPublicacaoDiarioOficial_E_A_Instância_Julgadora_Não_For_Confea_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.DataTermoInicial = (dividaAtiva.DividaAtivaAI.DataPublicacaoDiarioOficial ?? Today).AddDays(60);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_A_Data_Do_Termo_For_Menor_Que_30_Dias_Da_Data_Do_Recebimento_do_AR_E_A_Instância_Julgadora_For_Confea_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID = ETipoInstanciaJulgadora.Plenário_do_CONFEA;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.DataPublicacaoDiarioOficial = null;
            dividaAtiva.DividaAtivaAI.TipoPublicacaoDiarioOficialValorID = null;
            dividaAtiva.DividaAtivaAI.DataRecebimentoAR = dividaAtiva.DividaAtivaAI.DataAutuacao.AddDays(1);
            dividaAtiva.DividaAtivaAI.NumeroAR = _numeroAR;
            dividaAtiva.DividaAtivaAI.DataTermoInicial = dividaAtiva.DividaAtivaAI.DataRecebimentoAR.Value.AddDays(29);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_A_Data_Do_Termo_For_Menor_Que_30_Dias_Da_DataPublicacaoDiarioOficial_E_A_Instância_Julgadora_For_Confea_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID = ETipoInstanciaJulgadora.Plenário_do_CONFEA;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.DataTermoInicial = (dividaAtiva.DividaAtivaAI.DataPublicacaoDiarioOficial ?? Today).AddDays(29);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_Data_De_Início_Dos_Juros_For_MinValue_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.DataInicioJuros = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_A_Data_De_Início_Dos_Juros_For_Menor_Que_A_Data_Do_Termo_Inicial_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.DataInicioJuros = dividaAtiva.DividaAtivaAI.DataTermoInicial.AddDays(-1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_O_Endereco_Do_Autuado_Estiver_Nulo_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.EnderecoAutuado = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_TipoProcessoValorID_For_Auto_de_Infração_E_O_Endereco_Do_Autuado_Não_Estiver_Valido_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.DividaAtivaAI = ObterDividaAI(dividaAtiva.DataRecebimento);
            dividaAtiva.DividaAtivaAI.EnderecoAutuado.EhValido = false;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_De_Uma_Dívida_Ativa_De_Auto_de_Infração_A_Dívida_Não_Deve_Possuir_Anuidades_Ativas()
        {
            var dividaAtiva = DividaAtiva();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.AnuidadesAtivas.Any());
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_De_Uma_Dívida_Ativa_De_Anuidade_A_Dívida_Não_Deve_Possuir_Auto_de_Infração_Ativo()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var boletoAnuidade1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guiaAnuidade1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boletoAnuidade1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(boletoAnuidade1.Valor)
                .ComDataVencimento(boletoAnuidade1.DataVencimento)
                .Criar();
            var tituloAnuidade1 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade1.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boletoAnuidade1.Valor)
                .ComSaldo(boletoAnuidade1.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guiaAnuidade1)
                .Criar();
            var anuidade1 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTotalDeParcelas(2)
                .ComAno(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio) - 1)
                .ComAnuidadeProfissionalID(10)
                .ComProfissionalSistemaID(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTitulo(tituloAnuidade1)
                .Criar();
            var boletoAnuidade2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(5412)
                .ComDataVencimento(Today.AddDays(9))
                .ComValor(600)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guiaAnuidade2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(14525)
                .ComBoleto(boletoAnuidade2)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(boletoAnuidade2.Valor)
                .ComDataVencimento(boletoAnuidade2.DataVencimento)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .Criar();
            var tituloAnuidade2 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade2.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boletoAnuidade2.Valor)
                .ComSaldo(boletoAnuidade2.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guiaAnuidade2)
                .Criar();
            var anuidade2 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTotalDeParcelas(2)
                .ComAno(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio))
                .ComAnuidadeProfissionalID(20)
                .ComProfissionalSistemaID(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTitulo(tituloAnuidade2)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(10)
                .AdicionarAnuidade(anuidade1)
                .AdicionarAnuidade(anuidade2)
                .Criar();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreNotEqual(ESituacaoDividaAtivaAI.ATIVA, dividaAtiva.DividaAtivaAI?.SituacaoValorID);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_De_Uma_Dívida_Ativa_De_Anuidade_De_Profissional_Que_Possua_As_Anuidades_Informadas_Ativas_O_Campo_AnuidadeProfissional_Deve_Estar_Preenchido()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.DividaAtivaAI = null;
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var boletoAnuidade1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guiaAnuidade1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boletoAnuidade1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(boletoAnuidade1.Valor)
                .ComDataVencimento(boletoAnuidade1.DataVencimento)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .Criar();
            var tituloAnuidade1 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade1.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boletoAnuidade1.Valor)
                .ComSaldo(boletoAnuidade1.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guiaAnuidade1)
                .Criar();
            var anuidade1 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTotalDeParcelas(2)
                .ComAno(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio) - 1)
                .ComAnuidadeProfissionalID(10)
                .ComProfissionalSistemaID(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTitulo(tituloAnuidade1)
                .Criar();
            var boletoAnuidade2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(5412)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(600)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guiaAnuidade2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(14525)
                .ComBoleto(boletoAnuidade2)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(boletoAnuidade2.Valor)
                .ComDataVencimento(boletoAnuidade2.DataVencimento)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .Criar();
            var tituloAnuidade2 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade2.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boletoAnuidade2.Valor)
                .ComSaldo(boletoAnuidade2.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guiaAnuidade2)
                .Criar();
            var anuidade2 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTotalDeParcelas(2)
                .ComAno(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio))
                .ComAnuidadeProfissionalID(20)
                .ComProfissionalSistemaID(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTitulo(tituloAnuidade2)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(10)
                .AdicionarAnuidade(anuidade1)
                .AdicionarAnuidade(anuidade2)
                .Criar();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.AnuidadesAtivas.All(a => a.AnuidadeProfissional != null));
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_De_Uma_Dívida_Ativa_De_Anuidade_De_Profissional_Que_Possua_As_Anuidades_Informadas_Ativas_Com_Todos_Os_Boletos_Pendentes_Todos_Os_Boletos_E_Suas_Guias_Devem_Ser_Cancelados()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.DividaAtivaAI = null;
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var boletoAnuidade1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guiaAnuidade1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boletoAnuidade1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio) - 1)
                .ComValor(boletoAnuidade1.Valor)
                .ComDataVencimento(boletoAnuidade1.DataVencimento)
                .Criar();
            var tituloAnuidade1 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade1.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boletoAnuidade1.Valor)
                .ComSaldo(boletoAnuidade1.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guiaAnuidade1)
                .Criar();
            var anuidade1 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTotalDeParcelas(2)
                .ComAno(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio) - 1)
                .ComAnuidadeProfissionalID(10)
                .ComProfissionalSistemaID(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTitulo(tituloAnuidade1)
                .Criar();
            var boletoAnuidade2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(5412)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(600)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guiaAnuidade2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(14525)
                .ComBoleto(boletoAnuidade2)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(boletoAnuidade2.Valor)
                .ComDataVencimento(boletoAnuidade2.DataVencimento)
                .ComExercicio(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio))
                .Criar();
            var tituloAnuidade2 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade2.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boletoAnuidade2.Valor)
                .ComSaldo(boletoAnuidade2.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guiaAnuidade2)
                .Criar();
            var anuidade2 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTotalDeParcelas(2)
                .ComAno(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio))
                .ComAnuidadeProfissionalID(20)
                .ComProfissionalSistemaID(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTitulo(tituloAnuidade2)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(10)
                .AdicionarAnuidade(anuidade1)
                .AdicionarAnuidade(anuidade2)
                .Criar();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.AnuidadesAtivas.All(a => !a.AnuidadeProfissional.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Any()));
            Assert.True(dividaAtiva.AnuidadesAtivas.All(a => a.AnuidadeProfissional.Titulo.Guias.All(g => g.Boleto.SituacaoValorID == ESituacaoBoleto.CANCELADO)));
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_De_Uma_Dívida_Ativa_De_Anuidade_De_Profissional_Que_Possua_As_Anuidades_Informadas_Ativas_Com_Boleto_Baixado_Todos_Os_Boletos_Pendentes_E_Suas_Guias_Devem_Ser_Cancelados()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.DividaAtivaAI = null;
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var boletoAnuidade1Parc1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var tituloMovimentoGuiaAnuidade1Parc1 = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComValor(boletoAnuidade1Parc1.Valor)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .Criar();
            var guiaAnuidade1Parc1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(2)
                .ComBoleto(boletoAnuidade1Parc1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio) - 1)
                .ComValor(boletoAnuidade1Parc1.Valor)
                .ComDataVencimento(boletoAnuidade1Parc1.DataVencimento)
                .AdicionarMovimento(tituloMovimentoGuiaAnuidade1Parc1)
                .Criar();
            var boletoAnuidade1Parc2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(3)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guiaAnuidade1Parc2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(4)
                .ComBoleto(boletoAnuidade1Parc2)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio) - 1)
                .ComValor(boletoAnuidade1Parc2.Valor)
                .ComDataVencimento(boletoAnuidade1Parc2.DataVencimento)
                .Criar();
            var tituloAnuidade1 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade1Parc2.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boletoAnuidade1Parc1.Valor + boletoAnuidade1Parc2.Valor)
                .ComSaldo(boletoAnuidade1Parc1.Valor + boletoAnuidade1Parc2.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guiaAnuidade1Parc1)
                .AdicionarGuia(guiaAnuidade1Parc2)
                .Criar();
            var anuidade1 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTotalDeParcelas(2)
                .ComAno(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio) - 1)
                .ComAnuidadeProfissionalID(10)
                .ComProfissionalSistemaID(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTitulo(tituloAnuidade1)
                .Criar();
            var boletoAnuidade2Parc1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(5)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(600)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var tituloMovimentoGuiaAnuidade2Parc1 = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComValor(boletoAnuidade2Parc1.Valor)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .Criar();
            var guiaAnuidade2Parc1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(6)
                .ComBoleto(boletoAnuidade2Parc1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio))
                .ComValor(boletoAnuidade2Parc1.Valor)
                .ComDataVencimento(boletoAnuidade2Parc1.DataVencimento)
                .AdicionarMovimento(tituloMovimentoGuiaAnuidade2Parc1)
                .Criar();
            var boletoAnuidade2Parc2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(7)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(600)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guiaAnuidade2Parc2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(8)
                .ComBoleto(boletoAnuidade2Parc2)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio))
                .ComValor(boletoAnuidade2Parc2.Valor)
                .ComDataVencimento(boletoAnuidade2Parc2.DataVencimento)
                .Criar();
            var tituloAnuidade2 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade2Parc2.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boletoAnuidade2Parc1.Valor + boletoAnuidade2Parc2.Valor)
                .ComSaldo(boletoAnuidade2Parc1.Valor + boletoAnuidade2Parc2.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guiaAnuidade2Parc1)
                .AdicionarGuia(guiaAnuidade2Parc2)
                .Criar();
            var anuidade2 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTotalDeParcelas(2)
                .ComAno(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio))
                .ComAnuidadeProfissionalID(20)
                .ComProfissionalSistemaID(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTitulo(tituloAnuidade2)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(10)
                .AdicionarAnuidade(anuidade1)
                .AdicionarAnuidade(anuidade2)
                .Criar();
            var guiasCancelarAnuidade1 = tituloAnuidade1.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.SaldoGuia > 0);
            var guiasCancelarAnuidade2 = tituloAnuidade2.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.SaldoGuia > 0);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.AnuidadesAtivas.All(a => a.AnuidadeProfissional.Titulo.Guias.Where(g => guiasCancelarAnuidade1.Any(gc => gc.GuiaID == g.GuiaID)).All(g => g.SituacaoValorID == ESituacaoGuia.CANCELADO)));
            Assert.True(dividaAtiva.AnuidadesAtivas.All(a => a.AnuidadeProfissional.Titulo.Guias.Where(g => guiasCancelarAnuidade1.Any(gc => gc.GuiaID == g.GuiaID)).All(g => g.Boleto.SituacaoValorID == ESituacaoBoleto.CANCELADO)));
            Assert.True(dividaAtiva.AnuidadesAtivas.All(a => a.AnuidadeProfissional.Titulo.Guias.Where(g => guiasCancelarAnuidade2.Any(gc => gc.GuiaID == g.GuiaID)).All(g => g.SituacaoValorID == ESituacaoGuia.CANCELADO)));
            Assert.True(dividaAtiva.AnuidadesAtivas.All(a => a.AnuidadeProfissional.Titulo.Guias.Where(g => guiasCancelarAnuidade2.Any(gc => gc.GuiaID == g.GuiaID)).All(g => g.Boleto.SituacaoValorID == ESituacaoBoleto.CANCELADO)));
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_De_Uma_Dívida_Ativa_De_Anuidade_De_Profissional_Que_Não_Possua_As_Anuidades_Informadas_Ativas_A_Dívida_Deve_Ser_Gerada()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.DividaAtivaAI = null;
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(10)
                .Criar();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(profissionalSistema);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            _geraAnuidadeProfissionalService.Verify(_ => _.GerarDividaAnuidade(It.IsAny<ProfissionalSistema>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_De_Uma_Dívida_Ativa_De_Anuidade_De_Empresa_Que_Possua_As_Anuidades_Informadas_Ativas_O_Campo_AnuidadeEmpresa_Deve_Estar_Preenchido()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.ProcessoAdministrativo.InteressadosAtivos.First().CpfCnpj = "14026047000139";
            dividaAtiva.DividaAtivaAI = null;
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PJ_Tributária_____Anuidades_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PJ_Tributária_____Anuidades_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var boletoAnuidade1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guiaAnuidade1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boletoAnuidade1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(boletoAnuidade1.Valor)
                .ComDataVencimento(boletoAnuidade1.DataVencimento)
                .Criar();
            var tituloAnuidade1 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade1.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boletoAnuidade1.Valor)
                .ComSaldo(boletoAnuidade1.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guiaAnuidade1)
                .Criar();
            var anuidade1 = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTotalDeParcelas(2)
                .ComAno(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio) - 1)
                .ComAnuidadeEmpresaID(10)
                .ComEmpresaSistemaID(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTitulo(tituloAnuidade1)
                .Criar();
            var boletoAnuidade2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(5412)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(600)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guiaAnuidade2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(14525)
                .ComBoleto(boletoAnuidade2)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(boletoAnuidade2.Valor)
                .ComDataVencimento(boletoAnuidade2.DataVencimento)
                .Criar();
            var tituloAnuidade2 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade2.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boletoAnuidade2.Valor)
                .ComSaldo(boletoAnuidade2.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guiaAnuidade2)
                .Criar();
            var anuidade2 = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTotalDeParcelas(2)
                .ComAno(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio))
                .ComAnuidadeEmpresaID(20)
                .ComEmpresaSistemaID(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTitulo(tituloAnuidade2)
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .AdicionarAnuidade(anuidade1)
                .AdicionarAnuidade(anuidade2)
                .Criar();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(empresaSistema);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.AnuidadesAtivas.All(a => a.AnuidadeEmpresa != null));
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_De_Uma_Dívida_Ativa_De_Anuidade_De_Empresa_Que_Possua_As_Anuidades_Informadas_Ativas_Com_Todos_Os_Boletos_Pendentes_Todos_Os_Boletos_E_Suas_Guias_Devem_Ser_Cancelados()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.ProcessoAdministrativo.InteressadosAtivos.First().CpfCnpj = "14026047000139";
            dividaAtiva.DividaAtivaAI = null;
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PJ_Tributária_____Anuidades_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PJ_Tributária_____Anuidades_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var boletoAnuidade1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guiaAnuidade1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boletoAnuidade1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio) - 1)
                .ComValor(boletoAnuidade1.Valor)
                .ComDataVencimento(boletoAnuidade1.DataVencimento)
                .Criar();
            var tituloAnuidade1 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade1.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boletoAnuidade1.Valor)
                .ComSaldo(boletoAnuidade1.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guiaAnuidade1)
                .Criar();
            var anuidade1 = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTotalDeParcelas(2)
                .ComAno(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio) - 1)
                .ComAnuidadeEmpresaID(10)
                .ComEmpresaSistemaID(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTitulo(tituloAnuidade1)
                .Criar();
            var boletoAnuidade2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(5412)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(600)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guiaAnuidade2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(14525)
                .ComBoleto(boletoAnuidade2)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio))
                .ComValor(boletoAnuidade2.Valor)
                .ComDataVencimento(boletoAnuidade2.DataVencimento)
                .Criar();
            var tituloAnuidade2 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade2.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boletoAnuidade2.Valor)
                .ComSaldo(boletoAnuidade2.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guiaAnuidade2)
                .Criar();
            var anuidade2 = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTotalDeParcelas(2)
                .ComAno(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio))
                .ComAnuidadeEmpresaID(20)
                .ComEmpresaSistemaID(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTitulo(tituloAnuidade2)
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .AdicionarAnuidade(anuidade1)
                .AdicionarAnuidade(anuidade2)
                .Criar();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(empresaSistema);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.AnuidadesAtivas.All(a => !a.AnuidadeEmpresa.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Any()));
            Assert.True(dividaAtiva.AnuidadesAtivas.All(a => a.AnuidadeEmpresa.Titulo.Guias.All(g => g.Boleto.SituacaoValorID == ESituacaoBoleto.CANCELADO)));
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_De_Uma_Dívida_Ativa_De_Anuidade_De_Empresa_Que_Possua_As_Anuidades_Informadas_Ativas_Com_Boleto_Baixado_Todos_Os_Boletos_Pendentes_E_Suas_Guias_Devem_Ser_Cancelados()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.ProcessoAdministrativo.InteressadosAtivos.First().CpfCnpj = "14026047000139";
            dividaAtiva.DividaAtivaAI = null;
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PJ_Tributária_____Anuidades_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PJ_Tributária_____Anuidades_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var boletoAnuidade1Parc1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var tituloMovimentoGuiaAnuidade1Parc1 = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComValor(boletoAnuidade1Parc1.Valor)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .Criar();
            var guiaAnuidade1Parc1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(2)
                .ComBoleto(boletoAnuidade1Parc1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio) - 1)
                .ComValor(boletoAnuidade1Parc1.Valor)
                .ComDataVencimento(boletoAnuidade1Parc1.DataVencimento)
                .AdicionarMovimento(tituloMovimentoGuiaAnuidade1Parc1)
                .Criar();
            var boletoAnuidade1Parc2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(3)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guiaAnuidade1Parc2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(4)
                .ComBoleto(boletoAnuidade1Parc2)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio) - 1)
                .ComValor(boletoAnuidade1Parc2.Valor)
                .ComDataVencimento(boletoAnuidade1Parc2.DataVencimento)
                .Criar();
            var tituloAnuidade1 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade1Parc2.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boletoAnuidade1Parc1.Valor + boletoAnuidade1Parc2.Valor)
                .ComSaldo(boletoAnuidade1Parc1.Valor + boletoAnuidade1Parc2.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guiaAnuidade1Parc1)
                .AdicionarGuia(guiaAnuidade1Parc2)
                .Criar();
            var anuidade1 = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTotalDeParcelas(2)
                .ComAno(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio) - 1)
                .ComAnuidadeEmpresaID(10)
                .ComEmpresaSistemaID(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTitulo(tituloAnuidade1)
                .Criar();
            var boletoAnuidade2Parc1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(5)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(600)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var tituloMovimentoGuiaAnuidade2Parc1 = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComValor(boletoAnuidade2Parc1.Valor)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .Criar();
            var guiaAnuidade2Parc1 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(6)
                .ComBoleto(boletoAnuidade2Parc1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio))
                .ComValor(boletoAnuidade2Parc1.Valor)
                .ComDataVencimento(boletoAnuidade2Parc1.DataVencimento)
                .AdicionarMovimento(tituloMovimentoGuiaAnuidade2Parc1)
                .Criar();
            var boletoAnuidade2Parc2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(7)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(600)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var guiaAnuidade2Parc2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(8)
                .ComBoleto(boletoAnuidade2Parc2)
                .ComExercicio(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio))
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(boletoAnuidade2Parc2.Valor)
                .ComDataVencimento(boletoAnuidade2Parc2.DataVencimento)
                .Criar();
            var tituloAnuidade2 = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boletoAnuidade2Parc2.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boletoAnuidade2Parc1.Valor + boletoAnuidade2Parc2.Valor)
                .ComSaldo(boletoAnuidade2Parc1.Valor + boletoAnuidade2Parc2.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guiaAnuidade2Parc1)
                .AdicionarGuia(guiaAnuidade2Parc2)
                .Criar();
            var anuidade2 = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTotalDeParcelas(2)
                .ComAno(dividaAtiva.AnuidadesAtivas.Max(a => a.Exercicio))
                .ComAnuidadeEmpresaID(20)
                .ComEmpresaSistemaID(10)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTitulo(tituloAnuidade2)
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .AdicionarAnuidade(anuidade1)
                .AdicionarAnuidade(anuidade2)
                .Criar();
            var guiasCancelarAnuidade1 = tituloAnuidade1.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.SaldoGuia > 0);
            var guiasCancelarAnuidade2 = tituloAnuidade2.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.SaldoGuia > 0);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(empresaSistema);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.AnuidadesAtivas.All(a => a.AnuidadeEmpresa.Titulo.Guias.Where(g => guiasCancelarAnuidade1.Any(gc => gc.GuiaID == g.GuiaID)).All(g => g.SituacaoValorID == ESituacaoGuia.CANCELADO)));
            Assert.True(dividaAtiva.AnuidadesAtivas.All(a => a.AnuidadeEmpresa.Titulo.Guias.Where(g => guiasCancelarAnuidade1.Any(gc => gc.GuiaID == g.GuiaID)).All(g => g.Boleto.SituacaoValorID == ESituacaoBoleto.CANCELADO)));
            Assert.True(dividaAtiva.AnuidadesAtivas.All(a => a.AnuidadeEmpresa.Titulo.Guias.Where(g => guiasCancelarAnuidade2.Any(gc => gc.GuiaID == g.GuiaID)).All(g => g.SituacaoValorID == ESituacaoGuia.CANCELADO)));
            Assert.True(dividaAtiva.AnuidadesAtivas.All(a => a.AnuidadeEmpresa.Titulo.Guias.Where(g => guiasCancelarAnuidade2.Any(gc => gc.GuiaID == g.GuiaID)).All(g => g.Boleto.SituacaoValorID == ESituacaoBoleto.CANCELADO)));
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_De_Uma_Dívida_Ativa_De_Anuidade_De_Empresa_Que_Não_Possua_As_Anuidades_Informadas_Ativas_A_Dívida_Deve_Ser_Gerada()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.ProcessoAdministrativo.InteressadosAtivos.First().CpfCnpj = "14026047000139";
            dividaAtiva.DividaAtivaAI = null;
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .Criar();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _empresaSistemaRepository.Setup(_ => _.ObterPorCnpj(It.IsAny<string>())).Returns(empresaSistema);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            _geraAnuidadeEmpresaService.Verify(_ => _.GerarDividaAnuidade(It.IsAny<EmpresaSistema>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_2_A_Situação_Do_Processo_Deve_Ser_Gerado()
        {
            var dividaAtiva = DividaAtiva();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.GERADO, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_2_A_Dívida_Deve_Possuir_Histórico_Com_Ação_Gerado()
        {
            var dividaAtiva = DividaAtiva();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _processoAdmPostagemService.Setup(_ => _.VincularControlePostagem(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdmPostagem(dividaAtiva.ProcessoAdministrativo, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.DataRecebimento, _usuarioLogado.UsuarioID));

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Gerado, dividaAtiva.Historicos.Last().AcaoValorID);
        }

        private DividaAtivaAI ObterDividaAI(DateTime dataRecebimentoProcesso)
        {
            var enderecoAutuado = EnderecoFiscalizacaoBuilder
                .CriarUmNovoEndereco()
                .ComEnderecoID(547)
                .ComCep("99999999")
                .ComBairro("Bairro")
                .ComComplemento("Complemento")
                .ComLogradouro("Logradouro")
                .ComMunicipioID(10)
                .ComNumero("159")
                .Criar();
            var processoAIInstanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComProcessoAIInstanciaJulgadoraID(1458)
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Instância")
                .Criar();
            return DividaAtivaAIBuilder
                .CriarUmaNovaDividaAtivaAI()
                .ComDividaAtivaID(1)
                .ComDataAutuacao(dataRecebimentoProcesso.AddYears(-4))
                .ComValorOriginal(500)
                .ComValorDevido(500)
                .ComIrregularidadeFiscalizadaID(50)
                .ComSituacaoPenalidade(ESituacaoPenalidadeDividaAtiva.Grau_mínimo)
                .ComDataTermoInicial(dataRecebimentoProcesso.AddDays(-60))
                .ComDataTermoInicial(dataRecebimentoProcesso.AddDays(-10))
                .ComEnderecoAutuado(enderecoAutuado)
                .ComTipoPublicacaoDiarioOficial(ETipoPublicacaoDiarioOficial.Federal)
                .ComDataPublicacaoDiarioOficial(dataRecebimentoProcesso.AddDays(-120))
                .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                .ComTipoProcesso(ETipoProcessoAutoInfracao.Revel)
                .ComProcessoAIInstanciaJulgadora(processoAIInstanciaJulgadora)
                .Criar();
        }
    }
}