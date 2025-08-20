namespace Repository.Logic.Modules.Administracao
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PJ;
    using IAdministracao;
    using System.Collections.Generic;
    using System.Linq;

    public class ServicoRepository : RepositorioGenerico<Servico, AdministracaoContext>, IServicoRepository
    {
        public bool InserirServico(Servico entidade)
        {
            if (entidade.AreasPermitidas.Any())
            {
                var areas = entidade.AreasPermitidas;
                entidade.AreasPermitidas = new List<Area>();
                foreach (var area in areas)
                    entidade.AreasPermitidas.Add(context.Area.First(x => x.AreaID == area.AreaID));
            }

            if (entidade.UsuariosPermitidos.Any())
            {
                var usuarios = entidade.UsuariosPermitidos;
                entidade.UsuariosPermitidos = new List<Usuario>();
                foreach (var usu in usuarios)
                    entidade.UsuariosPermitidos.Add(context.Usuario.First(x => x.UsuarioID == usu.UsuarioID));
            }
            dbSet.Add(entidade);

            return SalvarAlteracoes();

        }

        public bool AtualizarPermissoes(Servico entidade)
        {
            var servico = context.Servico.First(x => x.ServicoID == entidade.ServicoID);
            servico.AreasPermitidas.Clear();
            servico.UsuariosPermitidos.Clear();
            if (entidade.AreasPermitidas.Any())
            {
                foreach (var area in entidade.AreasPermitidas)
                    servico.AreasPermitidas.Add(context.Area.First(x => x.AreaID == area.AreaID));
            }

            if (entidade.UsuariosPermitidos.Any())
            {
                foreach (var usu in entidade.UsuariosPermitidos)
                    servico.UsuariosPermitidos.Add(context.Usuario.First(x => x.UsuarioID == usu.UsuarioID));
            }

            return SalvarAlteracoes();
        }

        public IQueryable<Servico> ObterServicosNaSolicitacaoAtendimento()
        {
            return ObterSomente(x => x.Solicitacoes.Any()).OrderBy(s => s.Descricao);
        }

        public IQueryable<Servico> ObterServicosNaSolicitacaoAtendimentoPF()
        {
            return ObterSomente(x => x.Solicitacoes.Any(s => s.Pessoa is PessoaFisica)).OrderBy(s => s.Descricao);
        }

        public IQueryable<Servico> ObterServicosNaSolicitacaoAtendimentoPJ()
        {
            return ObterSomente(x => x.Solicitacoes.Any(s => s.Pessoa is PessoaJuridica)).OrderBy(s => s.Descricao);
        }

        public IQueryable<Servico> ObterServicosNaSolicitacaoAtendimentoPorSolicitante(int pessoaID)
        {
            return ObterSomente(x => x.Solicitacoes.Any(s => s.PessoaID == pessoaID)).OrderBy(s => s.Descricao);
        }
    }
}