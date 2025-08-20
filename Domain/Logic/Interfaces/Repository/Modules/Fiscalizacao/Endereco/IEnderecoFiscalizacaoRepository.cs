using System.Collections.Generic;
using Domain.Logic.Entities.Fiscalizacao;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Endereco
{
    public interface IEnderecoFiscalizacaoRepository : IBaseRepositorio<EnderecoFiscalizacao>
    {
        IEnumerable<EnderecoFiscalizacao> ObterEnderecoObraServicoFichaVisitaParaAtualizarCoordenadaGoogleMaps();
    }
}
