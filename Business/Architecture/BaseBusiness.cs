/*************************************************************
 * 
 ************************************************************* 
 * Base para todas as Business
 * 
 * Sistema eCrea
 * All rights reserved ©.	
 * 
 * Criado por: João
 * Data da criação: 10/09/2015
 * Modificado por: 
 * Data da modificação: 
 * Observação: 
 * ***********************************************************
*/

namespace Business.Architecture
{
    using System;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.Entities.Cadastro;
    using Logic.Cadastro;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Administracao;

    public abstract class BaseBusiness<E> where E : class
    {
        private readonly List<Mensagem> mensagensBusiness;
        public E Entidade { get; set; }
        public UsuarioLogado UsuarioLogado { get; set; }
        public Func<string, MensagemPadrao, bool> EnviarEmailNotificador { get; set; }
        public abstract void ConsultarPaginacao();
        protected abstract void PrepararParametrosDaConsulta();
        protected abstract int ContarPaginacao();
        public ConfiguracaoSistema ConfiguracaoSistema;
        protected const int UsuarioSistemaID = 1;

        protected const int CreaPessoaJuridicaID = 2;

        public int QtdtItens { get; set; }
        public int QtdPaginas { get; set; }
        public int PaginaAtual { get; set; }
        public int LimitePorPagina { get; set; }

        /// <summary>
        /// Informa se o estado do objeto ainda é válido após ser manipulado pela business.
        /// </summary>
        public bool EhValido { get; set; }

        protected abstract bool EstadoValido();

        protected BaseBusiness()
        {
            mensagensBusiness = new List<Mensagem>();
            EhValido = true;
            LimitePorPagina = (int)ELimite.MINIMO_POR_PAGINA;
            UsuarioLogado = new UsuarioLogado();
        }

        /// <summary>
        /// Adiciona um objeto mensagem na lista de mensagens.
        /// </summary>
        /// <param name="mensagem">Mensagem</param>
        protected void AdicionarMensagem(Mensagem mensagem)
        {
            mensagensBusiness.Add(mensagem);
        }

        /// <summary>
        /// Remove as mensagens da coleção.
        /// </summary>
        protected void LimparMensagem()
        {
            mensagensBusiness.Clear();
        }

        /// <summary>
        /// Remove as mensagens da coleção pelo tipo informado.
        /// </summary>
        protected void LimparMensagem(ETipoMensagem tipoMensagem)
        {
            mensagensBusiness.RemoveAll(m => m.Tipo == tipoMensagem);
        }

        /// <summary>
        /// Adiciona uma mensagem.
        /// </summary>
        /// <param name="mensagem">string</param>
        /// <param name="mensagemTipo">ETipoMensagem</param>
        protected void AdicionarMensagem(string mensagem, ETipoMensagem mensagemTipo)
        {
            if (mensagemTipo == ETipoMensagem.ERRO)
                mensagem = "Não foi possível realizar a operação! " + mensagem;

            mensagensBusiness.Add(new Mensagem(mensagem, mensagemTipo));
        }

        /// <summary>
        /// Adiciona umna lista de mensagens.
        /// </summary>
        protected void AdicionarMensagens(List<Mensagem> mensagens)
        {
            foreach (var msg in mensagens)
                mensagensBusiness.Add(msg);
        }

        /// <summary>
        /// Adiciona uma mensagem na lista de mensagens e atribui o estado valido para falso.
        /// </summary>
        /// <param name="mensagem">Mensagem</param>
        protected void AdicionarQuebraDeRegra(string mensagem)
        {
            AdicionarMensagem(mensagem, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;
        }

        public void AdicionarQuebrasDeRegra(List<Mensagem> mensagens)
        {
            AdicionarMensagens(mensagens);
            EhValido = false;
        }

        public void AdicionarMensagemDeSucesso(string mensagem)
        {
            AdicionarMensagem(mensagem, ETipoMensagem.SUCESSO);
        }

        /// <summary>
        /// Retorna as mensagens.
        /// </summary>
        public List<Mensagem> ObterMensagens()
        {
            return mensagensBusiness;
        }

        /// <summary>
        /// Retorna as mensagens em string separadas por |.
        /// </summary>
        public string ObterMensagensPorExtenso()
        {
            return string.Join("|", mensagensBusiness.Select(m => m.Texto));
        }

        /// <summary>
        /// Retorna as mensagens.
        /// </summary>
        public List<Mensagem> ObterMensagensDoTipo(ETipoMensagem tipoMensagem)
        {
            return mensagensBusiness.Where(m => m.Tipo == tipoMensagem).ToList();
        }

        /// <summary>
        /// Retorna o total de mensagens existentes.
        /// </summary>
        public int ContarMensagens()
        {
            return mensagensBusiness.Count;
        }

        /// <summary>
        /// Verifica se existem mensagens do tipo especificado
        /// </summary>
        protected bool ContemMensagensDoTipo(ETipoMensagem tipoMensagem)
        {
            return mensagensBusiness.Any(_ => _.Tipo == tipoMensagem);
        }

        public void ValidarCaptcha(string valorGerado, string valorRecebido)
        {
            if (valorGerado.Equals(valorRecebido)) return;

            AdicionarMensagem("O número informado não confere. Tente novamente!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="tipoMensagemPadrao"></param>
        /// <param name="mensagemPadraoBusiness"></param>
        /// <returns></returns>
        protected bool EnviarEmail(string email, ETipoMensagemPadrao tipoMensagemPadrao, MensagemPadraoBusiness mensagemPadraoBusiness, object[] argumentos)
        {
            return EnviarEmailNotificacao(email, tipoMensagemPadrao, mensagemPadraoBusiness, argumentos);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="tipoMensagemPadrao"></param>
        /// <param name="mensagemPadraoBusiness"></param>
        /// <returns></returns>
        protected bool EnviarEmail(string email, ETipoMensagemPadrao tipoMensagemPadrao, MensagemPadraoBusiness mensagemPadraoBusiness)
        {
            return EnviarEmailNotificacao(email, tipoMensagemPadrao, mensagemPadraoBusiness, null);
        }

        private bool EnviarEmailNotificacao(string email, ETipoMensagemPadrao tipoMensagemPadrao, MensagemPadraoBusiness mensagemPadraoBusiness, object[] argumentos)
        {
            if (EnviarEmailNotificador == null)
            {
                AdicionarMensagem("Informar método de envio de e-mail!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return false;
            }

            var mensagemPadrao = mensagemPadraoBusiness.ObterMensagemPadrao(tipoMensagemPadrao, argumentos);

            // erro obter msg padrao
            if (!mensagemPadraoBusiness.EhValido)
            {
                AdicionarMensagens(mensagemPadraoBusiness.ObterMensagens());
                return false;
            }

            return EnviarEmailNotificador(email, mensagemPadrao);
        }

        protected bool PodeAcessarInformacao(int pessoaProprietariaInformacaoID)
        {
            if (UsuarioLogado == null || UsuarioLogado.UsuarioID == 0)
            {
                AdicionarMensagem("Informe o usuário logado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (!UsuarioLogado.EhFuncionarioDoCrea
                && ((UsuarioLogado.PessoaJuridicaID.HasValue && pessoaProprietariaInformacaoID != UsuarioLogado.PessoaJuridicaID)
                || (!UsuarioLogado.PessoaJuridicaID.HasValue && pessoaProprietariaInformacaoID != UsuarioLogado.PessoaID)))
            {
                AdicionarMensagem("Você não tem permissão para acessar essas informações!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }
    }
}
