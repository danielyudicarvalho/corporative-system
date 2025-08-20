namespace Business.Logic.Autenticacao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Repository.Logic.Modules.Autenticacao;
    using Repository.Logic.Modules.IAutenticacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    public class PerfilBusiness : BaseBusiness<Perfil>
    {
        private readonly IPerfilRepository repository;
        private readonly IPerfilMetodoRepository _perfilMetodoRepository;
        public PerfilBusiness()
        {
            repository = new PerfilRepository();
            _perfilMetodoRepository = new PerfilMetodoRepository();
        }

        public void SalvarPerfilMetodo(UsuarioLogado usuarioLogado, int perfilID, List<int> modulosAcessoRapido, List<PerfilMetodo> metodos)
        {
            if (metodos == null || !metodos.Any()) return;

            var perfil = repository.Obter(x => x.PerfilID == perfilID);
            if (perfil == null)
            {
                AdicionarMensagem("Perfil não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            using (var transacao = new TransactionScope())
            {
                EhValido = _perfilMetodoRepository.Remover(perfil.MetodosAtivos.ToList());
                if (EhValido)
                {
                    var metodoBusiness = new MetodoBusiness();
                    foreach (var perfilMetodo in metodos)
                    {
                        metodoBusiness.Obter(perfilMetodo.MetodoID);
                        perfilMetodo.Metodo = metodoBusiness.Entidade;
                        perfil.Metodos.Add(perfilMetodo);
                    }

                    var moduloBusiness = new ModuloBusiness();
                    perfil.ModulosAcessoRapido.Clear();
                    foreach (var moduloID in modulosAcessoRapido)
                    {
                        moduloBusiness.Obter(moduloID);
                        perfil.ModulosAcessoRapido.Add(moduloBusiness.Entidade);
                    }

                    EhValido = repository.Atualizar(perfil);
                    if (EhValido) transacao.Complete();
                }
            }

            if (EhValido)
                AdicionarMensagem("Perfil atualizado com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarQuebraDeRegra("Não foi possível atualizar o perfil!");
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}