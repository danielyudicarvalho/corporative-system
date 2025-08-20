namespace Data.Logic.Modules.Tarefa
{
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Interfaces.Repository.Modules.Tarefa;
    using Domain.Logic.Entities.Tarefa;
    public class TarefaRepository : BaseRepositorio<Tarefa, ECreaContext>, ITarefaRepository
    {
        public Tarefa ObterPorTarefaID(int tarefaID)
        {
            return Obter(x => x.TarefaID == tarefaID);
        }
        public int QuantidadeSolicitacaoConcluidaUsuario(int usuarioID)
        {
            return ContarSomente(x => x.SituacaoValorID == ESituacaoTarefa.ENCERRADA && x.UsuarioCadastroID == usuarioID && !x.EncerradaLida);
        }

        public int QuantidadeOcorrenciaPendenteArea(int usuarioID)
        {
            return ContarSomente(x => x.UltimoApontamento.SituacaoValorApontamentoID == ESituacao.PENDENTE && x.UltimoApontamento.UsuarioID == null && x.UltimoApontamento.Area.PessoasAreas.Any(_ => _.Pessoa.Usuarios.Any(u=>u.UsuarioID == usuarioID) && _.DataFinal == null));
        }

        public int QuantidadeOcorrenciaPendenteUsuario(int usuarioID)
        {
            return ContarSomente(x => x.UltimoApontamento.SituacaoValorApontamentoID == ESituacao.PENDENTE && x.UltimoApontamento.UsuarioID == usuarioID);
        }

    }
}
