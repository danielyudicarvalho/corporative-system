namespace Test.Logic.Modules.Service.Cadastro.Pessoa.Simplificada
{
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Cadastro.PessoaJuridica;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PJ;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class PessoaSimplificadaServiceTest
    {
        [Test]
        public void Dada_Uma_Edição_Em_Que_A_Pessoa_Jurídica_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Editar()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            var pessoaJuridica = _service.EditarPJ(PessoaJuridicaTela(), _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        //[Test]
        //public void Dada_Uma_Edição_Em_Que_A_Situação_Da_Pessoa_Jurídica_Não_Seja_Ativa_Ou_Pendente_Não_Deve_Permitir_Editar()
        //{
        //    var pessoaJuridica = PessoaJuridicaValidaParaEdicao();
        //    pessoaJuridica.SituacaoValorID = ESituacaoPessoa.PRÉ_CADASTRO;
        //    _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaJuridica);
        //    _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

        //    pessoaJuridica = _service.EditarPJ(PessoaJuridicaTela(), _usuarioLogado);

        //    Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        //}

        [Test]
        public void Dada_Uma_Edição_Em_Que_O_Email_Informado_Seja_Inválido_Não_Deve_Permitir_Editar()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            pessoaJuridica.Email = "email";
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Edição_Em_Que_O_Email_Informado_Já_Esteja_Cadastrado_Não_Deve_Permitir_Editar()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .Criar();
            var pessoaJuridica = PessoaJuridicaTela();
            pessoaJuridica.Email = "email@gmail.com";
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>())).Returns(pessoa);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Edição_Em_Que_O_Nome_Fantasia_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Editar()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            pessoaJuridica.Nome = string.Empty;
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaTela);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Edição_Em_Que_A_Razão_Social_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Editar()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            pessoaJuridica.RazaoSocial = string.Empty;
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Edição_Em_Que_O_Endereço_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Editar()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            pessoaJuridica.Enderecos = new List<Endereco>();
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Edição_Em_Que_O_Cep_Do_Endereço_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Editar()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            pessoaJuridica.Enderecos.ToList().ForEach(e => e.Cep = string.Empty);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Edição_Em_Que_O_Bairro_Do_Endereço_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Editar()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            pessoaJuridica.Enderecos.ToList().ForEach(e => e.Bairro = string.Empty);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Edição_Em_Que_O_Logradouro_Do_Endereço_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Editar()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            pessoaJuridica.Enderecos.ToList().ForEach(e => e.Logradouro = string.Empty);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Edição_Em_Que_O_Numero_Do_Endereço_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Editar()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            pessoaJuridica.Enderecos.ToList().ForEach(e => e.Numero = string.Empty);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Edição_Em_Que_O_MunicipioID_Do_Endereço_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Editar()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            pessoaJuridica.Enderecos.ToList().ForEach(e => e.MunicipioID = 0);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Edição_Com_Telefone_E_O_Numero_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Editar()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            var telefone = TelefoneBuilder
                .CriarUmNovoTelefone()
                //.ComNumero("999999999")
                .ComDDD(ECodigoDDD._67.Descricao())
                .ComTipoTelefone(ETipoTelefone.CELULAR)
                .Criar();
            pessoaJuridica.Telefones.Add(telefone);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Edição_Com_Telefone_E_O_DDD_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Editar()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            var telefone = TelefoneBuilder
                .CriarUmNovoTelefone()
                .ComNumero("999999999")
                //.ComDDD(ECodigoDDD._67.Descricao())
                .ComTipoTelefone(ETipoTelefone.CELULAR)
                .Criar();
            pessoaJuridica.Telefones.Add(telefone);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Edição_Com_Telefone_E_O_Tipo_Do_Telefone_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Editar()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            var telefone = TelefoneBuilder
                .CriarUmNovoTelefone()
                .ComNumero("999999999")
                .ComDDD(ECodigoDDD._67.Descricao())
                //.ComTipoTelefone(ETipoTelefone.CELULAR)
                .Criar();
            pessoaJuridica.Telefones.Add(telefone);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.False(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Edição_Realizada_O_Campo_SituaçãoValorID_Deve_Ser_Ativo()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPessoa.ATIVO, (ESituacaoPessoa)pessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Edição_Realizada_O_Campo_TipoEmpresaValorID_Não_Deve_Sofrer_Alteração()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            var tipoEmpresaValorID = PessoaJuridicaValidaParaEdicao().TipoEmpresaValorID;
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(tipoEmpresaValorID, pessoaJuridica.TipoEmpresaValorID);
        }

        [Test]
        public void Dada_Uma_Edição_Realizada_A_Pessoa_Jurídica_Deve_Possuir_Endereço_De_Correspondência_Ativo()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.True(pessoaJuridica.PossuiEnderecoCorrespondenciaAtivo());
        }

        [Test]
        public void Dada_Uma_Edição_Realizada_Em_Que_Algum_Endereço_Tenha_Sido_Excluído_A_Pessoa_Jurídica_Deve_Possuir_Endereço_De_Correspondência_Excluído()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            var enderecosExcluidos = PessoaJuridicaValidaParaEdicao().Enderecos.Select(x => x.EnderecoID);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.True(pessoaJuridica.Enderecos.Where(x => enderecosExcluidos.Any(e => e == x.EnderecoID)).Any(x => x.SituacaoValorID == ESituacaoEndereco.EXCLUÍDO));
        }

        [Test]
        public void Dada_Uma_Edição_Realizada_Em_Que_Nenhum_Endereço_Tenha_Sido_Excluído_E_Tenha_Sido_Inserido_Um_Novo_A_Pessoa_Jurídica_Deve_Possuir_Endereços_De_Correspondência_Ativos()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            pessoaJuridica.Enderecos = pessoaJuridica.Enderecos.Union(PessoaJuridicaValidaParaEdicao().EnderecosValidos).ToList();
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaJuridica.Enderecos.Count, pessoaJuridica.EnderecosValidos.Count(e => e.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA));
        }

        [Test]
        public void Dada_Uma_Edição_Com_Telefone_Realizada_A_Pessoa_Jurídica_Deve_Possuir_Telefone()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            var telefone = TelefoneBuilder
                .CriarUmNovoTelefone()
                .ComNumero("999999999")
                .ComDDD("67")
                .ComTipoTelefone(ETipoTelefone.CELULAR)
                .Criar();
            pessoaJuridica.Telefones.Add(telefone);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.True(pessoaJuridica.Telefones.Any());
        }

        [Test]
        public void Dada_Uma_Edição_Realizada_Em_Que_Algum_Telefone_Tenha_Sido_Excluído_A_Quantidade_De_Telefones_Da_Pessoa_Jurídica_Deve_Ser_Os_Telefones_Informados_Pelo_Usuário()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            var pessoaJuridicaBD = PessoaJuridicaValidaParaEdicao();
            var telefone = TelefoneBuilder
                .CriarUmNovoTelefone()
                .ComNumero("999999999")
                .ComDDD(ECodigoDDD._67.Descricao())
                .ComTipoTelefone(ETipoTelefone.CELULAR)
                .ComSituacao(ESituacaoTelefone.ATIVO)
                .ComTelefoneID(10)
                .Criar();
            var quantidadeTelefones = pessoaJuridica.Telefones.Count;
            pessoaJuridicaBD.Telefones.Add(telefone);
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaJuridicaBD);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(quantidadeTelefones, pessoaJuridica.TelefonesValidos.Count());
        }

        [Test]
        public void Dada_Uma_Edição_Realizada_O_Campo_UsuarioAtualizacaoID_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.True(pessoaJuridica.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pessoaJuridica.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dada_Uma_Edição_Realizada_O_Campo_DataAtualizacao_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.True(pessoaJuridica.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, pessoaJuridica.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dada_Uma_Edição_Realizada_Os_Campos_NomeFantasia_RazaoSocial_Email_Devem_Corresponder_Aos_Valores_Informados_Na_Tela()
        {
            var pessoaJuridica = PessoaJuridicaTela();
            pessoaJuridica.Email = "teste@teste.com.br";
            var nomeFantasia = pessoaJuridica.Nome;
            var razaoSocial = pessoaJuridica.RazaoSocial;
            var email = pessoaJuridica.Email;
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaJuridicaValidaParaEdicao);

            pessoaJuridica = _service.EditarPJ(pessoaJuridica, _usuarioLogado);

            Assert.True(pessoaJuridica.EhValido, pessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(nomeFantasia, pessoaJuridica.Nome);
            Assert.AreEqual(razaoSocial, pessoaJuridica.RazaoSocial);
            Assert.AreEqual(email, pessoaJuridica.Email);
        }

        private PessoaJuridica PessoaJuridicaTela()
        {
            var endereco = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .ComBairro("Bairro")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComNumero("123456789")
                .ComMunicipioID(20)
                .Criar();
            return PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComNome("Nome Fantasia Tela")
                .ComRazaoSocial("Razão Social Tela")
                .AdicionarEndereco(endereco)
                .ComPessoaID(10)
                .Criar();
        }
        private PessoaJuridica PessoaJuridicaValidaParaEdicao()
        {
            var endereco1 = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComEnderecoID(1)
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .ComBairro("Bairro")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComNumero("123456")
                .ComMunicipioID(10)
                .ComEnderecoID(10)
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .Criar();


            return PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComCnpj("57847898000155")
                .ComNome("Nome Fantasia")
                .ComRazaoSocial("Razão Social")
                .AdicionarEndereco(endereco1)
                .ComPessoaID(10)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComTipoEmpresa(ETipoEmpresa.Leigo)
                .Criar();
        }
    }
}