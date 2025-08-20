namespace Domain.Logic.Entities.Galera
{
    using Architecture;
    using Art;
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Art;
    using ConstantTypes.Galera;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class ArtSistemaLegado : BaseEntity
    {
        public long ArtID { get; set; }
        public string NumeroArt { get; set; }
        public DateTime DataART { get; set; }
        public byte SituacaoAtual { get; set; }
        public string Contratante { get; set; }
        public string CpfCnpjContratante { get; set; }
        public string NomeProprietario { get; set; }
        public string CpfCnpjProprietario { get; set; }
        public ETipoArtGalera TipoArt { get; set; }
        public EModeloARTGalera ModeloArt { get; set; }
        public int ProfissionalID { get; set; }
        public string Sistema { get; set; }
        public DateTime DataSituacao { get; set; }
        public DateTime DataBaixa { get; set; }
        public DateTime DataCadastro { get; set; }
        public decimal ValorPago { get; set; }
        public string LogradouroObra { get; set; }
        public string BairroObra { get; set; }
        public string CepObra { get; set; }
        public string NumeroArtVinculada { get; set; }
        public string Observacao { get; set; }
        public int EmpresaID { get; set; }
        public string NumeroRegistroEmpresaSistema { get; set; }
        public string NumeroRegistroVistoProfissionalSistema { get; set; }
        public ETipoRegistroArtSistemaLegado TipoRegistro { get; set; }
        public ETipoParticipacaoArtSistemaLegado TipoParticipacao { get; set; }
        public ETipoVinculoArtSistemaLegado TipoVinculo { get; set; }
        public decimal ValorContrato { get; set; }
        public string TelefoneObra { get; set; }
        public long CidadeEnderecoObra { get; set; }
        public string TelefoneProprietario { get; set; }
        public string TelefoneContratante { get; set; }
        public string CepContratante { get; set; }
        public long CidadeContratante { get; set; }
        public string BairroContratante { get; set; }
        public string EnderecoContratante { get; set; }
        public string EmailProfissionalSistema { get; set; }
        public string TelefoneProfissionalSistema { get; set; }
        public DateTime DataPagamento { get; set; }
        public long TituloProfissionalSistema { get; set; }
        public ESetorArtSistemaLegado Setor { get; set; }
        public EAutarquiaArtSistemaLegado Autarquia { get; set; }
        public int Entidade { get; set; }
        public EAtribuicaoArtSistemaLegado Atribuicao { get; set; }
        public decimal AreaTotal { get; set; }
        public string MotivoSituacaoAtual { get; set; }
        public string ObjetoContrato { get; set; }
        public string Honorario { get; set; }
        public string CodigoVerificacao { get; set; }
        public int? UsuarioCadastroeCrea { get; set; }
        public string NomeUsuarioCadastroeCrea { get; set; }
        public int? UsuarioAtualizacaoeCrea { get; set; }
        public string NomeUsuarioAtualizacaoeCrea { get; set; }
        public DateTime? DataAtualizacaoeCrea { get; set; }

        [JsonIgnore]
        public ETipoArt TipoArtValorID => TipoArt == ETipoArtGalera.CARGO_FUNÇÃO ? ETipoArt.CARGO__FUNÇÃO : ModeloArt == EModeloARTGalera.ART_MM ? ETipoArt.MULTIPLA_MENSAL : ETipoArt.OBRA_SERVIÇO;
        [JsonIgnore]
        public ESituacaoART SituacaoValorID => SituacaoAtual == (byte)ESituacaoArtGalera.VÁLIDA ? ESituacaoART.ATIVA : SituacaoAtual == (byte)ESituacaoArtGalera.BAIXADA ? ESituacaoART.BAIXADA : SituacaoAtual == (byte)ESituacaoArtGalera.CANCELADA ? ESituacaoART.CANCELADA : ESituacaoART.PENDENTE;
        [JsonIgnore]
        public ESistemaArtSistemaLegado SistemaID => Sistema == "E" ? ESistemaArtSistemaLegado.ELETRONICA : Sistema == "F" ? ESistemaArtSistemaLegado.FORMULARIO : Sistema == "G" ? ESistemaArtSistemaLegado.ART_NET : Sistema == "N" ? ESistemaArtSistemaLegado.NACIONAL : Sistema == "W" ? ESistemaArtSistemaLegado.ART_WEB : 0;
        [JsonIgnore]
        public bool EstaValida => SituacaoAtual == (byte)ESituacaoArtGalera.VÁLIDA;
        [JsonIgnore]
        public EOrigemArt OrigemArtValorID => EOrigemArt.Legado;

        [JsonIgnore]
        public ArtWebGaleraPoco ArtWeb { get; set; }
        [JsonIgnore]
        public virtual ProfissionalSistemaLegado Profissional { get; set; }
        [JsonIgnore]
        public virtual EmpresaSistemaLegado EmpresaContratada { get; set; }
        [JsonIgnore]
        public virtual TituloProfissionalSistemaLegado Titulo { get; set; }
        [JsonIgnore]
        public virtual ArtCidadeSistemaLegado MunicipioContratante { get; set; }
        [JsonIgnore]
        public virtual ArtCidadeSistemaLegado MunicipioEnderecoObra { get; set; }
        [JsonIgnore]
        public virtual ArtEntidadeSistemaLegado EntidadeClasse { get; set; }

        public virtual ICollection<ArtAtividadeSistemaLegado> Atividades { get; set; } = new List<ArtAtividadeSistemaLegado>();
        [JsonIgnore]
        public List<ArtSistemaLegadoLog> Logs { get; set; } = new List<ArtSistemaLegadoLog>();


        public string ObterRegistroNomeProfissional() 
        {
            return $"{Profissional?.NumeroRegistro} - {Profissional?.Nome}";
        }

        public string ObterNumeroParaEmissaoDeCAT()
        {
            return $"{NumeroArt}{Sistema}";
        }

        public string ObterTipoContratante()
        {
            if (string.IsNullOrEmpty(CpfCnpjContratante))
                return null;

            if (CpfCnpjContratante.ValidarCPF() || CpfCnpjContratante.Length == 11)
                return ETipoContratante.PESSOA_FÍSICA.Descricao();

            if (CpfCnpjContratante.ValidarCnpj() || CpfCnpjContratante.Length == 14)
                return "PESSOA JURÍDICA";

            return null;
        }

        public Art CopiarArt()
        {
            return new Art
            {
                ArtID = (int)ArtID,
                Numero = NumeroArt,
                TipoArtValorID = TipoArtValorID,
                Contratantes = new List<ContratanteArt>
                {
                    new ContratanteArt
                    {
                        CpfCnpjContratante = CpfCnpjContratante,
                        NomeContratante = NomeProprietario,
                        EnderecoArt = new EnderecoArt
                        {
                            Bairro = BairroObra,
                            Cep = CepObra,
                            Logradouro = LogradouroObra,
                            Numero = string.Empty,
                            Cidade = string.Empty,
                            Estado = string.Empty,
                            Complemento = string.Empty
                        }
                    }
                },
                SituacaoValorID = SituacaoValorID,
                DataConclusao = DataCadastro,
                NumeroArtVinculada = NumeroArtVinculada,
                Observacao = Observacao,
                CpfProfissional = Profissional.CPF,
                NomeProfissional = Profissional.Nome,
                NumeroRegistroProfissional = Profissional.NumeroRegistro != "0" ? Profissional.NumeroRegistro : string.Empty,
                NumeroVistoProfissional = Profissional.NumeroVisto != "0" ? Profissional.NumeroVisto : string.Empty,
                Profissional = new ProfissionalSistema
                {
                    CpfCnpj = Profissional.CPF,
                    Nome = Profissional.Nome,
                    NumeroRegistro = Profissional.NumeroRegistro,
                    NumeroVisto = Profissional.NumeroVisto,
                    Email = Profissional.Email
                }
            };
        }

        public void Baixar()
        {
            if (!EstaValida) return;

            SituacaoAtual = (byte)ESituacaoArtGalera.BAIXADA;
            DataBaixa = Today;
            DataSituacao = Today;
        }

        internal void Invalidar()
        {
            if (!EstaValida) return;

            SituacaoAtual = (byte)ESituacaoArtGalera.INVALIDA;
            DataSituacao = Today;
        }

        public void VerificaSeEstaComSituacao(ESituacaoART situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A art {NumeroArt} não está {situacao.Descricao()}!");
        }

        internal void VerificaSePertenceAoProfissional(string cpf)
        {
            if (Profissional.CPF == cpf.RemoveMascara()) return;

            AdicionarQuebraDeRegra($"A art nº {NumeroArt} não pertence ao profissional!");
        }

        internal bool PertenceAoProfissional(ProfissionalSistema profissionalSistema)
        {
            if (Profissional?.CPF == profissionalSistema?.CpfCnpj) return true;

            AdicionarQuebraDeRegra($"A art nº {NumeroArt} não pertence ao profissional {profissionalSistema?.Nome}!");
            return false;
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(NumeroArt))
                AdicionarQuebraDeRegra("Obrigatório informar o número da ART!");

            if (ProfissionalID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o profissional do sistema cadastrado no sistema legado!");

            if (TipoRegistro <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo do registro!");

            return EhValido;
        }

        internal void Alterar(ArtSistemaLegado artTela, UsuarioLogado usuarioLogado)
        {
            if (!usuarioLogado.EhFuncionarioDoCrea)
            {
                AdicionarQuebraDeRegra("A ART do sistema legado só pode ser alterada por um funcionário do CREA!");
                return;
            }

            ProfissionalID = artTela.ProfissionalID;
            TituloProfissionalSistema = artTela.TituloProfissionalSistema;
            EmpresaID = artTela.EmpresaID;

            ConfigurarParaInserirOuAlterar(artTela);
            AreaTotal = artTela.AreaTotal;
            Atribuicao = artTela.Atribuicao;
            Autarquia = artTela.Autarquia;
            Entidade = artTela.Entidade;
            DataART = artTela.DataART;
            DataBaixa = artTela.DataBaixa;
            DataPagamento = artTela.DataPagamento;
            DataSituacao = artTela.DataSituacao;
            SituacaoAtual = artTela.SituacaoAtual;
            TipoRegistro = artTela.TipoRegistro;
            TipoArt = artTela.TipoArt;
            TipoParticipacao = artTela.TipoParticipacao;
            TipoVinculo = artTela.TipoVinculo;
            ModeloArt = artTela.ModeloArt;
            ValorContrato = artTela.ValorContrato;
            ValorPago = artTela.ValorPago;
            Setor = artTela.Setor;
            CidadeContratante = artTela.CidadeContratante;
            CidadeEnderecoObra = artTela.CidadeEnderecoObra;

            Atividades.Where(a => artTela.Atividades.All(x => x.AtividadeArtID != a.AtividadeArtID)).ToList().ForEach(atividade => atividade.ArtID = 0);
            artTela.Atividades.ToList().ForEach(atividade =>
            {
                if (atividade.AtividadeArtID <= 0)
                {
                    Atividades.Add(atividade);
                    return;
                }

                Atividades.LastOrDefault(x => x.AtividadeArtID == atividade.AtividadeArtID)?.Alterar(atividade);
            });

            EstadoValido();
            if (!EhValido) return;

            DataAtualizacaoeCrea = Now;
            UsuarioAtualizacaoeCrea = usuarioLogado.UsuarioID;
            NomeUsuarioAtualizacaoeCrea = usuarioLogado.Nome;
        }

        internal void ConfigurarParaInserir(UsuarioLogado usuario)
        {
            CodigoVerificacao = CodigoVerificacao ?? Guid.NewGuid().ToString();
            DataCadastro = DataCadastro = DataCadastro;
            ConfigurarParaInserirOuAlterar(this);

            UsuarioCadastroeCrea = usuario.UsuarioID;
            NomeUsuarioCadastroeCrea = usuario.Nome;
        }

        internal void VerificaSePodeSerVisualizadaPeloProfissionalOuEmpresa(UsuarioLogado usuarioLogado)
        {
            if (usuarioLogado.PessoaJuridicaID.HasValue) 
            {
                if (EmpresaContratada?.CNPJ != usuarioLogado.CNPJ) 
                {
                    AdicionarQuebraDeRegra($"A {usuarioLogado.NomeFantasia} não é a empresa contratada da ART {NumeroArt}!");
                    return;
                }

            }else if (Profissional?.CPF != usuarioLogado.CPF)
            {
                AdicionarQuebraDeRegra($"A ART {NumeroArt} não pertence ao profissional {usuarioLogado.Nome}!");
                return;
            }

            if (new[] { (byte)ESituacaoArtGalera.VÁLIDA, (byte)ESituacaoArtGalera.BAIXADA }.Contains(SituacaoAtual)) return;

            AdicionarQuebraDeRegra($"O profissional {usuarioLogado.Nome} não pode visualizar a ART {NumeroArt} porque a mesma está {((ESituacaoArtGalera)SituacaoAtual).Descricao()}!");
        }

        private void ConfigurarParaInserirOuAlterar(ArtSistemaLegado artTela)
        {
            CodigoVerificacao = CodigoVerificacao ?? Guid.NewGuid().ToString();
            DataCadastro = DataCadastro == MinValue ? Now : DataCadastro;

            Profissional = artTela.Profissional;
            NumeroRegistroVistoProfissionalSistema = $"{Profissional?.NumeroRegistro ?? Profissional?.NumeroVisto}{Profissional?.TipoProfissional}";
            EmpresaContratada = artTela.EmpresaContratada;
            NumeroRegistroEmpresaSistema = EmpresaContratada?.NumeroRegistro ?? string.Empty;

            EmailProfissionalSistema = artTela.EmailProfissionalSistema ?? string.Empty;
            TelefoneProfissionalSistema = artTela.TelefoneProfissionalSistema.RemoveMascara() ?? string.Empty;
            Sistema = artTela.Sistema ?? string.Empty;
            NumeroArtVinculada = artTela.NumeroArtVinculada ?? string.Empty;
            MotivoSituacaoAtual = artTela.MotivoSituacaoAtual ?? string.Empty;
            ObjetoContrato = artTela.ObjetoContrato ?? string.Empty;
            Honorario = artTela.Honorario ?? string.Empty;
            Observacao = artTela.Observacao ?? string.Empty;
            Contratante = artTela.Contratante ?? string.Empty;
            CpfCnpjContratante = artTela.CpfCnpjContratante.RemoveMascara() ?? string.Empty;
            CepContratante = artTela.CepContratante.RemoveMascara() ?? string.Empty;
            BairroContratante = artTela.BairroContratante ?? string.Empty;
            EnderecoContratante = artTela.EnderecoContratante ?? string.Empty;
            TelefoneContratante = artTela.TelefoneContratante.RemoveMascara() ?? string.Empty;
            NomeProprietario = artTela.NomeProprietario ?? string.Empty;
            CpfCnpjProprietario = artTela.CpfCnpjProprietario.RemoveMascara() ?? string.Empty;
            TelefoneProprietario = artTela.TelefoneProprietario.RemoveMascara() ?? string.Empty;
            BairroObra = artTela.BairroObra ?? string.Empty;
            CepObra = artTela.CepObra.RemoveMascara() ?? string.Empty;
            LogradouroObra = artTela.LogradouroObra ?? string.Empty;
            TelefoneObra = artTela.TelefoneObra.RemoveMascara() ?? string.Empty;
        }
    }
}