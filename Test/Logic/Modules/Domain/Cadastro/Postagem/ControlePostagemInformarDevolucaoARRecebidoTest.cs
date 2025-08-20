namespace Test.Logic.Modules.Domain.Cadastro.Postagem
{
    using Builders.Cadastro.Postagem;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Cadastro.Correios;
    using global::Domain.Logic.Entities.Cadastro.Postagem;
    using global::Domain.Logic.Entities.Postagem;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public partial class ControlePostagemTest
    {
        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_O_Motivo_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var controlePostagem = ControlePostagemRecebido();

            controlePostagem.InformarDevolucaoARRecebido(ReceberTeste(), null, _usuarioLogado.UsuarioID);

            Assert.False(controlePostagem.EhValido, controlePostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_O_Motivo_Informado_Não_Seja_Devolvido_Após_Recebimento_Do_AR_Deve_Retornar_Quebra_De_Regra()
        {
            var controlePostagem = ControlePostagemRecebido();
            var motivo = MotivoDevolucao();
            motivo.MotivoDevolucaoARID = (int)EMotivoDevolucaoAR.AR_não_devolvido_pelos_correios;

            controlePostagem.InformarDevolucaoARRecebido(ReceberTeste(), motivo, _usuarioLogado.UsuarioID);

            Assert.False(controlePostagem.EhValido, controlePostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_O_Anexo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var controlePostagem = ControlePostagemRecebido();
            var receber = ReceberTeste();
            receber.Anexo = null;

            controlePostagem.InformarDevolucaoARRecebido(receber, MotivoDevolucao(), _usuarioLogado.UsuarioID);

            Assert.False(controlePostagem.EhValido, controlePostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_A_Data_Da_Devolução_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var controlePostagem = ControlePostagemRecebido();
            var receber = ReceberTeste();
            receber.DataDevolucao = null;

            controlePostagem.InformarDevolucaoARRecebido(receber, MotivoDevolucao(), _usuarioLogado.UsuarioID);

            Assert.False(controlePostagem.EhValido, controlePostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_A_Data_Da_Devolução_Seja_MinValue_Deve_Retornar_Quebra_De_Regra()
        {
            var controlePostagem = ControlePostagemRecebido();
            var receber = ReceberTeste();
            receber.DataDevolucao = MinValue;

            controlePostagem.InformarDevolucaoARRecebido(receber, MotivoDevolucao(), _usuarioLogado.UsuarioID);

            Assert.False(controlePostagem.EhValido, controlePostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_A_Data_Da_Devolução_Seja_Maior_Que_Hoje_Deve_Retornar_Quebra_De_Regra()
        {
            var controlePostagem = ControlePostagemRecebido();
            var receber = ReceberTeste();
            receber.DataDevolucao = Today.AddDays(1);

            controlePostagem.InformarDevolucaoARRecebido(receber, MotivoDevolucao(), _usuarioLogado.UsuarioID);

            Assert.False(controlePostagem.EhValido, controlePostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_A_Data_Da_Devolução_Seja_Menor_Que_A_Data_Do_Recebimento_Do_AR_Deve_Retornar_Quebra_De_Regra()
        {
            var controlePostagem = ControlePostagemRecebido();
            var receber = ReceberTeste();
            receber.DataDevolucao = controlePostagem.DataRecebimento.Value.AddDays(-1);

            controlePostagem.InformarDevolucaoARRecebido(receber, MotivoDevolucao(), _usuarioLogado.UsuarioID);

            Assert.False(controlePostagem.EhValido, controlePostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Que_Atenda_Aos_Requisitos_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var controlePostagem = ControlePostagemRecebido();

            controlePostagem.InformarDevolucaoARRecebido(ReceberTeste(), MotivoDevolucao(), _usuarioLogado.UsuarioID);

            Assert.True(controlePostagem.EhValido, controlePostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Realizado_O_Controle_De_Postagem_Deve_Possuir_Motivo_E_O_Motivo_Deve_Ser_Devolvido_Após_Recebimento()
        {
            var controlePostagem = ControlePostagemRecebido();

            controlePostagem.InformarDevolucaoARRecebido(ReceberTeste(), MotivoDevolucao(), _usuarioLogado.UsuarioID);

            Assert.True(controlePostagem.EhValido, controlePostagem.ObterMensagensPorExtenso());
            Assert.True(controlePostagem.MotivosDevolucaoAR.Any());
            Assert.True(controlePostagem.MotivosDevolucaoAR.Any(m => m.MotivoDevolucaoARID == (int)EMotivoDevolucaoAR.Devolvido_após_recebimento_do_AR));
        }

        private ReceberAR ReceberTeste()
        {
            return new ReceberAR
            {
                ControlePostagemID = 2,
                Anexo = new Anexo { Arquivo = new byte[5], NomeArquivo = "AR.pdf" },
                DataDevolucao = Today
            };
        }
        private ControlePostagem ControlePostagemRecebido()
        {
            return ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComDataCadastroAR(Now.AddDays(-1))
                .ComDataRecebimento(Now.AddDays(-1))
                .ComUsuarioCadastroID(5)
                .ComCep("79037100")
                .ComBairro("Bairro")
                .ComNome("Nome")
                .ComNumero("150")
                .ComMunicipioID(150)
                .ComLogradouro("Logradouro")
                .ComNumeroAR("JT158504897BR")
                .ComBairro("Bairro")
                .ComUsuarioCadastroID(15)
                .ComComplemento("Complemento")
                .ComDataPostagem(Today.AddDays(-10))
                .Criar();
        }
        private MotivoDevolucaoAR MotivoDevolucao()
        {
            return MotivoDevolucaoARBuilder
                .CriarUmNovoMotivoDevolucaoAR()
                .ComMotivoDevolucaoARID(EMotivoDevolucaoAR.Devolvido_após_recebimento_do_AR)
                .Criar();
        }
    }
}