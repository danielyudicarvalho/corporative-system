using Commons.Util;
using Domain.Architecture;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Processo.Administrativo.Classificacao;
using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo.Classificacao;
using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.Classificacao;

namespace Domain.Logic.Services.Processo.Administrativo.Classificacao
{
    public class ClassificacaoProcessoAdmService : BaseService<ClassificacaoProcessoAdm>, IClassificacaoProcessoAdmService
    {
        private readonly IClassificacaoProcessoAdmRepository repository;
        public ClassificacaoProcessoAdmService(IClassificacaoProcessoAdmRepository repository) : base(repository)
        {
            this.repository = repository;
        }
        public ClassificacaoProcessoAdm Nova(ClassificacaoProcessoAdm classificacaoProcessoAdm, UsuarioLogado usuarioLogado)
        {
            var novaClassificacao = new ClassificacaoProcessoAdm(classificacaoProcessoAdm,usuarioLogado.UsuarioID);

            if (!novaClassificacao.EstadoValido()) return novaClassificacao;

           if(repository.ExisteClassificacaoParaOServico(novaClassificacao.Descricao,novaClassificacao.ServicoID))
               novaClassificacao.AdicionarQuebraDeRegra($"A classificação {novaClassificacao.Descricao} já foi cadastrada!");

           if(novaClassificacao.EhValido && repository.Inserir(novaClassificacao))
               novaClassificacao.AdicionarMensagem($"A classificação {novaClassificacao.Descricao} cadastrada com sucesso!",ETipoMensagem.SUCESSO);
           else
               novaClassificacao.AdicionarQuebraDeRegra($"Não foi possível cadastrar a classificação {novaClassificacao.Descricao}!");

            return novaClassificacao;
        }
    }
}
