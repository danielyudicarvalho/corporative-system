using Test.Logic.Builders.Processo.AutoInfracao;

namespace Test.Logic.Modules.Domain.Processo.Administrativo.Postagem
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Postagem;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Cadastro.Correios;
    using global::Domain.Logic.Entities.Cadastro.Postagem;
    using global::Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ProcessoAdmPostagemTest
    {
        [Test]
        public void Dado_Verifica_Se_Pode_Informar_Devolução_AR_Recebido_Em_Que_O_Processo_Administrativo_Não_Estiver_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            processoAdmPostagem.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;

            processoAdmPostagem.VerificaSePodeInformarDevolucaoARRecebido(_usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Informar_Devolução_AR_Recebido_Em_Que_O_Processo_Administrativo_Não_Tenha_Sido_Recebido_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            processoAdmPostagem.ProcessoAdministrativo.UsuarioRecebimentoAtualID = null;

            processoAdmPostagem.VerificaSePodeInformarDevolucaoARRecebido(_usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Informar_Devolução_AR_Recebido_Em_Que_O_Usuário_Logado_Não_Pertencer_A_Área_Atual_Do_Processo_Administrativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            processoAdmPostagem.ProcessoAdministrativo.AreaAtualID = 10000;

            processoAdmPostagem.VerificaSePodeInformarDevolucaoARRecebido(_usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Informar_Devolução_AR_Recebido_Em_Que_O_Processo_Administrativo_Seja_Restrito_E_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            processoAdmPostagem.ProcessoAdministrativo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            processoAdmPostagem.ProcessoAdministrativo.NivelAcessos.Clear();

            processoAdmPostagem.VerificaSePodeInformarDevolucaoARRecebido(_usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Informar_Devolução_AR_Recebido_Em_Que_O_Interessado_Do_Processo_Administrativo_Não_Estiver_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            processoAdmPostagem.ProcessoAdministrativo.Interessados.First().SituacaoValorID = ESituacao.INATIVO;

            processoAdmPostagem.VerificaSePodeInformarDevolucaoARRecebido(_usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Informar_Devolução_AR_Recebido_Em_Que_A_Área_Atual_Do_Processo_Administrativo_Seja_Diferente_Da_Área_De_Cadastro_Da_Postagem_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            processoAdmPostagem.AreaCadastroID = 10000;

            processoAdmPostagem.VerificaSePodeInformarDevolucaoARRecebido(_usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Informar_Devolução_AR_Recebido_Em_Que_O_Processo_Adm_Postagem_Não_Estiver_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            processoAdmPostagem.SituacaoValorID = ESituacaoProcessoAdmPostagem.CANCELADO;

            processoAdmPostagem.VerificaSePodeInformarDevolucaoARRecebido(_usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Verifica_Se_Pode_Informar_Devolução_AR_Recebido_Em_Que_A_Situação_Da_Postagem_Do_Processo_Adm_Postagem_Não_Seja_Recebido_AR_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            processoAdmPostagem.SituacaoPostagemValorID = ESituacaoPostagem.ENVIADO_AOS_CORREIOS;

            processoAdmPostagem.VerificaSePodeInformarDevolucaoARRecebido(_usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_O_Motivo_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();

            processoAdmPostagem.InformarDevolucaoARRecebido(ReceberTeste(), null, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_O_Motivo_Informado_Não_Seja_Devolvido_Após_Recebimento_Do_AR_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            var motivo = MotivoDevolucao();
            motivo.MotivoDevolucaoARID = (int)EMotivoDevolucaoAR.AR_não_devolvido_pelos_correios;

            processoAdmPostagem.InformarDevolucaoARRecebido(ReceberTeste(), motivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_O_Anexo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            var receber = ReceberTeste();
            receber.Anexo = null;

            processoAdmPostagem.InformarDevolucaoARRecebido(receber, MotivoDevolucao(), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_A_Data_Da_Devolução_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            var receber = ReceberTeste();
            receber.DataDevolucao = null;

            processoAdmPostagem.InformarDevolucaoARRecebido(receber, MotivoDevolucao(), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_A_Data_Da_Devolução_Seja_MinValue_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            var receber = ReceberTeste();
            receber.DataDevolucao = MinValue;

            processoAdmPostagem.InformarDevolucaoARRecebido(receber, MotivoDevolucao(), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_A_Data_Da_Devolução_Seja_Maior_Que_Hoje_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            var receber = ReceberTeste();
            receber.DataDevolucao = Today.AddDays(1);

            processoAdmPostagem.InformarDevolucaoARRecebido(receber, MotivoDevolucao(), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_A_Data_Da_Devolução_Seja_Menor_Que_A_Data_Do_Recebimento_Do_AR_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            var receber = ReceberTeste();
            receber.DataDevolucao = processoAdmPostagem.UltimoControlePostagem.DataRecebimento.Value.AddDays(-1);

            processoAdmPostagem.InformarDevolucaoARRecebido(receber, MotivoDevolucao(), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Que_Atenda_Aos_Requisitos_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();

            processoAdmPostagem.InformarDevolucaoARRecebido(ReceberTeste(), MotivoDevolucao(), _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Realizado_O_Último_Controle_De_Postagem_Deve_Possuir_Motivo_E_O_Motivo_Deve_Ser_Devolvido_Após_Recebimento()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();

            processoAdmPostagem.InformarDevolucaoARRecebido(ReceberTeste(), MotivoDevolucao(), _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.UltimoControlePostagem.MotivosDevolucaoAR.Any());
            Assert.True(processoAdmPostagem.UltimoControlePostagem.MotivosDevolucaoAR.Any(m => m.MotivoDevolucaoARID == (int)EMotivoDevolucaoAR.Devolvido_após_recebimento_do_AR));
        }



        [Test]
        public void Ao_Informar_Devolução_De_AR_Cujo_Controle_Possua_Vinculo_Com_Julgamento_Do_Processo_AI_A_Data_Do_Termo_Inicial_Deve_Ser_Limpa()
        {
            var processoAdmPostagem = ProcessoAdmPostagemRecebido();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComDataPrevisaoTermoInicial(Now.AddDays(-30))
                .ComProcessoAIJulgamentoID(1)
                .Criar();

            julgamento.ProcessoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAIJulgamentoValidoID(1)
                .AdicionarJulgamento(julgamento)
                .Criar();


            processoAdmPostagem.ProcessoAIJulgamentos.Add(julgamento);

            processoAdmPostagem.InformarDevolucaoARRecebido(ReceberTeste(), MotivoDevolucao(), _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(null, processoAdmPostagem.ProcessoAIJulgamentos.Last().DataPrevisaoTermoInicial);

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
        private ProcessoAdmPostagem ProcessoAdmPostagemRecebido()
        {
            var controle = ControlePostagemBuilder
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
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("76686842630")
                .ComNome("Interessado")
                .ComPessoaID(105)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área")
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .ComUsuarioRecebimentoAtual(usuario)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(159)
                .ComPessoa(pessoa)
                .ComNome(pessoa.Nome)
                .ComCpfCnpj(pessoa.CpfCnpj)
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            processoAdministrativo.Interessados.Add(interessado);
            return ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComAreaCadastro(area)
                .ComUltimoControlePostagem(controle)
                .ComPessoa(pessoa)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComSituacaoPostagem(ESituacaoPostagem.RECEBIDO_AR)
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