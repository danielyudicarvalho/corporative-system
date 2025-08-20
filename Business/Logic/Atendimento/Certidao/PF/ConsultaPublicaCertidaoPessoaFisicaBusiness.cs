namespace Business.Logic.Atendimento.Certidao.PF
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Domain.Logic.ConstantTypes;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.IAtendimento;
    using System;
    using System.Linq;

    public class ConsultaPublicaCertidaoPessoaFisicaBusiness : BaseBusiness<CertidaoPessoaFisica>
    {
        private ICertidaoPessoaFisicaRepository _repository;
        private ICertidaoPessoaFisicaRepository repository => _repository ?? (_repository = new CertidaoPessoaFisicaRepository());

        public IQueryable<CertidaoPessoaFisica> Certidoes { get; set; }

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

        public void ValidaConsultaPublica(string valorGerado, string valorRecebido)
        {
            ValidarCaptcha(valorGerado, valorRecebido);

            if (string.IsNullOrWhiteSpace(Entidade.Numero.ToString()))
            {
                AdicionarMensagem("Informe o Código de controle da certidão", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
        }

        public void Obter()
        {
            Entidade = repository.Obter(x => x.Numero == Entidade.Numero);
            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem("Certidão não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            else if (Entidade.SituacaoValorID != ESituacaoCertidaoPessoaFisica.ATIVA)
            {
                EhValido = false;
                AdicionarMensagem($"Certidão não é válida pois o registro está {Entidade.SituacaoValorID.Descricao()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                Entidade = null;
            }
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}
