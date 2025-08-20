using System;
using System.Linq;
using System.Linq.Expressions;
using Commons.Util;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Fiscalizacao;
using Domain.Logic.Entities.Poco.Fiscalizacao;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Endereco;
using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Endereco;
using LinqKit;

namespace Domain.Logic.Services.Fiscalizacao.Endereco
{
    public class ConsultaEnderecoFiscalizacaoService : BaseService<EnderecoFiscalizacao>, IConsultaEnderecoFiscalizacaoService
    {
        private readonly IEnderecoFiscalizacaoRepository repository;
        private Expression<Func<EnderecoFiscalizacao, bool>> predicado;

        public ConsultaEnderecoFiscalizacaoService(IEnderecoFiscalizacaoRepository  repository) : base(repository)
        {
           this.repository = repository;
        }

        public ConsultaEnderecoMaps ObterEnderecoObraServicoFichaVisitaParaApresentarNoMapa(ConsultaEnderecoMaps consultaEnderecoMaps)
        {
            consultaEnderecoMaps.EstadoValido();
            if (!consultaEnderecoMaps.EhValido)
                return consultaEnderecoMaps;

            PrepararParametrosDaConsulta(consultaEnderecoMaps);

            consultaEnderecoMaps.Enderecos = repository.ObterSomenteComPredicado(predicado).ToList().Where(x=>x.CoordenadaGeografica.EstadoValido());

            if(!consultaEnderecoMaps.Enderecos.Any())
                consultaEnderecoMaps.AdicionarMensagem("Não foi encontrada Ficha de Visita no período informado!",ETipoMensagem.INFORMATIVO);

            return consultaEnderecoMaps;
        }


        private void PrepararParametrosDaConsulta(ConsultaEnderecoMaps consultaEnderecoMaps)
        {
            predicado = PredicateBuilder.New<EnderecoFiscalizacao>();
            predicado = p => true;

            if (consultaEnderecoMaps.MunicipioID != null)
                predicado = predicado.And(e => e.MunicipioID == consultaEnderecoMaps.MunicipioID);


            if (consultaEnderecoMaps.TipoLocalMotivoFiscalizacaoID != null)
            {
                predicado = predicado.And(e => e.FichasEnderecoObra.Any(x =>
                    x.TipoLocalMotivoFiscalizacaoID == consultaEnderecoMaps.TipoLocalMotivoFiscalizacaoID));
            }

            if (consultaEnderecoMaps.AreaID != null)
                predicado = predicado.And(e => e.FichasEnderecoObra.Any(f => f.Responsaveis.Any(t =>
                    t.Atividades.Any(a => a.AreasModalidade.Any(m => m.AreaID == (int) consultaEnderecoMaps.AreaID)))));


            int pessoaCreaID = 2;
            string cnpjCrea = "15417520000171";

            predicado = predicado.And(e =>
                                        !e.NaoEncontradoNoGoogle &&
                                            e.Municipio.UnidadeFederativaID == (int)EUF.MS &&
                                            e.CoordenadaGeograficaID.HasValue &&
                                                e.FichasEnderecoObra.Any(x =>
                                                                           x.DataVisita >= consultaEnderecoMaps.DataInicial && x.DataVisita <= consultaEnderecoMaps.DataFinal
                                                                                && x.SituacaoValorID != ESituacaoFichaVisita.PENDENTE
                                                                                    && x.LocalObraServicoMotivoFiscalizacao.PermiteVisualizarMapa
                                                                                        && x.PessoaContratanteID != pessoaCreaID && x.CpfCnpjContratante != cnpjCrea));

        }




    }
}
