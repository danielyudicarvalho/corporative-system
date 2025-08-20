namespace Domain.Logic.Entities.Receituario
{
    using Architecture;
    using Art;
    using Autenticacao;
    using Cadastro;
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Externa;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ReceitaAgronomica : BaseEntity
    {
        public ReceitaAgronomica() { }

        public ReceitaAgronomica(ReceitaAgronomicaProdutor produtor, int culturaIDIAGRO, string culturaDescricao, ProfissionalSistema profissional)
        {
            ReceitaAgronomicaProdutor = produtor;
            ProfissionalID = profissional?.PessoaID ?? 0;
            ProfissionalSistema = profissional;
            EditarCultura(culturaIDIAGRO, culturaDescricao);
            SituacaoValorID = ESituacaoReceituario.PENDENTE;
            DataCadastro = Now;
        }

        public ReceitaAgronomica(ReceitaAgroExterna receitaAgroExterna)
        {
            ProfissionalID = receitaAgroExterna.ProfissionalCredenciado.ProfissionalSistemaID;
            ProfissionalSistema = receitaAgroExterna.ProfissionalCredenciado.ProfissionalSistema;
            CpfProfissional = receitaAgroExterna.CpfProfissional;
            NomeProfissional = receitaAgroExterna.NomeProfissional;

            NumeroReceitaExterno = receitaAgroExterna.NumeroReceita;
            DataEmissao = receitaAgroExterna.DataEmissao;
            LocalDescarteEmbalagemID = receitaAgroExterna.LocalDescarteEmbalagemID;
            CulturaIDIAGRO = receitaAgroExterna.CulturaIDIAGRO;
            CulturaDescricao = receitaAgroExterna.CulturaDescricao;
            ReceitaAgroExternaID = receitaAgroExterna.ReceitaAgroExternaID;
            SituacaoValorID = ESituacaoReceituario.ATIVO;
            DataCadastro = Now;

            ReceitaAgronomicaProdutor = new ReceitaAgronomicaProdutor(receitaAgroExterna);

            foreach (var recomendacao in receitaAgroExterna.Recomendacoes)
                RecomendacoesTecnicas.Add(new ReceitaAgronomicaRecomendacaoTecnica(recomendacao));
        }

        public int ReceitaAgronomicaID { get; set; }
        public int ProfissionalID { get; set; }
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string RnpProfissional { get; set; }
        public EUF? UfRegistroProfissionalID { get; set; }
        public string NumeroRegistroProfissional { get; set; }
        public string NumeroVistoProfissional { get; set; }
        public int? CodigoCulturaIagroID { get; set; }
        public string NumeroReceita { get; set; }
        public string NumeroReceitaExterno { get; set; }
        public DateTime DataEmissao { get; set; }
        public int? LocalDescarteEmbalagemID { get; set; }
        public int? CulturaIDIAGRO { get; set; }
        public string CulturaDescricao { get; set; }
        public bool Excluido { get; set; }
        public DateTime? DataExclusao { get; set; }
        public string MotivoCancelamento { get; set; }
        public DateTime? DataCancelamento { get; set; }
        public int? UsuarioCancelamentoID { get; set; }
        public int? ReceitaAgroExternaID { get; set; }
        public int? EnderecoCorrespondenciaID { get; set; }
        public int? RestricaoID { get; set; }
        public ESituacaoReceituario SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? ArtID { get; set; }

        public virtual Cultura Cultura { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual ReceitaAgronomicaProdutor ReceitaAgronomicaProdutor { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual LocalDescarteEmbalagem LocalDescarte { get; set; }
        public virtual Usuario UsuarioCancelamento { get; set; }
        public virtual ReceitaAgroExterna ReceitaAgroExterna { get; set; }
        public virtual Endereco EnderecoCorrespondencia { get; set; }
        public virtual Restricao Restricao { get; set; }
        public virtual Art Art { get; set; }

        public virtual ICollection<ReceitaAgronomicaRecomendacaoTecnica> RecomendacoesTecnicas { get; set; } = new List<ReceitaAgronomicaRecomendacaoTecnica>();
        public virtual ICollection<ProfissionalTitulo> TitulosDoProfissional { get; set; } = new List<ProfissionalTitulo>();
        public virtual ICollection<ProfissionalSistemaMovimentoRA> Movimentos { get; set; } = new List<ProfissionalSistemaMovimentoRA>();

        public string TituloProfissional => TitulosDoProfissional.Any() ? string.Join(" / ", TitulosDoProfissional.Select(t => t.DescricaoTitulo).Distinct()) : ProfissionalSistema != null ? string.Join(" / ", ProfissionalSistema.TitulosValidos.Select(t => t.DescricaoTitulo)) : null;

        public string ObterDescricaoProfissional()
        {
            if (!string.IsNullOrEmpty(CpfProfissional))
                return $"{CpfProfissional.FormatarCPF()} - {NomeProfissional}";

            return ProfissionalSistema?.ProfissionalDescricao();
        }

        internal void VerificaSePermiteEmissao(int profissionalPessoaID)
        {
            VerificaSeEstaComSituacao(ESituacaoReceituario.PENDENTE);
            VerificaSePertenceAoProfissional(profissionalPessoaID);
            VerificaSeProfissionalPodeEmitirReceita();

            if (!CulturaIDIAGRO.HasValue) AdicionarQuebraDeRegra("Não foi informada a cultura da IAGRO para esta receita!");
        }

        public void ValidarPasso1()
        {
            if (ProfissionalID == 0 || ProfissionalSistema == null)
            {
                AdicionarQuebraDeRegra("Profissional do sistema não informado!");
                return;
            }

            VerificaSeProfissionalPodeEmitirReceita();

            if (ReceitaAgronomicaProdutor == null)
                AdicionarQuebraDeRegra("Informe o Produtor!");
            else if (!ReceitaAgronomicaProdutor.EstadoValido())
                AdicionarQuebrasDeRegra(ReceitaAgronomicaProdutor.ObterMensagens());

            if (!CulturaIDIAGRO.HasValue || CulturaIDIAGRO == 0 || string.IsNullOrEmpty(CulturaDescricao))
                AdicionarQuebraDeRegra("Informe a Cultura!");
        }

        internal void EditarPasso1(ReceitaAgronomicaProdutor produtor, int culturaIDIAGRO, string culturaDescricao, int profissionalID)
        {
            VerificaSePermiteEmissao(profissionalID);

            if (!EhValido) return;

            ReceitaAgronomicaProdutor?.Editar(produtor);

            EditarCultura(culturaIDIAGRO, culturaDescricao);

            ValidarPasso1();

            if (!EhValido) return;

            AtualizarUsuarioDataAtualizacaoComProfssional();
        }

        internal void VerificaSePodeAdicionarRecomendacaoTecnica(int profissionalID)
        {
            if (RecomendacoesTecnicas.Count > 2)
                AdicionarQuebraDeRegra("O receituário não pode conter mais do que 3 (três) recomendações técnicas.");

            VerificaSePermiteEmissao(profissionalID);
        }

        internal void AdicionarRecomendacao(ReceitaAgronomicaRecomendacaoTecnica recomendacao, int profissionalID)
        {
            VerificaSePodeAdicionarRecomendacaoTecnica(profissionalID);

            if (!EhValido) return;

            if (recomendacao.EstadoValido())
            {
                RecomendacoesTecnicas.Add(recomendacao);
                AtualizarUsuarioDataAtualizacaoComProfssional();
            }
            else
                AdicionarQuebrasDeRegra(recomendacao.ObterMensagens());
        }

        internal void RemoverRecomendacao(int recomendacaoTecnicaID, int profissionalID)
        {
            VerificaSePermiteEmissao(profissionalID);

            if (!EhValido) return;

            var recomendacao =
                RecomendacoesTecnicas.FirstOrDefault(x => x.RecomendacaoTecnicaID == recomendacaoTecnicaID);

            if (recomendacao == null)
            {
                AdicionarQuebraDeRegra("Recomendação técnica não encontrada!");
                return;
            }

            recomendacao.Excluir();

            AtualizarUsuarioDataAtualizacaoComProfssional();

        }

        internal void InformarLocalDeDescarte(int localDescarteEmbalagemID, int profissionalID)
        {
            VerificaSePermiteEmissao(profissionalID);

            if (!EhValido) return;

            LocalDescarteEmbalagemID = localDescarteEmbalagemID;

            EstadoValido();
        }

        public override bool EstadoValido()
        {
            ValidarPasso1();
            if (!EhValido) return false;

            if (!RecomendacoesTecnicas.Any())
                AdicionarQuebraDeRegra("Informe ao menos uma recomendação técnica.");

            if (RecomendacoesTecnicas.Count > 3)
            {
                AdicionarQuebraDeRegra("O receituário não pode conter mais do que 3 (três) recomendações técnicas.");
                return false;
            }

            foreach (var recomendacao in RecomendacoesTecnicas)
            {
                if (recomendacao.EstadoValido()) continue;

                AdicionarQuebrasDeRegra(recomendacao.ObterMensagens());
            }

            if (LocalDescarteEmbalagemID == null || LocalDescarteEmbalagemID <= 0)
                AdicionarQuebraDeRegra("Informe o local de devolução das embalagens vazias.");

            return EhValido;
        }

        public bool PermiteCancelamento()
        {
            return ESituacaoReceituario.ATIVO == SituacaoValorID;
        }

        public bool PermiteEdicao()
        {
            return SituacaoValorID == ESituacaoReceituario.PENDENTE && CulturaIDIAGRO.HasValue;
        }

        public bool PermiteExclusao()
        {
            return SituacaoValorID == ESituacaoReceituario.PENDENTE;
        }

        public void VerificaSePossuiNumeroGerado()
        {
            if (!string.IsNullOrEmpty(NumeroReceita)) return;

            AdicionarQuebraDeRegra("Receita não possui número gerado!");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoReceituario situacao)
        {
            if (SituacaoValorID != situacao)
                AdicionarQuebraDeRegra($"A receita não está {situacao.Descricao()}!");
        }

        public void GerarNumero(string maiorNumeroEmitidoNoAno)
        {
            const string fmtCont = "0000";
            const string fmtID = "000000";

            var total = !string.IsNullOrEmpty(maiorNumeroEmitidoNoAno) ? Convert.ToInt32(maiorNumeroEmitidoNoAno.Substring(0, 4)) : 0;
            total++;

            NumeroReceita = total.ToString(fmtCont) + Today.Year + ProfissionalID.ToString(fmtID);
        }

        internal void Finalizar(string maiorNumeroEmitidoNoAno, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReceituario.PENDENTE);
            if (!EhValido) return;

            FinalizarOuFinalizarExterna(maiorNumeroEmitidoNoAno, usuarioID);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoReceituario.ATIVO;
            DataEmissao = Now;
            AtualizarUsuarioDataAtualizacaoComProfssional();
        }

        internal void FinalizarExterna(string maiorNumeroEmitidoNoAno, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReceituario.ATIVO);
            if (!EhValido) return;

            FinalizarOuFinalizarExterna(maiorNumeroEmitidoNoAno, usuarioID);
            if (!EhValido) return;

            AtualizarUsuarioDataAtualizacaoComProfssional();
        }

        internal void Cancelar(string motivo, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReceituario.ATIVO);
            if (!EhValido) return;


            ProfissionalSistema.EstornaSaldoRA(this, usuarioID);

            if (!ProfissionalSistema.EhValido)
            {
                AdicionarQuebrasDeRegra(ProfissionalSistema.ObterMensagens());
                return;
            }

            SituacaoValorID = ESituacaoReceituario.CANCELADO;
            MotivoCancelamento = motivo;
            DataCancelamento = Now;
            UsuarioCancelamentoID = usuarioID;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void Excluir(int profissionalID)
        {
            if (Excluido) return;

            VerificaSeEstaComSituacao(ESituacaoReceituario.PENDENTE);
            VerificaSePertenceAoProfissional(profissionalID);

            if (!EhValido) return;

            Excluido = true;
            DataExclusao = Now;
            AtualizarUsuarioDataAtualizacaoComProfssional();
        }

        internal void VerificaSeCopiouDadosDoProfissional()
        {
            if (string.IsNullOrWhiteSpace(CpfProfissional))
                AdicionarQuebraDeRegra("Obrigatório informar o CPF do profissional!");

            if (string.IsNullOrWhiteSpace(NomeProfissional))
                AdicionarQuebraDeRegra("Obrigatório informar o nome do profissional!");

            if (string.IsNullOrWhiteSpace(NumeroRegistroProfissional))
                AdicionarQuebraDeRegra("Obrigatório informar o número de registro do profissional!");

            if (!EnderecoCorrespondenciaID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o endereço de correspondência do profissional!");

            if (!TitulosDoProfissional.Any())
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um título do profissional!");

            if (!UfRegistroProfissionalID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a UF de registro do profissional!");
        }

        internal void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        private void FinalizarOuFinalizarExterna(string maiorNumeroEmitidoNoAno, int usuarioID)
        {
            EstadoValido();
            if (!EhValido) return;

            if (!string.IsNullOrEmpty(maiorNumeroEmitidoNoAno) && maiorNumeroEmitidoNoAno.Contains("Erro"))
            {
                AdicionarQuebraDeRegra("Não foi possível gerar o número da receita!");
                return;
            }

            ConfigurarCamposProfissional(ProfissionalSistema);
            GerarNumero(maiorNumeroEmitidoNoAno);
            VerificaSePossuiNumeroGerado();
            VerificaSeCopiouDadosDoProfissional();
            if (!EhValido) return;

            ProfissionalSistema.DebitarSaldoRA(this, usuarioID);
            if (ProfissionalSistema.EhValido) return;

            AdicionarQuebrasDeRegra(ProfissionalSistema.ObterMensagens());
        }
        private void VerificaSeProfissionalPodeEmitirReceita()
        {
            ProfissionalSistema.VerificaSePodeEmitirRA();

            if (!ProfissionalSistema.EhValido) AdicionarQuebrasDeRegra(ProfissionalSistema.ObterMensagens());
        }
        private void EditarCultura(int culturaIDIAGRO, string culturaDescricao)
        {
            if (CulturaIDIAGRO == culturaIDIAGRO) return;

            RecomendacoesTecnicas.Clear();
            CulturaIDIAGRO = culturaIDIAGRO;
            CulturaDescricao = culturaDescricao;
        }
        private void VerificaSePertenceAoProfissional(int profissionalPessoaID)
        {
            if (ProfissionalID != profissionalPessoaID)
                AdicionarQuebraDeRegra("Receituário pertence a outro profissional!");
        }
        private void ConfigurarCamposProfissional(ProfissionalSistema profissional)
        {
            CpfProfissional = CpfProfissional ?? profissional.Cpf;
            NomeProfissional = NomeProfissional ?? profissional.Nome;
            RnpProfissional = profissional.RegistroNacionalProfissional;
            UfRegistroProfissionalID = profissional.UFRegistroID;
            NumeroRegistroProfissional = profissional.NumeroRegistro;
            NumeroVistoProfissional = profissional.NumeroVisto;
            EnderecoCorrespondencia = profissional.ObterEnderecoCorrespondencia();
            EnderecoCorrespondenciaID = EnderecoCorrespondencia?.EnderecoID;
            TitulosDoProfissional = profissional.TitulosValidos.ToList();

            ConfigurarRestricao(profissional);
        }
        private void ConfigurarRestricao(ProfissionalSistema profissional)
        {
            if (profissional.PossuiRestricaoAtiva(ETipoRestricao.Decisão_Judicial________Permite_emissão_RA))
            {
                Restricao = profissional.ObterRestricaoPorTipo(ETipoRestricao.Decisão_Judicial________Permite_emissão_RA);
                RestricaoID = Restricao?.RestricaoID;
            }
            else if (profissional.TitulosValidos.Any(x => x.TituloProfissional.PossuiRestricaoAtiva(ETipoRestricao.Decisão_Judicial________Permite_emissão_RA)))
            {
                Restricao = profissional.TitulosValidos.FirstOrDefault(x => x.TituloProfissional.PossuiRestricaoAtiva(ETipoRestricao.Decisão_Judicial________Permite_emissão_RA))?.TituloProfissional?.ObterRestricaoPorTipo(ETipoRestricao.Decisão_Judicial________Permite_emissão_RA);
                RestricaoID = Restricao?.RestricaoID;
            }
        }
        private void AtualizarUsuarioDataAtualizacaoComProfssional()
        {
            InformarUsuarioDataAtualizacao(ProfissionalSistema?.Usuarios?.FirstOrDefault()?.UsuarioID ?? 0);
        }
    }
}