namespace Data.Logic.Modules.Fiscalizacao.Endereco
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Endereco;
    using System.Collections.Generic;
    using System.Linq;

    public class EnderecoFiscalizacaoRepository : BaseRepositorio<EnderecoFiscalizacao, ECreaContext>, IEnderecoFiscalizacaoRepository
    {
        public IEnumerable<EnderecoFiscalizacao> ObterEnderecoObraServicoFichaVisitaParaAtualizarCoordenadaGoogleMaps()
        {
            return ObterSomente(e => !e.NaoEncontradoNoGoogle && !e.CoordenadaGeograficaID.HasValue && e.Municipio.UnidadeFederativaID == (int)EUF.MS
                && e.FichasEnderecoObra.Any(x => x.SituacaoValorID != ESituacaoFichaVisita.PENDENTE && x.TipoLocalMotivoFiscalizacaoID != (int)ETipoLocalObraServico.Cartório
                    && x.PessoaContratanteID != 2 && x.CpfCnpjContratante != "15417520000171"));
        }
    }
}