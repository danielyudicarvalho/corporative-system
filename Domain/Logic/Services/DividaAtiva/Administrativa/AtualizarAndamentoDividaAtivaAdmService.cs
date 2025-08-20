namespace Domain.Logic.Services.DividaAtiva.Administrativa
{
    using Architecture;
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;

    public class AtualizarAndamentoDividaAtivaAdmService : BaseService<DividaAtiva>, IAtualizarAndamentoDividaAtivaAdmService
    {
        private new readonly IDividaAtivaRepository _repository;

        public AtualizarAndamentoDividaAtivaAdmService(IDividaAtivaRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public DividaAtiva AtualizarAndamento(int dividaAtivaID, string descricao, UsuarioLogado usuarioLogado)
        {
            var divida = _repository.ObterPorID(dividaAtivaID);
            if (divida == null)
            {
                divida = new DividaAtiva();
                divida.AdicionarQuebraDeRegra("Dívida ativa não encontrada!");
                return divida;
            }

            divida.AtualizarAndamento(descricao, usuarioLogado.UsuarioID);

            if (divida.EhValido && _repository.Atualizar(divida))
                divida.AdicionarMensagem("Andamento atualizado com sucesso!", ETipoMensagem.SUCESSO);
            else
                divida.AdicionarQuebraDeRegra("Não foi possível atualizar o andamento!");

            return divida;
        }
    }
}