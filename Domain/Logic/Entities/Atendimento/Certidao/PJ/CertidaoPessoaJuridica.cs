namespace Domain.Logic.Entities.Atendimento.Certidao.PJ
{
    using Architecture;
    using Autenticacao;
    using Cadastro.PJ.Empresa;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Atendimento.Certidao.PJ.CAO;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Services.SistemaLegado.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class CertidaoPessoaJuridica : BaseEntity, IEquatable<CertidaoPessoaJuridica>
    {

        public CertidaoPessoaJuridica() { }

        public CertidaoPessoaJuridica(int processoID, EmpresaSistema empresaSistema, List<Art> arts, List<ArtSistemaLegado> artsLegado, ETipoCertidaoPJ tipoCertidaoPJ, int usuarioID)
        {
            if (processoID == 0) return;

            TipoCertidaoPJValorID = tipoCertidaoPJ;
            ProcessoID = processoID;

            if (arts != null && arts.Any())
                arts.ForEach(art => { Caos.Add(new CertidaoAcervoOperacional(art)); });

            if (artsLegado != null && artsLegado.Any())
                artsLegado.ForEach(art => { Caos.Add(new CertidaoAcervoOperacional(art)); });


            if (empresaSistema == null) return;

            ConfigurarParaInserir(empresaSistema, usuarioID);
        }
        public int CertidaoPessoaJuridicaID { get; set; }
        public Guid Numero { get; set; }
        public ETipoCertidaoPJ TipoCertidaoPJValorID { get; set; }
        public int EmpresaPessoaID { get; set; }
        public string RazaoSocial { get; set; }
        public string ObjetoSocial { get; set; }
        public string Endereco { get; set; }
        public string Cep { get; set; }
        public decimal CapitalSocial { get; set; }
        public string NaturezaJuridica { get; set; }
        public string Restricao { get; set; }
        public string ProfissionalEmOutraEmpresa { get; set; }
        public DateTime? DataRegistro { get; set; }
        public string MotivoDesatualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataValidade { get; set; }
        public int? ProcessoID { get; set; }
        public int? ContraprovaCertidaoPessoaJuridicaID { get; set; }
        public ESituacaoCertidaoPessoaJuridica SituacaoValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual EmpresaSistema EmpresaSistema { get; set; }
        public virtual Processo Processo { get; set; }
        public virtual CertidaoPessoaJuridica Contraprova { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<CertidaoPessoaJuridicaAtividadeEconomica> AtividadesEconomicas { get; set; } = new List<CertidaoPessoaJuridicaAtividadeEconomica>();
        public virtual ICollection<CertidaoPessoaJuridicaComponenteEmpresa> ComponentesEmpresa { get; set; } = new List<CertidaoPessoaJuridicaComponenteEmpresa>();
        public virtual ICollection<CertidaoPessoaJuridicaResponsavelTecnico> QuadroTecnico { get; set; } = new List<CertidaoPessoaJuridicaResponsavelTecnico>();
        public virtual ICollection<CertidaoAcervoOperacional> Caos { get; set; } = new List<CertidaoAcervoOperacional>();

        public string NumeroProtocolo { get; set; }
        public bool EstaValida => !DataValidade.HasValue || DataValidade.Value.Date >= Today;
        public string CertidaoPessoaJuridicaIDNumero => CertidaoPessoaJuridicaID.ToString().PadLeft(13, '0');

        internal void ConfigurarParaInserir(EmpresaSistema empresa, int usuarioID)
        {
            CapitalSocial = empresa.CapitalSocialAnuidade;

            foreach (var atividade in empresa.AtividadesEconomicasAtivas)
                AtividadesEconomicas.Add(new CertidaoPessoaJuridicaAtividadeEconomica(atividade));

            foreach (var componente in empresa.ComponentesAtivos)
                ComponentesEmpresa.Add(new CertidaoPessoaJuridicaComponenteEmpresa(componente));

            foreach (var tecnico in empresa.ProfissionaisQuadroTecnicoValidos.OrderBy(t => t.ProfissionalPessoaID).ThenByDescending(t => t.NumeroART))
            {
                if (QuadroTecnico.Any(qt => qt.ProfissionalPessoaID == tecnico.ProfissionalPessoaID)) continue;

                QuadroTecnico.Add(new CertidaoPessoaJuridicaResponsavelTecnico(tecnico));
            }

            ConfigurarEndereco(empresa);
            EmpresaSistema = empresa;
            RazaoSocial = empresa.RazaoSocial;
            DataRegistro = empresa.DataRegistro;
            Restricao = empresa.Restricao;
            ObjetoSocial = empresa.ObjetoSocial;
            NaturezaJuridica = empresa.NaturezaJuridica.Nome;
            SituacaoValorID = ESituacaoCertidaoPessoaJuridica.ATIVA;
            DataCadastro = Now;
            EmpresaPessoaID = empresa.PessoaID;
            UsuarioCadastroID = usuarioID;
            Numero = Guid.NewGuid();
        }

        public override bool EstadoValido()
        {
            if (EmpresaPessoaID == 0 || EmpresaSistema == null)
            {
                AdicionarQuebraDeRegra("Informe a empresa!");
                return EhValido;
            }
            if (TipoCertidaoPJValorID != ETipoCertidaoPJ.Acervo_Operacional || !EmpresaSistema.EhVisto)
            {
                EmpresaSistema.EmpresaEstaAtiva();
                EmpresaSistema.VerificaSeDataDeValidadeEstaVencida();
            }
            if (!EmpresaSistema.EhValido)
            {
                AdicionarMensagens(EmpresaSistema.ObterMensagens());
                return EhValido = false;
            }

            if (string.IsNullOrEmpty(RazaoSocial))
                AdicionarQuebraDeRegra("Informe a Razão social!");

            if (string.IsNullOrEmpty(Endereco))
                AdicionarQuebraDeRegra("Informe o Endereço!");

            if (string.IsNullOrEmpty(Cep))
                AdicionarQuebraDeRegra("Informe o CEP!");

            if (CapitalSocial <= 0)
                AdicionarQuebraDeRegra("Informe o Capital social!");

            if (string.IsNullOrEmpty(NaturezaJuridica))
                AdicionarQuebraDeRegra("Informe a Natureza Jurídica!");

            ValidarComponentes();
            ValidarQuadroTecnico();

            if (TipoCertidaoPJValorID == 0)
            {
                AdicionarQuebraDeRegra("Informe o tipo da certidão!");
                return EhValido;
            }

            ValidarTipoCertidaoPorTipoEmpresa();
            ValidarCAO();
            ValidarDataValidade();

            return EhValido;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as CertidaoPessoaJuridica);
        }

        internal bool PermiteImpressaoPorContraprova(CertidaoPessoaJuridica certidaoPessoaJuridicaContraprova)
        {
            return Equals(certidaoPessoaJuridicaContraprova) && certidaoPessoaJuridicaContraprova.DataValidade >= DataValidade;
        }

        public bool Equals(CertidaoPessoaJuridica certidaoPessoaJuridicaContraprova)
        {
            return certidaoPessoaJuridicaContraprova != null &&
                TipoCertidaoPJValorID == certidaoPessoaJuridicaContraprova.TipoCertidaoPJValorID &&
                EmpresaPessoaID == certidaoPessoaJuridicaContraprova.EmpresaPessoaID &&
                RazaoSocial == certidaoPessoaJuridicaContraprova.RazaoSocial &&
                ObjetoSocial == certidaoPessoaJuridicaContraprova.ObjetoSocial &&
                Endereco == certidaoPessoaJuridicaContraprova.Endereco &&
                Cep == certidaoPessoaJuridicaContraprova.Cep &&
                CapitalSocial == certidaoPessoaJuridicaContraprova.CapitalSocial &&
                NaturezaJuridica == certidaoPessoaJuridicaContraprova.NaturezaJuridica &&
                Restricao == certidaoPessoaJuridicaContraprova.Restricao &&
                //ProfissionalEmOutraEmpresa == certidaoPessoaJuridicaContraprova.ProfissionalEmOutraEmpresa &&
                (DataRegistro ?? MinValue).Date == (certidaoPessoaJuridicaContraprova.DataRegistro ?? MinValue).Date &&
                AtividadesEconomicas.All(certidaoPessoaJuridicaContraprova.AtividadesEconomicas.Contains) && AtividadesEconomicas.Count == certidaoPessoaJuridicaContraprova.AtividadesEconomicas.Count &&
                ComponentesEmpresa.All(certidaoPessoaJuridicaContraprova.ComponentesEmpresa.Contains) && ComponentesEmpresa.Count == certidaoPessoaJuridicaContraprova.ComponentesEmpresa.Count &&
                QuadroTecnico.All(certidaoPessoaJuridicaContraprova.QuadroTecnico.Contains) && QuadroTecnico.Count == certidaoPessoaJuridicaContraprova.QuadroTecnico.Count;
        }

        private void ValidarDataValidade()
        {
            if (TipoCertidaoPJValorID == ETipoCertidaoPJ.Acervo_Operacional && DataValidade != null)
                AdicionarQuebraDeRegra($"A Data de Validade não não pode ser informada para {ETipoCertidaoPJ.Acervo_Operacional.Descricao()}!");

            if (TipoCertidaoPJValorID != ETipoCertidaoPJ.Acervo_Operacional && (DataValidade == null || DataValidade == MinValue || DataValidade < Today))
                AdicionarQuebraDeRegra("A Data de Validade não foi informada!");
        }

        private void ValidarComponentes()
        {
            foreach (var componente in ComponentesEmpresa)
            {
                if (componente.EstadoValido()) continue;

                AdicionarQuebraDeRegra(componente.ObterMensagensPorExtenso());
            }
        }

        private void ValidarCAO()
        {
            if (TipoCertidaoPJValorID != ETipoCertidaoPJ.Acervo_Operacional) return;

            if (!Caos.Any())
                AdicionarQuebraDeRegra("Informe ao menos uma ART!");
            else
                foreach (var art in Caos)
                {
                    if (art.EstadoValido()) continue;
                    AdicionarQuebrasDeRegra(art.ObterMensagens());
                }
        }

        private void ValidarQuadroTecnico()
        {
            foreach (var tecnico in QuadroTecnico)
            {
                if (tecnico.EstadoValido()) continue;

                AdicionarQuebraDeRegra(tecnico.ObterMensagensPorExtenso());
            }

            if (new[] { ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, ETipoCertidaoPJ.Registro_Temporário_para_Execução_de_Obra__Serviço }.Contains(TipoCertidaoPJValorID) && !QuadroTecnico.Any())
                AdicionarQuebraDeRegra($"A empresa {RazaoSocial} não pode emitir certidão de {TipoCertidaoPJValorID.Descricao()}, pois está sem quadro técnico!");
        }
        private void ValidarTipoCertidaoPorTipoEmpresa()
        {
            switch (EmpresaSistema.TipoEmpresaSistemaValorID)
            {
                case ETipoEmpresaSistema.VISTO_LICITAÇÃO:
                    if (TipoCertidaoPJValorID != ETipoCertidaoPJ.Registro_Temporário_para_Participação_em_Licitações
                        && TipoCertidaoPJValorID != ETipoCertidaoPJ.Acervo_Operacional)
                        AdicionarQuebraDeRegra($"Esta empresa só pode emitir certidões do tipo {ETipoCertidaoPJ.Registro_Temporário_para_Participação_em_Licitações.Descricao()} e {ETipoCertidaoPJ.Acervo_Operacional.Descricao()}!");
                    break;
                case ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO:
                    if (TipoCertidaoPJValorID != ETipoCertidaoPJ.Registro_Temporário_para_Execução_de_Obra__Serviço &&
                        TipoCertidaoPJValorID != ETipoCertidaoPJ.Registro_Temporário_para_Participação_em_Licitações && 
                        TipoCertidaoPJValorID != ETipoCertidaoPJ.Acervo_Operacional)
                        AdicionarQuebraDeRegra($"Esta empresa só pode emitir certidões dos tipos {ETipoCertidaoPJ.Registro_Temporário_para_Execução_de_Obra__Serviço.Descricao()},{ETipoCertidaoPJ.Registro_Temporário_para_Participação_em_Licitações.Descricao()} e {ETipoCertidaoPJ.Acervo_Operacional.Descricao()}!");
                    break;
                case ETipoEmpresaSistema.REGISTRO_NORMAL:
                case ETipoEmpresaSistema.REGISTRO_ESPECIAL:
                case ETipoEmpresaSistema.REGISTRO_DE_CONSÓRCIO:
                    if (new[]
                    {
                        ETipoCertidaoPJ.Registro_Temporário_para_Participação_em_Licitações,
                        ETipoCertidaoPJ.Registro_Temporário_para_Execução_de_Obra__Serviço
                    }.Contains(TipoCertidaoPJValorID))
                        AdicionarQuebraDeRegra("Esta empresa não pode emitir certidões de visto, pois é uma Empresa do Sistema!");
                    break;
            }
        }
        private void ConfigurarEndereco(EmpresaSistema empresa)
        {
            if (!empresa.PossuiEnderecoCorrespondenciaAtivo()) return;

            var endereco = empresa.EnderecosValidos.Last(x => x.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA);
            Cep = endereco.Cep;
            Endereco = endereco.EhCaixaPostal ? $"Caixa Postal: {endereco.CaixaPostal} {Cep.FormatarCep()} - {endereco.Municipio?.Nome} / {endereco.Municipio?.UnidadeFederativa?.UF}" :
            $"{endereco.Logradouro} {endereco.Numero}, {endereco.Bairro} {endereco.Municipio?.Nome} / {endereco.Municipio?.UnidadeFederativa?.UF}, {endereco.Complemento}";
        }
        private void VerificaSeEstaComSituacao(ESituacaoCertidaoPessoaJuridica situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A certidão {CertidaoPessoaJuridicaIDNumero} não está {situacaoValorID.Descricao()}!");
        }
        private void VerificaSeNaoEstaVencida()
        {
            if (EstaValida) return;

            AdicionarQuebraDeRegra($"A certidão {CertidaoPessoaJuridicaIDNumero} venceu em {DataValidade.DateToStr()}!");
        }
        private void AtribuirSituacao(ESituacaoCertidaoPessoaJuridica situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}