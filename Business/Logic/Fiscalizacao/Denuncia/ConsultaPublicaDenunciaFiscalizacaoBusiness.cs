namespace Business.Logic.Fiscalizacao.Denuncia
{
    using Application.Interfaces.Modules.Cadastro.Arquivo;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;
    using Repository.Logic.Modules.Fiscalizacao.Denuncia;
    using Repository.Logic.Modules.IFiscalizacao.Denuncia;
    using System;

    public class ConsultaPublicaDenunciaFiscalizacaoBusiness : BaseBusiness<ConsultaDenunciaFiscalizacao>
    {
        private readonly IDenunciaFiscalizacaoRepository repository;
        public DenunciaFiscalizacao Denuncia { get; set; }

        public ConsultaPublicaDenunciaFiscalizacaoBusiness()
        {
            repository = new DenunciaFiscalizacaoRepository();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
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

        public void ValidaConsultaPublica(string valorGerado, string valorRecebido, IAnexoApplication anexoApp)
        {
            ValidarCaptcha(valorGerado, valorRecebido);

            Entidade.NumeroProtocolo = Entidade.NumeroProtocolo.RemoveMascara();
            Entidade.CPFDenunciante = Entidade.CPFDenunciante.RemoveMascara();

            if (string.IsNullOrWhiteSpace(Entidade.NumeroProtocolo))
            {
                AdicionarMensagem("Informe o Número do Protocolo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            else if (!string.IsNullOrWhiteSpace(Entidade.CPFDenunciante))
                Denuncia = repository.Obter(x => x.Protocolo.NumeroProtocolo == Entidade.NumeroProtocolo && x.CPFDenunciante == Entidade.CPFDenunciante);
            else
                Denuncia = repository.Obter(x => x.Protocolo.NumeroProtocolo == Entidade.NumeroProtocolo);

            if (Denuncia != null) Denuncia.Anexos = anexoApp.ObterAtivosPorChaveENomeTabela(Denuncia.DenunciaFiscalizacaoID, typeof(DenunciaFiscalizacao).FullName);
        }
    }
}