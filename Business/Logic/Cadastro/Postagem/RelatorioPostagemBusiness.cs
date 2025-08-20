using System;
using Business.Architecture;
using Business.Logic.Cadastro.Correios;
using Commons.Util;
using Domain.Logic.Entities.Cadastro.Postagem;
using Repository.Logic.Modules.Cadastro.Postagem;
using Repository.Logic.Modules.ICadastro.IPostagem;

namespace Business.Logic.Cadastro.Postagem
{
    public class RelatorioPostagemBusiness : BaseBusiness<RelatorioPostagem>
    {
        private readonly IRelatorioPostagemRepository repository;

        private ConvenioCorreiosBusiness correiosBusiness;
        public ConvenioCorreiosBusiness CorreiosBusiness
        {
            get { return correiosBusiness ?? (correiosBusiness = new ConvenioCorreiosBusiness()); }
            set { correiosBusiness = value; }
        }


        public RelatorioPostagemBusiness()
        {
            repository = new RelatorioPostagemRepository();
        }


        public void Inserir()
        {
            if (!EstadoValido()) return;

            var convenio = CorreiosBusiness.ObterConvenioAtivo();
            if (convenio == null)
            {
                EhValido = false;
                AdicionarMensagem("Não existe convênio do correio ativo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            Entidade.ConvenioCorreiosID = convenio.ConvenioCorreiosID;
            Entidade.DataCadastro = DateTime.Now;
            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;

            if (repository.Inserir(Entidade))
                AdicionarMensagem("Relatório de Postagem cadastrado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar o Relatório de Postagem!", ETipoMensagem.ERRO);
                EhValido = false;
            }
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

        protected override bool EstadoValido()
        {
            if (Entidade.DataPostagem == new DateTime())
            {
                AdicionarMensagem("Informe a Data da postagem!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            return EhValido;
        }
    }
}
