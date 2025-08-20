namespace Domain.Logic.Services.Autenticacao
{
    using System;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    public class WbsLogAcessoService : BaseService<WbsLogAcesso>, IWbsLogAcessoService
    {
        private readonly IWbsLogAcessoRepository repository;
        private readonly IUsuarioWbsRepository usuarioWbsRepository;
        public WbsLogAcessoService(IWbsLogAcessoRepository repository, IUsuarioWbsRepository usuarioWbsRepository) : base(repository)
        {
            this.repository = repository;
            this.usuarioWbsRepository = usuarioWbsRepository;
        }

        public WbsLogAcesso Inserir(WbsLogAcesso logAcesso)
        {
            if (!logAcesso.EstadoValido()) return logAcesso;

            if (Guid.TryParse(logAcesso.ChaveAcesso, out _))
                logAcesso.UsuarioWbsID = usuarioWbsRepository.ObterPorChaveDeAcesso(new Guid(logAcesso.ChaveAcesso))?.UsuarioWbsID;

            if(repository.Inserir(logAcesso))
                logAcesso.AdicionarMensagemDeSucesso("Log cadastrado com sucesso!");
            else
                logAcesso.AdicionarQuebraDeRegra("Não foi possivel cadastrar o log de acesso!");


            return logAcesso;
        }
    }
}
