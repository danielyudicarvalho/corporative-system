namespace Business.Logic.Fiscalizacao.Auto
{
    using Application.Interfaces.Modules.Cadastro.Arquivo;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using Repository.Logic.Modules.Fiscalizacao.Auto;
    using Repository.Logic.Modules.IFiscalizacao.Auto;
    using System;
    using System.Linq;

    public class ConsultaPublicaAutoInfracaoBusiness : BaseBusiness<AutoInfracao>
    {
        private readonly IAutoInfracaoRepository repository;
        private AutoInfracaoBusiness autoInfracaoBusiness;

        public ConsultaAutoInfracao Consulta { get; set; }

        protected AutoInfracaoBusiness autoBusiness
        {
            get { return autoInfracaoBusiness ?? (autoInfracaoBusiness = new AutoInfracaoBusiness()); }
            set { autoInfracaoBusiness = value; }
        }

        public ConsultaPublicaAutoInfracaoBusiness()
        {
            repository = new AutoInfracaoRepository();
        }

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

        public void ObterAutoInfracao(string valorGerado, string valorRecebido, IAnexoApplication anexoApp)
        {
            ValidaConsultaPublica(valorGerado, valorRecebido);

            if (!EhValido)
                return;

            Entidade = repository.Obter(x => x.Protocolo.NumeroProtocolo == Consulta.NumeroProtocolo);
            CarregarAnexosDefesaRecurso(anexoApp);
        }

        public void ObterAutoInfracaoDetalhado(string valorGerado, string valorRecebido, IAnexoApplication anexoApp)
        {
            ValidaConsultaPublica(valorGerado, valorRecebido);

            if (!EhValido)
                return;

            ObterPorCpfCnpjENumero();
            CarregarAnexosDefesaRecurso(anexoApp);
        }

        public void GerarBoleto()
        {
            if (!EstadoValido()) return;

            ObterPorCpfCnpjENumero();

            if (Entidade == null)
            {
                AdicionarMensagem("Acesso Negado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            UsuarioLogado = new UsuarioLogado
            {
                CPF = Consulta.CpfCnpj,
                PerfilID = (int)EPerfil.LEIGO,
                UsuarioID = UsuarioSistemaID,
                GrupoAcessoID = (int)EGrupoAcesso.EXTERNO
            };

            autoBusiness.UsuarioLogado = UsuarioLogado;
            autoBusiness.GerarBoleto(Entidade.AutoInfracaoID);
            EhValido = autoBusiness.EhValido;
            AdicionarMensagens(autoBusiness.ObterMensagens());
        }

        public void ObterPorCpfCnpjENumero()
        {
            Entidade = repository.Obter(x => x.Protocolo.NumeroProtocolo == Consulta.NumeroProtocolo && x.CpfCnpj == Consulta.CpfCnpj);
        }

        protected override bool EstadoValido()
        {
            Consulta.NumeroProtocolo = Consulta.NumeroProtocolo.RemoveMascara();

            if (string.IsNullOrWhiteSpace(Consulta.NumeroProtocolo))
            {
                AdicionarMensagem("Informe o Número do Auto de Infração!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (!string.IsNullOrWhiteSpace(Consulta.CpfCnpj) && !Funcoes.ValidarCpfCnpj(Consulta.CpfCnpj))
            {
                AdicionarMensagem($"O CPF/CNPJ {Consulta.CpfCnpj} não é valido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }

        private void ValidaConsultaPublica(string valorGerado, string valorRecebido)
        {
            ValidarCaptcha(valorGerado, valorRecebido);

            EstadoValido();
        }
        private void CarregarAnexosDefesaRecurso(IAnexoApplication anexoApp)
        {
            if (Entidade != null && Entidade.Defesas.Any())
                Entidade.Defesas.ToList().ForEach(d => d.DefesaRecurso.Anexos = anexoApp.ObterAtivosPorChaveENomeTabela(d.DefesaRecursoID, typeof(DefesaRecurso).FullName));
        }
    }
}