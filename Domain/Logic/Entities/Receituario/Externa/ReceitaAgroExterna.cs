namespace Domain.Logic.Entities.Receituario.Externa
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Credenciamento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ReceitaAgroExterna : BaseEntity
    {
        public int ReceitaAgroExternaID { get; set; }
        public int ReceitaAgroCredenciamentoProfissionalID { get; set; }
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacaoReceitaAgroExterna SituacaoValorID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string NumeroReceita { get; set; }
        public DateTime DataEmissao { get; set; }
        public int LocalDescarteEmbalagemID { get; set; }
        public int CulturaIDIAGRO { get; set; }
        public bool CulturaValidarIagro { get; set; }
        public string CulturaDescricao { get; set; }
        public string NomeProdutor { get; set; }
        public string CpfCnpjProdutor { get; set; }
        public string LocalizacaoPropriedadeRural { get; set; }
        public int CodigoIBGE { get; set; }
        public string InscricaoEstadual { get; set; }
        public string NomePropriedade { get; set; }

        public virtual ReceitaAgroCredenciamentoProfissional ProfissionalCredenciado { get; set; }

        public virtual ICollection<ReceitaAgroExternaRecomendacaoTecnica> Recomendacoes { get; set; } = new List<ReceitaAgroExternaRecomendacaoTecnica>();
        public virtual ICollection<ReceitaAgroExternaSituacao> SituacoesReceita { get; set; } = new List<ReceitaAgroExternaSituacao>();
        public virtual ICollection<ReceitaAgronomica> ReceitaCrea { get; set; } = new List<ReceitaAgronomica>();

        internal bool ValidarNoWebServiceDaIAGRO()
        {
            return CulturaValidarIagro || Recomendacoes.Any(x => x.ValidarNoWebServiceDaIAGRO);
        }

        public bool PodeReprocessar()
        {
            return SituacaoValorID == ESituacaoReceitaAgroExterna.PENDENTE;
        }

        internal bool PossuiQuebraDeRegras()
        {
            return ContarMensagens() > 0 || Recomendacoes.Any(r => r.ContarMensagens() > 0);
        }

        internal void AdicionarSituacao(ReceitaAgroExternaSituacao situacaoMensagem)
        {
            if (situacaoMensagem.EstadoValido())
            {
                SituacoesReceita.Add(situacaoMensagem);
                SituacaoValorID = situacaoMensagem.SituacaoValorID;
            }
            else
            {
                AdicionarMensagens(situacaoMensagem.ObterMensagens());
                EhValido = false;
            }
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(CpfProfissional))
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.CPF_do_Profissional_não_informado);
            else if (!CpfProfissional.ValidarCPF())
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.CPF_do_Profissional_inválido);

            if (string.IsNullOrWhiteSpace(NomeProfissional))
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Nome_do_Profissional_não_informado);
            else if (NomeProfissional.Length > 200)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Nome_do_Profissional_aceita_no_máximo_200_caracteres);

            if (string.IsNullOrWhiteSpace(NumeroReceita))
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Número_da_Receita_não_informado);
            else if (NumeroReceita.Length > 20)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Número_da_Receita_aceita_no_máximo_20_caracteres);

            if (DataEmissao == MinValue)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Data_de_Emissão_da_Receita_não_informada);

            if (LocalDescarteEmbalagemID <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Local_de_Descarte_da_Embalagem_não_informado);

            if (CulturaIDIAGRO <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Cultura_da_IAGRO_não_informada);

            if (string.IsNullOrWhiteSpace(CpfCnpjProdutor))
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.CPF__CNPJ_do_Produtor_não_informado);
            else if (!CpfCnpjProdutor.ValidaCpfCnpj())
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.CPF__CNPJ_do_Produtor_inválido);

            if (string.IsNullOrWhiteSpace(NomeProdutor))
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Nome_do_Produtor_não_informado);
            else if (NomeProdutor.Length > 156)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Nome_do_Produtor_aceita_no_máximo_156_caracteres);

            if (string.IsNullOrWhiteSpace(LocalizacaoPropriedadeRural))
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Localização_da_Propriedade_Rural_não_informada);
            else if (LocalizacaoPropriedadeRural.Length > 156)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Localização_da_Propriedade_Rural_aceita_no_máximo_156_caracteres);

            if (CodigoIBGE <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Código_do_IBGE_não_informado);

            if (string.IsNullOrWhiteSpace(NomePropriedade))
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Nome_da_Propriedade_Rural_não_informado);
            else if (NomePropriedade.Length > 96)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Nome_da_Propriedade_Rural_aceita_no_máximo_96_caracteres);

            if (!string.IsNullOrWhiteSpace(InscricaoEstadual) && InscricaoEstadual.Length > 9)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Inscrição_Estadual_aceita_no_máximo_9_caracteres);

            if (!Recomendacoes.Any())
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExterna.Recomendação_não_informada);
            else
            {
                foreach (var recomendacao in Recomendacoes)
                {
                    if (recomendacao.EstadoValido()) continue;

                    EhValido = false;
                    AdicionarMensagens(recomendacao.ObterMensagens());
                }
            }

            return EhValido;
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO;
            DataCadastro = Now;
            SituacoesReceita.Add(new ReceitaAgroExternaSituacao { SituacaoValorID = ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO, DataCadastro = Now, UsuarioCadastroID = usuarioID });
        }

        internal void VerificaSeUsuarioPodeVisualizar(UsuarioLogado usuarioLogado)
        {
            if (usuarioLogado.EhFuncionarioDoCrea || (usuarioLogado.EhEmpresaSistema && ProfissionalCredenciado.ReceitaAgroCredenciamento.UsuarioWbs.CpfCnpj == usuarioLogado.CNPJ)
                                                 || (usuarioLogado.EhProfissionalSistema && CpfProfissional == usuarioLogado.CPF)) return;

            AdicionarQuebraDeRegra("O usuário não pode visualizar está receita!");
        }
    }
}