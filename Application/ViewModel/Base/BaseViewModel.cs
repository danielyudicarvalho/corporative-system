// /*************************************************************
//  *eCrea
//  *************************************************************
//  *
//  * 
//  * Sistema 
//  * All rights reserved ©. 
//  * 
//  * Criado por: João
// *  Data da criação: 10/09/2015
//  * Modificado por: 
//  * Data da modificação: 
//  * Observação: 
//  * ***********************************************************
// */
namespace Application.ViewModel.Base
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;

    [Serializable]
    public abstract class BaseViewModel
    {
        protected BaseViewModel()
        {
            EhValido = true;
            mensagensBusiness = new List<Mensagem>();
            UsuarioLogado = new UsuarioLogado();
        }

        private readonly List<Mensagem> mensagensBusiness;
        public string ValorCaptchaSessao { get; set; }
        public int QtdItens { get; set; }
        public int PaginaAtual { get; set; }
        public int QtdPaginas { set; get; }
        public bool EhValido { get; set; }
        public int InicioPesquisa { get; set; }
        public UsuarioLogado UsuarioLogado { get; set; }
        public int CodigoMensagem { get; set; }

        private List<Metodo> permissoesPagina;
        public List<Metodo> PermissoesPagina
        {
            get { return permissoesPagina ?? (permissoesPagina = new List<Metodo>()); }
            set { permissoesPagina = value; }
        }

        public Paginacao Paginacao => new Paginacao { PaginaAtual = PaginaAtual, QtdItens = QtdItens, QtdPaginas = QtdPaginas };
        public string MensagemQuantidadeRegistro => $"<p>Esta pesquisa retornou:&nbsp;<strong>{QtdItens:##,###}</strong>&nbsp;registro{(QtdItens > 1 ? "s" : string.Empty)}.</p>";

        public bool TemPermissao(EOperacao operacaoValorID)
        {
            return PermissoesPagina.Any(x => x.OperacaoID == operacaoValorID);
        }

        public bool TemPermissao(EOperacao operacaoValorID, string controller)
        {
            return PermissoesPagina.Any(x => x.OperacaoID == operacaoValorID && x.Controle == controller);
        }

        public bool TemPermissao(string acao)
        {
            return PermissoesPagina.Any(x => x.Acao == acao);
        }

        public bool TemPermissao(string acao, string controller)
        {
            return PermissoesPagina.Any(x => x.Acao == acao && x.Controle == controller);
        }

        public void AdicionarQuebrasDeRegra(List<Mensagem> mensagens)
        {
            AdicionarMensagens(mensagens);
            EhValido = false;
        }

        /// <summary>
        /// Adiciona uma mensagem na lista de mensagens e atribui o estado valido para falso.
        /// </summary>
        /// <param name="mensagem">Mensagem</param>
        public void AdicionarQuebraDeRegra(string mensagem)
        {
            AdicionarMensagem(mensagem, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;
        }

        public void AdicionarQuebraDeRegra(Enum mensagemValidacao)
        {
            CodigoMensagem = mensagemValidacao.ToInt32();
            AdicionarMensagem(mensagemValidacao, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;
        }

        public void AdicionarMensagemDeSucesso(string mensagem)
        {
            AdicionarMensagem(mensagem, ETipoMensagem.SUCESSO);
        }

        /// <summary>
        /// Adiciona um objeto mensagem na lista de mensagens.
        /// </summary>
        /// <param name="mensagem">Mensagem</param>
        public void AdicionarMensagem(Mensagem mensagem)
        {
            mensagensBusiness.Add(mensagem);
        }

        /// <summary>
        /// Remove as mensagens da coleção.
        /// </summary>
        public void LimparMensagem()
        {
            mensagensBusiness.Clear();
        }

        /// <summary>
        /// Remove as mensagens da coleção pelo tipo informado.
        /// </summary>
        public void LimparMensagem(ETipoMensagem tipoMensagem)
        {
            mensagensBusiness.RemoveAll(m => m.Tipo == tipoMensagem);
        }

        /// <summary>
        /// Adiciona uma mensagem.
        /// </summary>
        /// <param name="mensagem">string</param>
        /// <param name="mensagemTipo">ETipoMensagem</param>
        public void AdicionarMensagem(string mensagem, ETipoMensagem mensagemTipo)
        {
            if (mensagemTipo == ETipoMensagem.ERRO)
                mensagem = "Não foi possível realizar a operação! " + mensagem;

            mensagensBusiness.Add(new Mensagem(mensagem, mensagemTipo));
        }

        public void AdicionarMensagem(Enum mensagemValidacao, ETipoMensagem mensagemTipo)
        {
            var mensagem = mensagemValidacao.Descricao();
            if (mensagemTipo == ETipoMensagem.ERRO)
                mensagem = "Não foi possível realizar a operação! " + mensagem;

            mensagensBusiness.Add(new Mensagem(mensagemValidacao.ToInt32(), mensagem, mensagemTipo));
        }

        /// <summary>
        /// Adiciona umna lista de mensagens.
        /// </summary>
        public void AdicionarMensagens(List<Mensagem> mensagens)
        {
            foreach (var msg in mensagens)
                mensagensBusiness.Add(msg);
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
        public bool ContemMensagensDoTipo(ETipoMensagem tipoMensagem)
        {
            return mensagensBusiness.Any(_ => _.Tipo == tipoMensagem);
        }

        public void ValidarCaptcha(string valorCaptcha)
        {
            if (string.IsNullOrEmpty(ValorCaptchaSessao))
            {
                AdicionarQuebraDeRegra("Informe o número da figura acima!");
                return;
            }

            if (ValorCaptchaSessao?.Equals(valorCaptcha) ?? false) return;

            AdicionarQuebraDeRegra("O número informado não confere. Tente novamente!");
        }

        public bool UsuarioEstaLogado => UsuarioLogado != null && UsuarioLogado.UsuarioID > 0;
    }
}