namespace Domain.Architecture
{
    using Newtonsoft.Json;
    using Commons.Util;
    using Logic.Entities.Autenticacao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    public abstract class BaseEntity
    {
        [NotMapped, JsonIgnore]
        public const int UsuarioSistemaID = 1;
        [NotMapped, JsonIgnore]
        private readonly List<Mensagem> mensagensBusiness;
        [NotMapped, JsonIgnore]
        public bool EhValido { get; set; }
        [NotMapped, JsonIgnore]
        public UsuarioLogado UsuarioLogado { get; set; }
        [NotMapped, JsonIgnore]
        public string ValorCaptchaSessao { get; set; }
        [NotMapped, JsonIgnore]
        public string ValorCaptcha { get; set; }
        [NotMapped, JsonIgnore]
        public int CodigoMensagem { get; set; }
        [NotMapped, JsonIgnore]
        private bool estadoValidoDoObjeto;
        [NotMapped, JsonIgnore]
        private List<Mensagem> mensagensAnteriores = new List<Mensagem>();

        protected BaseEntity()
        {
            EhValido = true;
            estadoValidoDoObjeto = true;
            mensagensBusiness = new List<Mensagem>();
            UsuarioLogado = new UsuarioLogado();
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
        /// Adiciona uma mensagem na lista de mensagens e atribui o estado valido para falso.
        /// </summary>
        /// <param name="mensagem">Mensagem</param>
        public void AdicionarQuebraDeRegra(string mensagem)
        {
            AdicionarMensagem(mensagem, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;
        }

        public void AdicionarMensagemDeSucesso(string mensagem)
        {
            AdicionarMensagem(mensagem, ETipoMensagem.SUCESSO);
        }

        public void AdicionarQuebrasDeRegra(List<Mensagem> mensagens)
        {
            AdicionarMensagens(mensagens);
            EhValido = false;
        }

        public void AdicionarQuebraDeRegra(Enum mensagemValidacao)
        {
            CodigoMensagem = mensagemValidacao.ToInt32();
            AdicionarMensagem(mensagemValidacao, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;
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

        public void ValidarCaptcha()
        {
            if (ValorCaptchaSessao?.Equals(ValorCaptcha) ?? false) return;

            AdicionarMensagem("O número informado não confere. Tente novamente!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;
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

        public abstract bool EstadoValido();

        public void VerificaSePodeAcessarInformacao(UsuarioLogado usuarioLogado, int pessoaProprietariaInformacaoID)
        {
            if (usuarioLogado != null && (usuarioLogado.EhFuncionarioDoCrea || usuarioLogado.PessoaJuridicaID.HasValue && pessoaProprietariaInformacaoID == usuarioLogado.PessoaJuridicaID || !usuarioLogado.PessoaJuridicaID.HasValue && pessoaProprietariaInformacaoID == usuarioLogado.PessoaID)) return;

            AdicionarQuebraDeRegra("Você não tem permissão para acessar essas informações!");
        }

        public void VerificaSePodeAcessarInformacaoPorCpfCnpj(UsuarioLogado usuarioLogado, string cpfCnpjProprietariaInformacao)
        {
            if (usuarioLogado != null && (usuarioLogado.EhFuncionarioDoCrea || usuarioLogado.PessoaJuridicaID.HasValue && cpfCnpjProprietariaInformacao == usuarioLogado.CNPJ || !usuarioLogado.PessoaJuridicaID.HasValue && cpfCnpjProprietariaInformacao == usuarioLogado.CPF)) return;

            AdicionarQuebraDeRegra("Você não tem permissão para acessar essas informações!");
        }

        internal void LimparMensagensEAtribuirEstadoValidoParaVerdadeiro()
        {
            LimparMensagem();
            EhValido = true;
        }
        internal void CopiarMensagensEstadoDoObjeto()
        {
            mensagensAnteriores = new List<Mensagem>(mensagensBusiness);
            estadoValidoDoObjeto = EhValido;
        }

        internal void ReverterMensagensEstadoDoObjeto()
        {
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            EhValido = estadoValidoDoObjeto;
        }
    }
}