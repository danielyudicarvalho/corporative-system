namespace Application.AutoMapper
{
    using Anuidade;
    using Art;
    using Art.ObraServico;
    using Cadastro;
    using Diaria;
    using DividaAtiva;
    using GestaoDocumento;
    using global::AutoMapper;
    using Processo;
    using Reuniao;
    using SistemaLegado;
    public class AutomapperConfiguracao
    {
        public static void CriaMapeamentos()
        {
            Mapper.Initialize(x =>
            {
                x.AddProfile<AdministracaoMapper>();
                x.AddProfile<AnuidadeMapper>();
                x.AddProfile<AtendimentoMapper>();
                x.AddProfile<ArtMapper>();
                x.AddProfile<ArtObraServicoMapper>();
                x.AddProfile<ArtCargoFuncaoMapper>();
                x.AddProfile<AutenticacaoMapper>();
                x.AddProfile<CadastroMapper>();
                x.AddProfile<DividaAtivaMapper>();
                x.AddProfile<EleicaoMapper>();
                x.AddProfile<FiscalizacaoMapper>();
                x.AddProfile<FinanceiroMapper>();
                x.AddProfile<GestaoPessoalMapper>();
                x.AddProfile<ReceituarioMapper>();
                x.AddProfile<OuvidoriaMapper>();
                x.AddProfile<ProcessoAdministrativoMapper>();
                x.AddProfile<ProcessoAutoInfracaoMapper>();
                x.AddProfile<ProcessoAtendimentoMapper>();
                x.AddProfile<ProcessoAdmPostagemMapper>();
                x.AddProfile<RecuperacaoCreditoMapper>();
                x.AddProfile<PortalLegadoMapper>();
                x.AddProfile<ArtLegadoMapper>();
                x.AddProfile<AnuidadeLegadoMapper>();
                x.AddProfile<DiariaMapper>();
                x.AddProfile<ReuniaoMapper>();
                x.AddProfile<EstruturaMapper>();
                x.AddProfile<GeDocMapper>();
                x.AddProfile<PostagemMapper>();
            });
        }
    }
}