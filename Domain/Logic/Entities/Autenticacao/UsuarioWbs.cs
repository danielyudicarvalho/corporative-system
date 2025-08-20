namespace Domain.Logic.Entities.Autenticacao
{
    using Architecture;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Receituario.Credenciamento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class UsuarioWbs : BaseEntity
    {
        public UsuarioWbs() { }

        public UsuarioWbs(Pessoa pessoa, int usuarioID)
        {
            ChaveAcesso = Guid.NewGuid();
            CpfCnpj = pessoa.CpfCnpj;
            PessoaID = pessoa.PessoaID;
            SituacaoValorID = ESituacao.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int UsuarioWbsID { get; set; }
        public Guid ChaveAcesso { get; set; }
        public string CpfCnpj { get; set; }
        public int? PessoaID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Pessoa Pessoa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<UsuarioWbsUrl> Urls { get; set; } = new List<UsuarioWbsUrl>();
        public virtual ICollection<ReceitaAgroCredenciamento> Credenciados { get; set; } = new List<ReceitaAgroCredenciamento>();

        public IEnumerable<UsuarioWbsUrl> UrlsComSituacao(ESituacao situacao) => Urls.Where(x => x.SituacaoValorID == situacao);

        public override bool EstadoValido()
        {
            if (ChaveAcesso == Guid.Empty)
                AdicionarQuebraDeRegra("Chave de Acesso não informada!");
            if (string.IsNullOrEmpty(CpfCnpj))
                AdicionarQuebraDeRegra("CPF/CNPJ não informado!");
            else if (!CpfCnpj.ValidaCpfCnpj())
                AdicionarQuebraDeRegra("CPF/CNPJ inválido!");
            if (PessoaID == null || PessoaID <= 0)
                AdicionarQuebraDeRegra("Pessoa não informada!");
            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Situação não informada");
            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Usuário de Cadastro não informado!");
            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data de Cadastro não informado!");

            ValidarUrls();

            return EhValido;
        }

        public bool PossuiUrlAtiva(string url)
        {
            return Urls.Any(x => x.Url.Equals(url) && x.SituacaoValorID == ESituacao.ATIVO);
        }

        public void VerificaSeJaPossuiUrlAtiva(string url)
        {
            if (!PossuiUrlAtiva(url)) return;

            AdicionarQuebraDeRegra($"A Url {url} já foi adicionada!");
        }

        public void AdicionarUrl(string url, int usuarioID)
        {
            VerificaSeJaPossuiUrlAtiva(url);
            if (!EhValido) return;

            var usuarioWbsUrl = new UsuarioWbsUrl(url, usuarioID);
            if (usuarioWbsUrl.EstadoValido())
                Urls.Add(usuarioWbsUrl);
            else
            {
                AdicionarMensagens(usuarioWbsUrl.ObterMensagens());
                EhValido = false;
            }
        }

        private void ValidarUrls()
        {
            if (!Urls.Any())
                AdicionarQuebraDeRegra("Informe ao menos uma Url de acesso!");
            else
            {
                foreach (var url in Urls)
                {
                    if (url.EstadoValido()) continue;

                    AdicionarMensagens(url.ObterMensagens());
                    EhValido = false;
                }
            }
        }

        public void EstadoValidoConsulta(string chaveAcesso, string url)
        {
            if (!Guid.TryParse(chaveAcesso, out _))
                AdicionarQuebraDeRegra(EMensagemValidacaoUsuarioWbs.Chave_de_Acesso_inválida);

            if (string.IsNullOrWhiteSpace(url))
                AdicionarQuebraDeRegra(EMensagemValidacaoUsuarioWbs.Url_inválida);
        }

        public void VerificaSePodeRealizarConsulta(string url)
        {
            if (SituacaoValorID != ESituacao.ATIVO)
            {
                AdicionarQuebraDeRegra(EMensagemValidacaoUsuarioWbs.A_Chave_de_Acesso_não_está_ativa);
                return;
            }

            if (!UrlsComSituacao(ESituacao.ATIVO).Any() || !UrlsComSituacao(ESituacao.ATIVO).Any(x => x.Url.ToLower().Equals(url.ToLower())))
                AdicionarQuebraDeRegra(EMensagemValidacaoUsuarioWbs.Sem_permissão_para_realizar_a_consulta_na_Url_informada);
        }

        public ReceitaAgroCredenciamento ObterCredenciadoAtivo()
        {
            return Credenciados.LastOrDefault(c => c.SituacaoValorID == ESituacaoReceitaAgroCredenciamento.ATIVO);
        }
    }
}