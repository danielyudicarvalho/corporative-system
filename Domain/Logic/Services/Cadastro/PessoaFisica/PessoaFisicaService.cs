namespace Domain.Logic.Services.Cadastro.PessoaFisica
{
    using Commons.Util;
    using System.Transactions;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using ConstantTypes;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica;
    using Entities.Cadastro.PF;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    public class PessoaFisicaService : BaseService<PessoaFisica>, IPessoaFisicaService
    {
        private readonly IPessoaFisicaRepository repository;
        private readonly ICalendarioRepository calendarioRepository;
        private readonly IPessoaService pessoaService;
        private readonly IUsuarioService usuarioService;
        public PessoaFisicaService(IPessoaFisicaRepository repository, ICalendarioRepository calendarioRepository, IPessoaService pessoaService, IUsuarioService usuarioService) : base(repository)
        {
            this.repository = repository;
            this.calendarioRepository = calendarioRepository;
            this.pessoaService = pessoaService;
            this.usuarioService = usuarioService;
        }
        public PessoaFisica AtualizarCadastro(PessoaFisica pessoaFisica, string senha, UsuarioLogado usuarioLogado)
        {
            var pessoaBD = ObterPorID(pessoaFisica.PessoaID);

            if (!pessoaBD.EhValido) return pessoaBD;

            var usuario = usuarioService.Autenticar(usuarioLogado.CPF, senha);

            if (!usuario.EhValido)
            {
                pessoaFisica.AdicionarQuebrasDeRegra(usuario.ObterMensagens());
                return pessoaFisica;
            }

            pessoaBD.AtualizarCadastro(pessoaFisica, usuarioLogado.UsuarioID);
            pessoaBD.ValidarCadastroPessoa();

            if (!pessoaBD.EhValido) return pessoaBD;

            using (var transacao = new TransactionScope())
            {
                GerarLogEmail(pessoaBD, usuarioLogado);

                if (!pessoaBD.EhValido) return pessoaBD;

                pessoaBD.EhValido = repository.Atualizar(pessoaBD);

                if (pessoaBD.EhValido)
                    InformarAtualizacaoCadastral(pessoaBD, usuarioLogado);

                if (pessoaBD.EhValido)
                {
                    pessoaBD.AdicionarMensagemDeSucesso("Cadastro atualizado com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    pessoaBD.AdicionarQuebraDeRegra("Não foi possível atualizar o cadastro!");
                    transacao.Dispose();
                }

            }

            return pessoaBD;
        }
        public PessoaFisica ObterPorID(int pessoaID)
        {
            var pessoaFisica = repository.ObterPorID(pessoaID);


            if (pessoaFisica != null) return pessoaFisica;

            pessoaFisica = new PessoaFisica();
            pessoaFisica.AdicionarQuebraDeRegra("Pessoa não encontrada!");
            return pessoaFisica;
        }

        public PessoaFisica Editar(PessoaFisica pessoaFisica, UsuarioLogado usuarioLogado)
        {
            var pessoaBD = ObterPorID(pessoaFisica.PessoaID);

            if (!pessoaBD.EhValido) return pessoaBD;

            if (!usuarioLogado.EhFuncionarioDoCrea && pessoaBD.EhProfissionalDoSistemaConfeaCrea())
            {
                pessoaBD.AdicionarMensagem("Para atualizar seu cadastro você deve acessar a página <a href=\"/PessoaFisica/AtualizarMeusDados\">Clique aqui!</a>",ETipoMensagem.INFORMATIVO);
                return pessoaBD;
            }
            
            pessoaBD.Editar(pessoaFisica,usuarioLogado.UsuarioID);
            pessoaBD.ValidarCadastroPessoaFisica();
            
            if (!pessoaBD.EhValido) return pessoaBD;

            pessoaBD.UsuarioLogado = usuarioLogado;
            pessoaBD.Ativar(usuarioLogado.UsuarioID);

            using (var transacao = new TransactionScope())
            {
                GerarLogEmail(pessoaBD, usuarioLogado);

                if (!pessoaBD.EhValido) return pessoaBD;

                if (repository.Atualizar(pessoaBD))
                {
                    pessoaBD.AdicionarMensagemDeSucesso($"O cadastro do(a) {pessoaBD.Nome} foi atualizado com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    pessoaBD.AdicionarQuebraDeRegra($"Não foi possível atualizar o cadastro do(a) {pessoaBD.Nome}!");
                    transacao.Dispose();
                }
            }

            return pessoaBD;
        }

        private void InformarAtualizacaoCadastral(PessoaFisica pessoaBD, UsuarioLogado usuarioLogado)
        {
            if (!pessoaBD.EhValido) return;

            var calendario =
                calendarioRepository.ObterValidoPorTipoEPefilId(ETipoCalendario.Atualização_Cadastral, usuarioLogado.PerfilID);

            if (calendario == null) return;

            pessoaBD.InformarAtualizacaoCadastral(calendario, usuarioLogado.UsuarioID);

            if (!pessoaBD.EhValido) return;

            pessoaBD.EhValido = repository.Atualizar(pessoaBD);
        }
        private void GerarLogEmail(PessoaFisica pessoaPFBd, UsuarioLogado usuarioLogado)
        {
            if (!pessoaPFBd.EnviarEmailConfirmacao()) return;

            pessoaService.GerarLogEmail(pessoaPFBd, pessoaPFBd.NovoEmail, usuarioLogado);
        }
    }
}
