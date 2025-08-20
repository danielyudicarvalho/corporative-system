namespace Wcf.Automapper
{
    using AutoMapper;
    using Cadastro;
    using Financeiro;

    static class AutomapperConfiguracao
    {
        public static void CriaMapeamentos()
        {
            Mapper.Initialize(x =>
            {
                x.AddProfile<CadastroMapper>();
                x.AddProfile<ProfissionalSistemaMapper>();
                x.AddProfile<CorreiosMapper>();
                x.AddProfile<FiscalizacaoMapper>();
                x.AddProfile<MobileMapper>();
                x.AddProfile<ConfeaMapper>();
                x.AddProfile<ReceitaMapper>();
                x.AddProfile<ConsultaPublicaMapper>();
                x.AddProfile<AutenticacaoMapper>();
                x.AddProfile<FinanceiroMapper>();
            });
        }
    }
}