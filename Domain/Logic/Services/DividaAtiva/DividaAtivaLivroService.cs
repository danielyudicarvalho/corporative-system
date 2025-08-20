namespace Domain.Logic.Services.DividaAtiva
{
    using System.Collections.Generic;
    using System.Transactions;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    public class DividaAtivaLivroService : BaseService<DividaAtivaLivro>, IDividaAtivaLivroService
    {
        private readonly IDividaAtivaLivroRepository repository;
        private readonly INovoProcessoAdministrativoService processoAdmService;
        private readonly IPessoaJuridicaRepository pessoaJuridicaRepository;

        public DividaAtivaLivroService(IDividaAtivaLivroRepository repository, INovoProcessoAdministrativoService processoAdmService, IPessoaJuridicaRepository pessoaJuridicaRepository) : base(repository)
        {
            this.repository = repository;
            this.processoAdmService = processoAdmService;
            this.pessoaJuridicaRepository = pessoaJuridicaRepository;
        }

        public DividaAtivaLivro Novo(int exercicio, UsuarioLogado usuarioLogado)
        {
            DividaAtivaLivro livro;

            if (repository.ExisteAtivoParaExercicio(exercicio))
            {
                livro = new DividaAtivaLivro();
                livro.AdicionarQuebraDeRegra($"Já existe um lívro ativo para o exercíco {exercicio}");
                return livro;
            }

            using (var transacao = new TransactionScope())
            {

                var processoAdm = processoAdmService.Novo(new ProcessoAdministrativo(
                    ENivelAcessoProcessoAdministrativo.Público________Interno,
                    $"Livro de Registro da Dívida Ativa - {exercicio}",
                    EArea.ÁREA_DE_DÍVIDA_ATIVA,
                    EArea.ÁREA_DE_DÍVIDA_ATIVA,
                    EArea.ÁREA_DE_DÍVIDA_ATIVA,
                    ENaturezaProcessoAdministrativo.Digital,
                    EServico.Livro_de_Registro_da_Dívida_Ativa,
                    usuarioLogado.UsuarioID,
                    new List<ProcessoAdmInteressado>
                    {
                        new ProcessoAdmInteressado(
                            pessoaJuridicaRepository.ObterPorID(EPessoaRestritaECREA.CREA.ToInt16()))
                    }), usuarioLogado);


                if (!processoAdm.EhValido)
                {
                    livro = new DividaAtivaLivro();
                    livro.AdicionarQuebrasDeRegra(processoAdm.ObterMensagens());
                    transacao.Dispose();
                    return livro;
                }

                livro = new DividaAtivaLivro(processoAdm.ProcessoAdministrativoID, exercicio, usuarioLogado.UsuarioID);


                if (!livro.EstadoValido())
                    return livro;

                if (repository.Inserir(livro))
                {
                    livro.AdicionarMensagemDeSucesso("Livro cadastrado com suecesso!");
                    transacao.Complete();
                }
                else
                {
                    livro.AdicionarQuebraDeRegra("Não foi possível cadastrar o livro!");
                    transacao.Dispose();
                }
            }

            return livro;
        }

        public DividaAtivaLivro Finalizar(int dividaAtivaLivroID, UsuarioLogado usuarioLogado)
        {
            var livro = ObterPorID(dividaAtivaLivroID);

            if (!livro.EhValido) return livro;

            if (repository.ExisteTermoAguardandoAssinatura(dividaAtivaLivroID))
                livro.AdicionarQuebraDeRegra($"Existe(m) termo(s) de inscrição em dívida vinculados a este livro {livro.ProcessoAdministrativo?.NumeroProtocoloFormatado} aguardando assinatura!");

            livro.Finalizar(usuarioLogado.UsuarioID);

            if (!livro.EhValido) return livro;

            if (repository.Atualizar(livro))
                livro.AdicionarMensagemDeSucesso("Livro finalizado com sucesso!");
            else
                livro.AdicionarQuebraDeRegra("Não foi possível finalizar o livro!");

            return livro;
        }


        private DividaAtivaLivro ObterPorID(int id)
        {
            var livro = repository.ObterPorID(id);

            if (livro != null) return livro;

            livro = new DividaAtivaLivro();
            livro.AdicionarQuebraDeRegra("Livro não encontrado!");
            return livro;
        }
    }
}
