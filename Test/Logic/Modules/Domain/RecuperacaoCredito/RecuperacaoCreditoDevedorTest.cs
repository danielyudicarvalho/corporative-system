namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using Builders.Anuidade.Cobranca;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.PF;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Cadastro.PJ;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Ao_Validar_Passo_1_E_O_CpfCnpj_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.CpfCnpj = null;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Nome_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.Nome = null;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_De_Uma_PJ_E_O_Razao_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso1();
            recuperacaoCredito.RazaoSocial = null;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_De_Uma_PJ_E_Não_Possuir_Usuario_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso1();
            (recuperacaoCredito.Pessoa as PessoaJuridica)?.GrupoAcessos.Clear();

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Campo_PessoaID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.PessoaID = 0;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Campo_Pessoa_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.Pessoa = null;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Devedor_Não_Possuir_Endereco_De_Correspondencia_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.Pessoa.Enderecos.First().TipoEnderecoValorID = ETipoEndereco.COMERCIAL;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Devedor_PF_Não_Possuir_Usuario_Ativo_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            ((PessoaFisica)recuperacaoCredito.Pessoa).Usuarios.First().SituacaoUsuarioID = ESituacao.CANCELADO;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Calendario_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.Calendario = null;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Calendario_Não_Estiver_Valido_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.Calendario.SituacaoValorID = 0;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = 0;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_For_Anuidade_PF_E_A_Pessoa_Não_For_Profissional_Do_Sistema_Retornar_Quebra_De_Regra()
        {

            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("37794615879")
                .ComNome("Devedor Teste")
                .ComPessoaID(66)
                .ComEnderecoDeCorrespondecia()
                .Criar();

            var pessoaFisica = PessoaFisicaBuilder.CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .Criar();

            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.Pessoa = pessoaFisica;
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_For_Anuidade_PF_E_Não_Informar_Nenhuma_Anuidade_Retornar_Quebra_De_Regra()
        {

            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_For_Anuidade_PF_E_O_Exercício_Da_Anuidade_For_Maior_Que_A_Data_Limite_Do_Débito_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(15)
                .ComAnuidadeProfissional(((ProfissionalSistema)recuperacaoCredito.Pessoa).AnuidadesProfissional.First())
                .Criar();

            anuidade.AnuidadeProfissional.Ano = recuperacaoCredito.Calendario.DataLimiteDebito.Year + 1;
            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Validar_Passo_1_Em_Que_A_Recuperação_De_Crédito_Seja_De_Anuidade_PF_E_A_Anuidade_Selecionada_Seja_De_Renegociação_Com_Exercício_Posterior_A_Data_Limite_Do_Débito_E_Possua_Pagamento_Iniciado_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .DeRenegociacaoNivelSuperiorComDuasAnuidadesRenegociadas(_dataLimiteDebito.Year + 1, 500)
                .ComProfissionalSistema((ProfissionalSistema)recuperacaoCredito.Pessoa)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .Criar();
            foreach (var guia in anuidadeProfissional.Titulo.Guias)
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComValor(guia.Valor / 2)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComGuia(guia)
                    .ComTitulo(anuidadeProfissional.Titulo)
                    .Criar();
                guia.Movimentos.Add(tituloMovimento);
                anuidadeProfissional.Titulo.Movimentos.Add(tituloMovimento);
            }
            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(15)
                .ComAnuidadeProfissional(anuidadeProfissional)
                .Criar();
            anuidade.AnuidadeProfissional.Ano = recuperacaoCredito.Calendario.DataLimiteDebito.Year;
            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Validar_Passo_1_Em_Que_A_Recuperação_De_Crédito_Seja_De_Anuidade_PF_E_A_Anuidade_Selecionada_Seja_De_Renegociação_Sem_Exercício_Posterior_A_Data_Limite_Do_Débito_E_Possua_Pagamento_Iniciado_E_Não_Tenha_Selecionado_Ambos_Os_Exercícios_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;
            var anuidadeProfissional = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .DeRenegociacaoNivelSuperiorComDuasAnuidadesRenegociadas(_dataLimiteDebito.Year, 500)
                .ComProfissionalSistema((ProfissionalSistema)recuperacaoCredito.Pessoa)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .Criar();
            foreach (var guia in anuidadeProfissional.Titulo.Guias)
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComValor(guia.Valor / 2)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComGuia(guia)
                    .ComTitulo(anuidadeProfissional.Titulo)
                    .Criar();
                guia.Movimentos.Add(tituloMovimento);
                anuidadeProfissional.Titulo.Movimentos.Add(tituloMovimento);
            }
            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(15)
                .ComAnuidadeProfissional(anuidadeProfissional)
                .Criar();
            anuidade.AnuidadeProfissional.Ano = recuperacaoCredito.Calendario.DataLimiteDebito.Year - 1;
            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_For_Anuidade_PF_E_A_Anuidade_Estiver_Em_Cobranca_Com_Situação_Encaminhar_Para_Dívida_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            var anuidadePF = ((ProfissionalSistema)recuperacaoCredito.Pessoa).AnuidadesProfissional.First();


            var anuidadeExercicio = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .ComExercicio(anuidadePF.Ano)
                .ComDataCadastro(Now.AddDays(-20))
                .ComUsuarioCadastroID(95)
                .Criar();

            anuidadePF.ProfissionalSistema.AnuidadeCobrancas.Add(AnuidadeCobrancaBuilder.CriarUmaNovaAnuidadeCobranca()
                .ComProfissionalSistema(anuidadePF.ProfissionalSistema)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComDataCadastro(Now.AddDays(-20))
                .ComUsuarioCadastroID(95)
                .AdicionarExercicio(anuidadeExercicio)
                .Criar());

            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                  .CriarUmaNovaRecuperacaoCreditoAnuidade()
                  .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                  .ComDataCadastro(Now)
                  .ComUsuarioCadastroID(15)
                  .ComAnuidadeProfissional(anuidadePF)
                  .Criar();

            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_For_Anuidade_PF_E_A_Anuidade_Estiver_Quite_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            var anuidadePF = ((ProfissionalSistema)recuperacaoCredito.Pessoa).AnuidadesProfissional.First();

            anuidadePF.DataPagamento = Now;
            anuidadePF.TotalParcelasPagas = anuidadePF.TotalParcelas;

            foreach (var parcela in anuidadePF.ParcelasValidas)
            {
                parcela.DataPagamento = Now;
                parcela.ValorPago = 5;

            }

            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(15)
                .ComAnuidadeProfissional(anuidadePF)
                .Criar();

            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_For_Anuidade_PF_E_A_Anuidade_Não_For_Do_Tipo_Integral_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            var anuidadePF = ((ProfissionalSistema)recuperacaoCredito.Pessoa).AnuidadesProfissional.First();

            anuidadePF.TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;

            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(15)
                .ComAnuidadeProfissional(anuidadePF)
                .Criar();

            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_For_Anuidade_PF_E_A_Anuidade_E_A_Mesma_Ja_Estiver_Em_Outra_Recuperação_De_Crédito_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            var anuidadePF = ((ProfissionalSistema)recuperacaoCredito.Pessoa).AnuidadesProfissional.First();

            var anuidadeUtilizada = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComRecuperacaoCreditoID(15)
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(15)
                .ComAnuidadeProfissional(anuidadePF)
                .Criar();

            anuidadeUtilizada.RecuperacaoCredito = RecuperacaoCreditoBuilder.CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.PENDENTE)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Anuidade)
                .AdicionarAnuidade(anuidadeUtilizada)
                .Criar();

            anuidadePF.RecuperacoesCredito.Add(anuidadeUtilizada);


            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(15)
                .ComAnuidadeProfissional(anuidadePF)
                .Criar();

            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_For_Anuidade_PJ_E_A_Pessoa_Não_For_Empresa_Do_Sistema_Retornar_Quebra_De_Regra()
        {
            var pessoaJuridica = PessoaJuridicaBuilder.CriarUmaNovaPessoaJuridica()
                .ComEnderecoDeCorrespondecia()
                .ComCnpj("93254147000199")
                .ComRazaoSocial("Razao")
                .ComNome("Devedor Teste")
                .ComPessoaID(66)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComSenha("sdfsfafsdfdsfadsfs")
                .ComPessoaID(pessoaJuridica.PessoaID)
                .ComUsuarioGrupoAcessoPerfilEmpresa()
                .ComEmail("teste@teste.com")
                .Criar();
            pessoaJuridica.GrupoAcessos.Add(usuario.UsuarioGrupoAcessoPerfils.First().GrupoAcessoPerfil.GrupoAcesso);
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso1();
            recuperacaoCredito.Pessoa = pessoaJuridica;
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_For_Anuidade_PJ_E_Não_Informar_Nenhuma_Anuidade_Retornar_Quebra_De_Regra()
        {

            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_For_Anuidade_PJ_E_O_Exercício_Da_Anuidade_For_Maior_Que_A_Data_Limite_Do_Débito_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(15)
                .ComAnuidadeEmpresa(((EmpresaSistema)recuperacaoCredito.Pessoa).AnuidadesEmpresa.First())
                .Criar();

            anuidade.AnuidadeEmpresa.Ano = recuperacaoCredito.Calendario.DataLimiteDebito.Year + 1;
            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_For_Anuidade_PJ_E_A_Anuidade_Estiver_Quite_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            var anuidadePJ = ((EmpresaSistema)recuperacaoCredito.Pessoa).AnuidadesEmpresa.First();

            anuidadePJ.DataPagamento = Now;
            anuidadePJ.TotalParcelasPagas = anuidadePJ.TotalParcelas;

            foreach (var parcela in anuidadePJ.ParcelasAtivas)
            {
                parcela.DataPagamento = Now;
                parcela.ValorPago = 5;

            }

            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(15)
                .ComAnuidadeEmpresa(anuidadePJ)
                .Criar();

            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_For_Anuidade_PJ_E_A_Anuidade_Estiver_Em_Cobranca_Com_Situação_Encaminhar_Para_Dívida_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            var anuidadePJ = ((EmpresaSistema)recuperacaoCredito.Pessoa).AnuidadesEmpresa.First();

            var anuidadeExercicio = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .ComExercicio(anuidadePJ.Ano)
                .ComDataCadastro(Now.AddDays(-20))
                .ComUsuarioCadastroID(95)
                .Criar();

            anuidadePJ.EmpresaSistema.AnuidadeCobrancas.Add(AnuidadeCobrancaBuilder.CriarUmaNovaAnuidadeCobranca()
                .ComEmpresaSistema(anuidadePJ.EmpresaSistema)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComDataCadastro(Now.AddDays(-20))
                .ComUsuarioCadastroID(95)
                .AdicionarExercicio(anuidadeExercicio)
                .Criar());

            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(15)
                .ComAnuidadeEmpresa(anuidadePJ)
                .Criar();

            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_For_Anuidade_PJ_E_A_Anuidade_Não_For_Do_Tipo_Integral_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            var anuidadePJ = ((EmpresaSistema)recuperacaoCredito.Pessoa).AnuidadesEmpresa.First();

            anuidadePJ.TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;

            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(15)
                .ComAnuidadeEmpresa(anuidadePJ)
                .Criar();

            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Tipo_De_Dívida_For_Anuidade_PJ_E_A_Anuidade_E_A_Mesma_Ja_Estiver_Em_Outra_Recuperação_De_Crédito_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso1();
            recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID = ETipoDividaRecuperacaoCredito.Anuidade;

            var anuidadePJ = ((EmpresaSistema)recuperacaoCredito.Pessoa).AnuidadesEmpresa.First();

            var anuidadeUtilizada = RecuperacaoCreditoAnuidadeBuilder
             .CriarUmaNovaRecuperacaoCreditoAnuidade()
             .ComRecuperacaoCreditoID(15)
             .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
             .ComDataCadastro(Now)
             .ComUsuarioCadastroID(15)
             .ComAnuidadeEmpresa(anuidadePJ)
             .Criar();

            anuidadeUtilizada.RecuperacaoCredito = RecuperacaoCreditoBuilder.CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.PENDENTE)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Anuidade)
                .AdicionarAnuidade(anuidadeUtilizada)
                .Criar();

            anuidadePJ.RecuperacoesCredito.Add(anuidadeUtilizada);


            var anuidade = RecuperacaoCreditoAnuidadeBuilder
                .CriarUmaNovaRecuperacaoCreditoAnuidade()
                .ComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(15)
                .ComAnuidadeEmpresa(anuidadePJ)
                .Criar();

            recuperacaoCredito.Anuidades.Add(anuidade);

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_Passo_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.PassoValorID = 0;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_UsuarioCadastroID_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.UsuarioCadastroID = 0;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_E_O_DataCadastro_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.DataCadastro = MinValue;

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Validar_Passo_1_Em_Que_O_Devedor_Possua_Recuperação_De_Crédito_Com_Parcela_Vencida_Sem_Pagamento_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            var parcela = RecuperacaoCreditoParcelaBuilder
                .CriarUmaNovaRecuperacaoCreditoParcela()
                .ComRecuperacaoCreditoParcelaID(10)
                .ComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA)
                .ComDataVencimento(Today.AddDays(-1))
                .ComNumeroParcela(1)
                .ComValor(190)
                .Criar();
            var dividaAtiva = RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .Criar();
            var recuperacaoCreditoDividaAtiva = RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.ATIVA)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .AdicionarParcela(parcela)
                .AdicionarDividaAtiva(dividaAtiva)
                .Criar();
            recuperacaoCredito.Pessoa.RecuperacoesCredito.Add(recuperacaoCreditoDividaAtiva);

            recuperacaoCredito.ValidarPasso1();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_Para_PF_E_Atender_Todas_As_Regras_De_Negócio_Retornar_Sucesso()
        {
            var recuperacaoCredito = RecuperacaoCreditoPFValidaParaSalvarPasso1();
            recuperacaoCredito.ValidarPasso1();

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_1_Para_PJ_E_Atender_Todas_As_Regras_De_Negócio_Retornar_Sucesso()
        {
            var recuperacaoCredito = RecuperacaoCreditoPJValidaParaSalvarPasso1();
            recuperacaoCredito.ValidarPasso1();

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        private RecuperacaoCreditoCalendario ObterCalendarioValido()
        {
            return RecuperacaoCreditoCalendarioBuilder
                .CriarUmaNovaRecuperacaoCreditoCalendarioBuilder()
                .ComRecuperacaoCreditoCalendarioID(4)
                .ComExercicio(Today.Year)
                .ComDataInicio(Today.AddMonths(-1))
                .ComDataFim(Today.AddMonths(5))
                .ComDataLimiteDebito(_dataLimiteDebito)
                .ComQuantidadeMaximaParcelas(12)
                .ComUsuarioCadastroID(5)
                .ComSituacaoValorID(ESituacaoRecuperacaoCreditoCalendario.ATIVO)
                .ComDataCadastro(Today)
                .Criar();
        }
        private RecuperacaoCredito RecuperacaoCreditoPFValidaParaSalvarPasso1()
        {
            var calendario = ObterCalendarioValido();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("37794615879")
                .ComNome("Devedor Teste")
                .ComPessoaID(66)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder.CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComAnuidadeDoExercicioEmAberto(500, calendario.DataLimiteDebito.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComPessoa(profissional)
                .ComRecuperacaoCreditoCalendario(calendario)
                .ComSituacao(ESituacaoRecuperacaoCredito.PENDENTE)
                .ComPasso(EPassoRecuperacaoCredito.Passo_2________Dívida)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .ComRecuperacaoCreditoID(1)
                .ComUsuarioCadastroID(12)
                .ComDataCadastro(Now)
                .Criar();
        }
        private RecuperacaoCredito RecuperacaoCreditoPJValidaParaSalvarPasso1()
        {
            var calendario = ObterCalendarioValido();
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComCnpj("78232667000107")
                .ComNome("Devedor Teste")
                .ComRazaoSocial("Razao Teste")
                .ComPessoaID(66)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadeDoExercicioEmAberto(500, calendario.DataLimiteDebito.Year)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(1500)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComSenha("sdfsfafsdfdsfadsfs")
                .ComPessoaID(empresa.PessoaID)
                .ComUsuarioGrupoAcessoPerfilEmpresa()
                .ComEmail("teste@teste.com")
                .Criar();
            empresa.GrupoAcessos.Add(usuario.UsuarioGrupoAcessoPerfils.First().GrupoAcessoPerfil.GrupoAcesso);
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComPessoa(empresa)
                .ComRazaoSocial(empresa.RazaoSocial)
                .ComRecuperacaoCreditoCalendario(calendario)
                .ComSituacao(ESituacaoRecuperacaoCredito.PENDENTE)
                .ComPasso(EPassoRecuperacaoCredito.Passo_2________Dívida)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .ComRecuperacaoCreditoID(1)
                .ComUsuarioCadastroID(12)
                .ComDataCadastro(Now)
                .Criar();
        }
    }
}