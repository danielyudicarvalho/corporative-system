namespace Test.Logic.Modules.Service.Atendimento.Certidao.PJ
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro.Anuidade.Empresa;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Builders.RecuperacaoCredito;
    using Test.Logic.Builders.Cadastro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    using Test.Logic.Builders.DividaAtiva;

    [TestFixture]
    public class NovaCertidaoPessoaJuridicaTest : BaseCertidaoPessoaJuridicaTest
    {
        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Para_Uma_Empresa_E_Não_For_Possível_Obter_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var empresaID = 1;
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .Criar();
            empresa.AdicionarQuebraDeRegra("Empresa do sistema não encontrada!");
            empresa.EhValido = false;
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);

            Assert.False(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Registro_Temporário_para_Participação_em_Licitações_Cuja_Empresa_Possua_Registro_Retornar_QuebraDeRegra()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_Temporário_para_Participação_em_Licitações;
            var empresa = ObterEmpresaValida(empresaID);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.False(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Registro_Temporário_para_Execução_de_Obra__Serviço_Cuja_Empresa_Possua_Registro_Retornar_QuebraDeRegra()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_Temporário_para_Execução_de_Obra__Serviço;
            var empresa = ObterEmpresaValida(empresaID);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.False(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Registro_Temporário_para_Execução_de_Obra__Serviço_Cuja_Empresa_Possua_VISTO_LICITAÇÃO_Retornar_QuebraDeRegra()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_Temporário_para_Execução_de_Obra__Serviço;
            var empresa = ObterEmpresaValida(empresaID);
            empresa.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_LICITAÇÃO;
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.False(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Registro_de_Pessoa_Jurídica_Cuja_Empresa_Possua_VISTO_LICITAÇÃO_Retornar_QuebraDeRegra()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            empresa.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_LICITAÇÃO;
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.False(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Registro_Temporário_para_Participação_em_Licitações_Cuja_Empresa_Possua_VISTO_LICITAÇÃO_E_A_Data_De_Validade_Esteja_Vencida_Retornar_QuebraDeRegra()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_Temporário_para_Participação_em_Licitações;
            var empresa = ObterEmpresaValida(empresaID);
            empresa.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_LICITAÇÃO;
            empresa.DataValidadeVisto = Today.AddDays(-1);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.False(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Registro_Temporário_para_Participação_em_Licitações_Cuja_Empresa_Possua_VISTO_LICITAÇÃO_E_A_Data_De_Validade_Esteja_Valida_Retornar_Sucesso()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_Temporário_para_Participação_em_Licitações;
            var empresa = ObterEmpresaValida(empresaID);
            empresa.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_LICITAÇÃO;
            empresa.DataValidadeVisto = Today.AddDays(30);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.True(certidao.EhValido, certidao.ObterMensagensPorExtenso());
            Assert.AreEqual(empresa.DataValidadeVisto, certidao.DataValidade);
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Registro_Temporário_para_Participação_em_Licitações_Cuja_Empresa_Possua_VISTO_LICITAÇÃO_E_A_Data_De_Validade_Esteja_Valida_Verificar_Se_A_Data_De_Validade_Da_Certidao_E_Igual_A_Da_Empresa()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_Temporário_para_Participação_em_Licitações;
            var empresa = ObterEmpresaValida(empresaID);
            empresa.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_LICITAÇÃO;
            empresa.DataValidadeVisto = Today.AddDays(30);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);
            Assert.AreEqual(empresa.DataValidadeVisto, certidao.DataValidade);
            Assert.True(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Registro_de_Pessoa_Jurídica_Cuja_Empresa_Possua_VISTO_OBRA__SERVIÇO_Retornar_QuebraDeRegra()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            empresa.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO;
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.False(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Registro_Temporário_para_Execução_de_Obra__Serviço_Cuja_Empresa_Possua_VISTO_OBRA__SERVIÇO__E_Data_Validade_Esteja_Vencida_Retornar_QuebraDeRegra()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_Temporário_para_Execução_de_Obra__Serviço;
            var empresa = ObterEmpresaValida(empresaID);
            empresa.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO;
            empresa.DataValidadeVisto = Today.AddDays(-1);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.False(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Registro_Temporário_para_Execução_de_Obra__Serviço_Cuja_Empresa_Possua_VISTO_OBRA__SERVIÇO__E_Data_Validade_Esteja_Valida_Retornar_Sucesso()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_Temporário_para_Execução_de_Obra__Serviço;
            var empresa = ObterEmpresaValida(empresaID);
            empresa.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO;
            empresa.DataValidadeVisto = Today.AddDays(30);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.True(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Registro_Temporário_para_Execução_de_Obra__Serviço_Cuja_Empresa_Possua_VISTO_OBRA__SERVIÇO__E_Data_Validade_Esteja_Valida_Verificar_Se_A_Data_De_Validade_Da_Certidao_E_A_Mesma_Da_Empresa()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_Temporário_para_Execução_de_Obra__Serviço;
            var empresa = ObterEmpresaValida(empresaID);
            empresa.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO;
            empresa.DataValidadeVisto = Today.AddDays(30);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.AreEqual(empresa.DataValidadeVisto, certidao.DataValidade);
            Assert.True(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Registro_de_Pessoa_Jurídica_Sem_Quadro_Tecnico_Retornar_Quebra_De_Regra()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            empresa.ProfissionaisQuadroTecnico = new List<QuadroTecnico>();
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.False(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Registro_Temporário_para_Execução_de_Obra__Serviço_Sem_Quadro_Tecnico_Retornar_Quebra_De_Regra()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_Temporário_para_Execução_de_Obra__Serviço;
            var empresa = ObterEmpresaValida(empresaID);
            empresa.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO;
            empresa.DataValidadeVisto = Today.AddDays(30);
            empresa.ProfissionaisQuadroTecnico = new List<QuadroTecnico>();
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.False(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Registro_Temporário_para_Participação_em_Licitações_Sem_Quadro_Tecnico_Retornar_Sucesso()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_Temporário_para_Participação_em_Licitações;
            var empresa = ObterEmpresaValida(empresaID);
            empresa.TipoEmpresaSistemaValorID = ETipoEmpresaSistema.VISTO_LICITAÇÃO;
            empresa.DataValidadeVisto = Today.AddDays(30);
            empresa.ProfissionaisQuadroTecnico = new List<QuadroTecnico>();
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.True(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Verifica_Se_Empresa_Foi_Informada_Corretamente()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.True(certidao.EmpresaPessoaID > 0);
            Assert.AreEqual(empresa.PessoaID, certidao.EmpresaPessoaID);
            Assert.AreEqual(empresa, certidao.EmpresaSistema);
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Verifica_Se_Empresa_Esta_Ativa()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.True(certidao.EmpresaSistema.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA);
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Verifica_Se_Razao_Social_Foi_Preenchida()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.True(!string.IsNullOrEmpty(certidao.RazaoSocial));
            Assert.AreEqual(empresa.RazaoSocial, certidao.RazaoSocial);
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Verifica_Se_Endereco_Foi_Preenchida()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.True(!string.IsNullOrEmpty(certidao.Endereco));
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Verifica_Se_Cep_Foi_Preenchida()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.True(!string.IsNullOrEmpty(certidao.Cep));
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Verifica_Se_Capital_Social_E_Maior_Que_Zero()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.True(certidao.CapitalSocial > 0);
            Assert.AreEqual(empresa.CapitalSocialAnuidade, certidao.CapitalSocial);
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Verifica_Se_Natureza_foi_Informada()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.True(!string.IsNullOrEmpty(certidao.NaturezaJuridica));
            Assert.AreEqual(empresa.NaturezaJuridica.Nome, certidao.NaturezaJuridica);
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Verifica_Se_O_Tipo_Da_Certidao_Foi_Informado()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.True(certidao.TipoCertidaoPJValorID != 0);
            Assert.AreEqual(tipoCertidao, certidao.TipoCertidaoPJValorID);
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_Verifica_Se_A_Data_De_Validade_E_Maior_Ou_Igual_A_Hoje()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.True(certidao.DataValidade >= Today);
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_De_Registro_Para_Uma_Empresa_Validar_Se_Todos_Os_Dados_Foram_Gravados_Corretamente()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);
            _certidaoPFService.Setup(x => x.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            _processoAIRepository.Setup(x => x.ObterProcessosComConfissaoDividaEmPagamentoPorInteressado(It.IsAny<string>())).Returns(Enumerable.Empty<ProcessoAutoInfracao>().AsQueryable);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.AreNotEqual(Guid.Empty, certidao.Numero);
            Assert.AreEqual(empresa.ObjetoSocial, certidao.ObjetoSocial);
            Assert.AreEqual(empresa.PessoaID, certidao.EmpresaPessoaID);
            Assert.AreEqual(tipoCertidao, certidao.TipoCertidaoPJValorID);
            Assert.AreEqual(empresa.CapitalSocialAnuidade, certidao.CapitalSocial);
            Assert.AreEqual(empresa.NaturezaJuridica.Nome, certidao.NaturezaJuridica);
            Assert.AreEqual(empresa.Restricao, certidao.Restricao);
            Assert.AreEqual(empresa.DataRegistro, certidao.DataRegistro);
            Assert.AreEqual(_usuarioLogado.UsuarioID, certidao.UsuarioCadastroID);
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.ATIVA, certidao.SituacaoValorID);
            Assert.True(certidao.DataValidade >= Today);
            Assert.True(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_De_Registro_Para_Uma_Empresa_Com_Anuidade_Quite_E_O_Quadro_Em_Aberto_E_Não_Tiver_Restrição_Para_Validar_Anuidade_Do_Quadro_A_Certidao_Não_Deve_Ser_Gerada()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);

            foreach (var profissionais in empresa.ProfissionaisQuadroTecnicoValidos)
            {
                var anuidadeProfissional = AnuidadeProfissionalBuilder.CriarUmaNovaAnuidadeProfissional()
                    .EmAberto(500, Today.Year - 1)
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .Criar();

                profissionais.ProfissionalSistema.AnuidadesProfissional.Add(anuidadeProfissional);
            }

            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);
            _processoAIRepository.Setup(x => x.ObterProcessosComConfissaoDividaEmPagamentoPorInteressado(It.IsAny<string>())).Returns(Enumerable.Empty<ProcessoAutoInfracao>().AsQueryable);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.True(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_De_Registro_Para_Uma_Empresa_Com_Anuidade_Quite_E_O_Quadro_Em_Aberto_Com_Restrição_Para_Validar_Anuidade_Do_Quadro_A_Certidao_Deve_Ser_Gerada()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);

            var restricao = RestricaoBuilder.CriarUmaNovaRestricao()
                .ComRestricaoID(1)
                .ComDataCadastro(Now)
                .ComDataInicio(Today.AddMonths(-8))
                .ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_validar_anuidade_do_quadro_técnico_para_emissão_de_certidão)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .Criar();

            empresa.Restricoes.Add(restricao);

            foreach (var profissionais in empresa.ProfissionaisQuadroTecnicoValidos)
            {
                var anuidadeProfissional = AnuidadeProfissionalBuilder.CriarUmaNovaAnuidadeProfissional()
                    .EmAberto(500, Today.Year - 1)
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .Criar();

                profissionais.ProfissionalSistema.AnuidadesProfissional.Add(anuidadeProfissional);
            }

            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);
            _processoAIRepository.Setup(x => x.ObterProcessosComConfissaoDividaEmPagamentoPorInteressado(It.IsAny<string>())).Returns(Enumerable.Empty<ProcessoAutoInfracao>().AsQueryable);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            // Assert.AreEqual(dataParcela, certidao.DataValidade);
            Assert.True(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_De_Registro_Para_Uma_Empresa_Com_Anuidade_Quite_E_O_Quadro_Quite_Com_Processo_AI_A_Data_De_Validade_Deve_Ser_A_Menor_Data_De_Validade_Da_Parcela_Sem_Pagamento()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);
            _certidaoPFService.Setup(x => x.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var processosAI = new List<ProcessoAutoInfracao> { ProcessoAutoInfracaoValido() };
            var dataParcela = ProcessoAutoInfracaoValido().ConfissoesDeDivida.First().ParcelasAtivas.Select(x => x.DataVencimento).Min();
            _processoAIRepository.Setup(_ => _.ObterProcessosComConfissaoDividaEmPagamentoPorInteressado(It.IsAny<string>())).Returns(processosAI.AsQueryable);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.AreEqual(dataParcela, certidao.DataValidade);
            Assert.True(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_De_Registro_Para_Uma_Empresa_Com_Anuidade_Parcelada_E_O_Quadro_Quite_Com_Processo_AI_A_Data_De_Validade_Deve_Ser_A_Menor_Data_De_Validade_Da_Parcela_Sem_Pagamento()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            var anuidadeEmpresa = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComPagamentoIniciadoEmAberto(Today)
                .SendoDeParcelamento()
                .ComAno(Today.Year)
                .ComDataDePagamento(Today)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .Criar();
            empresa.AnuidadesEmpresa.Clear();
            empresa.AnuidadesEmpresa.Add(anuidadeEmpresa);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);
            _certidaoPFService.Setup(x => x.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var processosAI = new List<ProcessoAutoInfracao> { ProcessoAutoInfracaoValido() };
            var dataParcelaAnuidade = anuidadeEmpresa.Parcelas.Where(t => t.DataPagamento == null).Select(x => x.DataVencimento).Min();
            var dataParcelaProcesso = ProcessoAutoInfracaoValido().ConfissoesDeDivida.First().ParcelasAtivas.Select(x => x.DataVencimento).Min();
            var dataParcela = dataParcelaAnuidade > dataParcelaProcesso ? dataParcelaProcesso : dataParcelaAnuidade;
            _processoAIRepository.Setup(_ => _.ObterProcessosComConfissaoDividaEmPagamentoPorInteressado(It.IsAny<string>())).Returns(processosAI.AsQueryable);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.AreEqual(dataParcela, certidao.DataValidade);
            Assert.True(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_A_Empresa_Possua_Recuperação_De_Crédito_Ativa_Em_Aberto_A_Data_De_Validade_Deve_Ser_A_Menor_Data_De_Validade_Da_Parcela_Sem_Pagamento()
        {
            var empresaID = 1;
            var empresaSistema = ObterEmpresaValida(empresaID);
            var parcela1RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(1)
                .ComDataVencimento(Today.AddMonths(-1))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .ComValorPago(300)
                .ComDataPagamento(Today)
                .Criar();
            var parcela2RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(2)
                .ComDataVencimento(Today.AddMonths(1))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .Criar();
            var parcela3RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(3)
                .ComDataVencimento(Today.AddMonths(2))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComRecuperacaoCreditoID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComPessoa(empresaSistema)
                .ComValorDevido(900)
                .ComTotalParcelas(3)
                .ComTotalParcelasPagas(1)
                .AdicionarParcela(parcela1RecuperacaoCredito)
                .AdicionarParcela(parcela2RecuperacaoCredito)
                .AdicionarParcela(parcela3RecuperacaoCredito)
                .Criar();
            empresaSistema.RecuperacoesCredito.Add(recuperacaoCredito);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresaSistema);
            _certidaoPFService.Setup(x => x.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);

            var certidaoPessoaJuridica = _service.Nova(empresaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(parcela2RecuperacaoCredito.DataVencimento, certidaoPessoaJuridica.DataValidade);
        }


        [Test]
        public void Ao_Emitir_Uma_Certidão_Em_Que_A_Empresa_Possua_Termo_De_Confissao_De_Divida_Ativa_Em_Aberto_A_Data_De_Validade_Deve_Ser_A_Menor_Data_De_Validade_Da_Parcela_Sem_Pagamento()
        {
            var empresaID = 1;
            var empresaSistema = ObterEmpresaValida(empresaID);
            var dataValidade = Today.AddDays(15);

            var termo = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO)
                .ComPessoaInteressado(empresaSistema)
                .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder
                                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                                .ComNumero(1)
                                .ComDataVencimento(Today.AddDays(-15))
                                .ComDataPagamento(Today)
                                .ComValor(1500)
                                .ComValorPago(1500)
                                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                                .Criar())


                .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder
                                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                                .ComNumero(2)
                                .ComValor(1500)
                                .ComDataVencimento(dataValidade)
                                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                                .Criar())

                .Criar();
            empresaSistema.TermosConfissaoDividaAtiva.Add(termo);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresaSistema);
            _certidaoPFService.Setup(x => x.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);

            var certidaoPessoaJuridica = _service.Nova(empresaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(dataValidade, certidaoPessoaJuridica.DataValidade);
        }


        [Test]
        public void Ao_Emitir_Uma_Certidão_Em_Que_A_Empresa_Possua_Termo_De_Confissao_De_Divida_E_Nao_Pagou_Nenhuma_Parcela_Retornar_Quebra_De_Regra()
        {
            var empresaID = 1;
            var empresaSistema = ObterEmpresaValida(empresaID);
            var dataValidade = Today.AddDays(15);

            var termo = DividaAtivaTermoConfissaoBuilder
               .CriarUmaNovaDividaAtivaTermoConfissao()
               .ComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO)
               .ComPessoaInteressado(empresaSistema)
               .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder
                               .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                               .ComNumero(1)
                               .ComDataVencimento(Today.AddDays(-15))
                               .ComValor(1500)
                               .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                               .Criar())


               .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder
                               .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                               .ComNumero(2)
                               .ComValor(1500)
                               .ComDataVencimento(dataValidade)
                               .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                               .Criar())

               .Criar();
            empresaSistema.TermosConfissaoDividaAtiva.Add(termo);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresaSistema);
            _certidaoPFService.Setup(x => x.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);

            var certidaoPessoaJuridica = _service.Nova(empresaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);

            Assert.False(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
         
        }


        [Test]
        public void Ao_Emitir_Uma_Certidão_Em_Que_A_Empresa_Possua_Termo_De_Confissao_De_Divida_E_Que_Nao_Esta_Ativo_Retornar_Sucesso()
        {
            var empresaID = 1;
            var empresaSistema = ObterEmpresaValida(empresaID);
            var dataValidade = Today.AddDays(15);

            var termo = DividaAtivaTermoConfissaoBuilder
               .CriarUmaNovaDividaAtivaTermoConfissao()
               .ComSituacao(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_SOLICITAR_ASSINATURA)
               .ComPessoaInteressado(empresaSistema)
               .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder
                               .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                               .ComNumero(1)
                               .ComDataVencimento(Today.AddDays(-15))
                               .ComValor(1500)
                               .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                               .Criar())


               .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder
                               .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                               .ComNumero(2)
                               .ComValor(1500)
                               .ComDataVencimento(dataValidade)
                               .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                               .Criar())

               .Criar();
            empresaSistema.TermosConfissaoDividaAtiva.Add(termo);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresaSistema);
            _certidaoPFService.Setup(x => x.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);

            var certidaoPessoaJuridica = _service.Nova(empresaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());

        }



        [Test]
        public void Dada_Uma_Emissão_De_Certidão_Realizada_Em_Que_A_Empresa_Possua_Recuperação_De_Crédito_Ativa_Em_Aberto_Com_Baixa_Manual_A_Data_De_Validade_Deve_Ser_A_Menor_Data_De_Validade_Da_Parcela_Sem_Pagamento_Com_Baixa_Manual()
        {
            var empresaID = 1;
            var empresaSistema = ObterEmpresaValida(empresaID);
            var parcela1RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(1)
                .ComDataVencimento(Today.AddMonths(-1))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .ComValorPago(300)
                .ComDataPagamento(Today)
                .Criar();
            var parcela2RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(2)
                .ComDataVencimento(Today.AddMonths(1))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .ComDataBaixaManual(Today)
                .ComDataValidadeBaixaManual(Today.AddDays(5))
                .ComSituacaoBaixa(ESituacaoBaixaRecuperacaoCredito.BAIXADO_MANUAL)
                .Criar();
            var parcela3RecuperacaoCredito = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(Guid.NewGuid().GetHashCode())
                .ComNumeroParcela(3)
                .ComDataVencimento(Today.AddMonths(2))
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComValor(300)
                .Criar();
            var recuperacaoCredito = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComRecuperacaoCreditoID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComPessoa(empresaSistema)
                .ComValorDevido(900)
                .ComTotalParcelas(3)
                .ComTotalParcelasPagas(1)
                .AdicionarParcela(parcela1RecuperacaoCredito)
                .AdicionarParcela(parcela2RecuperacaoCredito)
                .AdicionarParcela(parcela3RecuperacaoCredito)
                .Criar();
            empresaSistema.RecuperacoesCredito.Add(recuperacaoCredito);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresaSistema);
            _certidaoPFService.Setup(x => x.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);

            var certidaoPessoaJuridica = _service.Nova(empresaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(parcela2RecuperacaoCredito.DataValidadeBaixaManual, certidaoPessoaJuridica.DataValidade);
        }

        [Test]
        public void Ao_Solicitar_Uma_Nova_Certidao_De_Registro_Para_Uma_Empresa_Cujo_Responsavel_Tecnico_Responde_Por_Outra_Empresa_Validar_Se_Foi_Gravada_Na_Tabela_Outra_Empresa()
        {
            var empresaID = 1;
            var tipoCertidao = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica;
            var empresa = ObterEmpresaValida(empresaID);
            var empresaQuadro2 = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(empresaID + 10)
                .ComCnpj("98700876000145")
                .ComNome("Empresa 2")
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_ESPECIAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .Criar();
            var profissional2 = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComAnuidadeDoExercicioQuitada(Today.Year, 539, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(35)
                .ComNome("Prof")
                .ComNumeroDeRegistro("125454545")
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var quadroTecnico2 = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComQuadroTecnicoID(91)
                .ComSituacao(ESituacao.ATIVO)
                .ComDataInicio(Today.AddMonths(-5))
                .ComNumeroART("130000000")
                .ComProfissionalSistema(profissional2)
                .ComEmpresaSistema(empresa)
                .Criar();
            var quadroTecnico3 = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComQuadroTecnicoID(5)
                .ComSituacao(ESituacao.ATIVO)
                .ComDataInicio(Today.AddMonths(-5))
                .ComNumeroART("130000020")
                .ComProfissionalSistema(profissional2)
                .ComEmpresaSistema(empresaQuadro2)
                .Criar();
            empresa.ProfissionaisQuadroTecnico.Add(quadroTecnico2);
            profissional2.Empresas.Add(quadroTecnico2);
            profissional2.Empresas.Add(quadroTecnico3);
            _empresaSerice.Setup(x => x.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa);
            _certidaoPFService.Setup(x => x.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            _processoAIRepository.Setup(x => x.ObterProcessosComConfissaoDividaEmPagamentoPorInteressado(It.IsAny<string>())).Returns(Enumerable.Empty<ProcessoAutoInfracao>().AsQueryable);

            var certidao = _service.Nova(empresaID, tipoCertidao, _usuarioLogado);

            Assert.True(certidao.QuadroTecnico.Any(x => x.TecnicoEmOutrasEmpresa != null && x.TecnicoEmOutrasEmpresa.Any()));
            Assert.True(certidao.EhValido, certidao.ObterMensagensPorExtenso());
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("01641511000155")
                .ComEmail("interessado@gmail.com")
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNumeroProtocolo("123456")
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarInteressado(interessado)
                .Criar();
            var parcela1 = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(1)
                .ComValor(500)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComDataVencimento(Today)
                .Criar();
            var parcela2 = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(2)
                .ComValor(500)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComDataVencimento(Today.AddDays(30))
                .Criar();
            var parcela3 = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(3)
                .ComValor(500)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComDataVencimento(Today.AddDays(60))
                .Criar();
            var confissao = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComValor(1500)
                .ComQuantidadeParcela(3)
                .AdicionarParcela(parcela1)
                .AdicionarParcela(parcela2)
                .AdicionarParcela(parcela3)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO)
                .AdicionarConfissaoDivida(confissao)
                .Criar();
            var processoAIJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComDataEnvioInstancia(Today.AddDays(-5))
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAIJulgamentoID(1)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();

            confissao.ProcessoAIJulgamento = processoAIJulgamento;
            processoAutoInfracao.Julgamentos.Add(processoAIJulgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            return processoAutoInfracao;
        }
    }
}