using Commons.Util;
using Domain.Architecture;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Fiscalizacao.Auto;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Auto;
using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Auto;
using static System.DateTime;

namespace Domain.Logic.Services.Fiscalizacao.Auto
{
    public class ValidarEmissaoBoletoAutoInfracaoService : BaseService<AutoInfracao>, IValidarEmissaoBoletoAutoInfracaoService
    {
        private readonly IAutoInfracaoRepository repository;

        public ValidarEmissaoBoletoAutoInfracaoService(IAutoInfracaoRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public AutoInfracao PodeEmitirSegundaViaBoletoAutoInfracao(int tituloID, UsuarioLogado usuarioLogado)
        {
            var  autoInfracao = repository.Obter(x => x.TituloID == tituloID);

            if (autoInfracao == null)
            {
                autoInfracao = new AutoInfracao();
                autoInfracao.AdicionarQuebraDeRegra("Auto de Infração não encontrado!");
                return autoInfracao;
            }

            ValidaSituacaoEPrazoParaGerarBoleto(autoInfracao,usuarioLogado);

            return autoInfracao;
        }

        private void ValidaSituacaoEPrazoParaGerarBoleto(AutoInfracao autoInfracao, UsuarioLogado usuarioLogado)
        {
            if (!autoInfracao.PodeGerarBoleto && !autoInfracao.PodeGerarSegundaViaBoleto)
                autoInfracao.AdicionarQuebraDeRegra($"A situação do auto de infração é {autoInfracao.SituacaoValorID.Descricao()}, portanto não é possível Gerar o boleto!");

            if (!usuarioLogado.EhFuncionarioDoCrea && autoInfracao.ControlePostagemAutoInfracaoID.HasValue && autoInfracao.UltimoControlePostagem.DataRecebimento.HasValue
                && (Today - autoInfracao.UltimoControlePostagem.DataRecebimento.Value).Days >= 10)
                autoInfracao.AdicionarQuebraDeRegra("O prazo de apresentação de defesa trascorreu, então apenas o funcionários do CREA podem gerar 2ª via boleto");
        }
    }
}
