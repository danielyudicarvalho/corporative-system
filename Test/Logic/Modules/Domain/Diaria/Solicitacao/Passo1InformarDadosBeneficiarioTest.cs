namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using System;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using NUnit.Framework;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Estado_Valido_Dados_Beneficiário_Em_Que_A_Pessoa_Física_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.PessoaFisicaID = 0;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Beneficiário_Em_Que_A_Pessoa_Física_Não_Possua_Dados_Bancários_E_Chave_Pix_Ativos_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.PessoaFisica.ContasBancarias.Clear();
            solicitacao.PessoaFisica.ChavesPix.Clear();

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Beneficiário_Em_Que_O_Tipo_Do_Beneficiário_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.TipoBeneficiarioValorID = 0;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Beneficiário_Em_Que_O_Nome_Do_Beneficiário_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.Nome = null;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Beneficiário_Em_Que_O_Nome_Do_Beneficiário_Não_Seja_Igual_Ao_Do_Beneficiário_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.Nome = $"{solicitacao.PessoaFisica.Nome} teste";

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Beneficiário_Em_Que_O_Beneficiário_Seja_Colaborador_Ativo_Em_Que_O_Tipo_Do_Beneficiário_Não_Corresponda_Ao_Cargo_Do_Enquadramento_Ativo_Ou_Não_Seja_Do_Tipo_Convidado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.TipoBeneficiarioValorID = ETipoBeneficiario.Empregado;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Beneficiário_Em_Que_O_Beneficiário_Não_Seja_Colaborador_Em_Que_O_Tipo_Do_Beneficiário_Não_Seja_Convidado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.PessoaFisica.Colaboradores.Clear();
            solicitacao.TipoBeneficiarioValorID = ETipoBeneficiario.Inspetor;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Beneficiário_Em_Que_O_Tipo_Da_Participação_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.TipoParticipacaoValorID = 0;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Beneficiário_Em_Que_A_Última_Ação_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.UltimaAcaoValorID = 0;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Em_Que_Id_Estiver_Vazio_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.Id = Guid.Empty;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Dados_Beneficiário_Em_Que_A_Solicitação_De_Diária_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.EstadoValido();

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }
    }
}