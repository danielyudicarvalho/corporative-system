namespace Business.Logic.Atendimento
{
    using Architecture;
    using Cadastro;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Atendimento;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.IAtendimento;
    using System;
    using System.Transactions;
    public class AnexoProcessoBusiness : BaseBusiness<AnexoProcesso>
    {
        private readonly IAnexoProcessoRepository repository;

        private AnexoBusiness _anexoBusiness;
        private AnexoBusiness anexoBusiness { get { return _anexoBusiness ?? (_anexoBusiness = new AnexoBusiness()); } }

        public AnexoProcessoBusiness()
        {
            repository = new AnexoProcessoRepository();
        }

        public AnexoProcesso Obter(int id)
        {
            return repository.Obter(x => x.AnexoProcessoID == id);
        }

        public Anexo ObterAnexo(int anexoProcessoID)
        {
            return anexoBusiness.Obter(anexoProcessoID, typeof(AnexoProcesso).FullName);
        }

        public void Excluir(int id)
        {
            var anexoProcesso = Obter(id);
            if (anexoProcesso == null)
            {
                AdicionarMensagem("Anexo não encontrado!", ETipoMensagem.ERRO);
                EhValido = false;
                return;
            }

            Excluir(anexoProcesso);
        }

        public void Excluir(AnexoProcesso anexoProcesso)
        {
            if (anexoProcesso == null)
            {
                AdicionarMensagem("Informe o Anexo!", ETipoMensagem.ERRO);
                EhValido = false;
                return;
            }

            using (var transacao = new TransactionScope())
            {
                EhValido = repository.Remover(anexoProcesso);

                if (EhValido)
                {
                    anexoBusiness.UsuarioLogado = UsuarioLogado;
                    anexoBusiness.Cancelar(anexoProcesso.AnexoProcessoID, typeof(AnexoProcesso).FullName);
                    EhValido = anexoBusiness.EhValido;
                }

                if (EhValido)
                {
                    AdicionarMensagem("Anexo excluído com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    AdicionarMensagem("Não foi possível excluir o anexo!", ETipoMensagem.ERRO);
                    transacao.Dispose();
                }
            }
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            if (Entidade == null)
            {
                AdicionarMensagem("Informe o Anexo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.ProcessoID == 0)
            {
                AdicionarMensagem("Informe o Processo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (string.IsNullOrEmpty(Entidade.Descricao))
            {
                AdicionarMensagem("Informe a Descrição!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.Anexo == null)
            {
                AdicionarMensagem("O arquivo do anexo está ausente!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido = true;
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public void Inserir(string nomeBanco)
        {
            if (!EstadoValido())
                return;

            using (var transacao = new TransactionScope())
            {
                EhValido = repository.Inserir(Entidade);

                if (EhValido)
                {
                    anexoBusiness.UsuarioLogado = UsuarioLogado;
                    Entidade.Anexo.NomeTabela = typeof(AnexoProcesso).FullName;
                    Entidade.Anexo.ChavePrimariaTabela = Entidade.AnexoProcessoID;
                    anexoBusiness.Entidade = Entidade.Anexo;

                    anexoBusiness.Inserir(nomeBanco);
                    if (!anexoBusiness.EhValido)
                    {
                        AdicionarMensagens(anexoBusiness.ObterMensagens());
                        EhValido = false;
                    }
                }

                if (EhValido)
                {
                    AdicionarMensagem("Arquivo anexado com sucesso!", ETipoMensagem.SUCESSO);
                    EhValido = true;
                    transacao.Complete();
                }
                else
                {
                    AdicionarMensagem("Não foi possível anexar o arquivo!", ETipoMensagem.ERRO);
                    EhValido = false;
                    transacao.Dispose();
                }
            }
        }
    }
}
