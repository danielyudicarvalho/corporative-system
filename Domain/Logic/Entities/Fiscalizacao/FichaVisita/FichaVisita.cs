namespace Domain.Logic.Entities.Fiscalizacao.FichaVisita
{
    using Architecture;
    using Art;
    using Autenticacao;
    using Cadastro;
    using Commons.Util;
    using Comunicado;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Fiscalizacao;
    using Entities.Cadastro;
    using Entities.Cadastro.Arquivo;
    using Entities.Cadastro.PF;
    using Financeiro;
    using Processo.Administrativo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class FichaVisita : BaseEntity
    {
        public FichaVisita() { }

        public FichaVisita(Art art, int usuarioCadastroID)
        {
            var cont = art.Contratantes.First();
            ArtID = art.ArtID;
            UsuarioCadastroID = usuarioCadastroID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoFichaVisita.PENDENTE;
            NomeContratante = cont.NomeContratante;
            CpfCnpjContratante = cont.CpfCnpjContratante;

            if (cont.EnderecoArt != null && cont.EnderecoArt.PaisID == (int)EPais.Brasil)
            {
                var end = new EnderecoFiscalizacao(cont.EnderecoArt);
                if (cont.EnderecoArt.CoordenadaGeograficaID.HasValue) end.CoordenadaGeografica = cont.EnderecoArt.CoordenadaGeografica;

                EnderecosContratante.Add(end);
            }

            if (cont.ObraServicoArt != null)
            {
                NomeProprietario = cont.ObraServicoArt.NomeProprietario;
                CpfCnpjProprietario = cont.ObraServicoArt.CpfCnpjProprietario;

                foreach (var enderecoArt in cont.ObraServicoArt.Enderecos)
                {
                    if (enderecoArt.PaisID == (int)EPais.Brasil)
                    {
                        var end = new EnderecoFiscalizacao(enderecoArt);
                        if (enderecoArt.CoordenadaGeograficaID.HasValue) end.CoordenadaGeografica = enderecoArt.CoordenadaGeografica.Clone();

                        EnderecosProprietario.Add(end);
                        EnderecosObraServico.Add(end);
                    }
                }

                var resp = new ResponsavelFichaVisita(art.Profissional)
                {
                    UsuarioCadastroID = usuarioCadastroID,
                    DataCadastro = Now
                };
                resp.Atividades.Add(new AtividadeResponsavelFichaVisita { DataCadastro = Now, UsuarioCadastroID = usuarioCadastroID });
                resp.Atividades.First().ArtsRrtsAtividadeResponsavelFichaVisita.Add(new ArtRrtAtividadeResponsavelFichaVisita
                {
                    ArtID = art.ArtID,
                    NumeroArtRrt = art.Numero
                });

                Responsaveis.Add(resp);
            }
        }

        public int FichaVisitaID { get; set; }
        public int? FiscalPessoaID { get; set; }
        public int? PessoaProprietarioID { get; set; }
        public string CpfCnpjProprietario { get; set; }
        public string NomeProprietario { get; set; }
        public string Email { get; set; }
        public string CaixaPostalProprietario { get; set; }
        public string CepCaixaPostalProprietario { get; set; }
        public string CpfCnpjContratante { get; set; }
        public string NomeContratante { get; set; }
        public string EmailContratante { get; set; }
        public int? PessoaContratanteID { get; set; }
        public string CaixaPostalContratante { get; set; }
        public string CepCaixaPostalContratante { get; set; }
        public DateTime? DataVisita { get; set; }
        public ETipoLocalObraServico? TipoLocalValorID { get; set; }
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public bool? EhPropriedadeRural { get; set; }
        public string NomePropriedadeRural { get; set; }
        public string EnderecoPropriedadeRural { get; set; }
        public string InscricaoEstadualPropriedadeRural { get; set; }
        public int? CoordenadaGeograficaPropriedadeRuralID { get; set; }
        public int? PropriedadeRuralMunicipioID { get; set; }

        public string CartorioNumeroCedulaRural { get; set; }
        public decimal? CartorioValorCedulaRural { get; set; }
        public string CartorioNomeLocal { get; set; }
        public string CartorioNumeroRegistroCedula { get; set; }
        public string CartorioNomeCartorio { get; set; }
        public int? CartorioMunicipioID { get; set; }
        public DateTime? CartorioDataEmissao { get; set; }
        public DateTime? CartorioDataValidade { get; set; }
        public int? CartorioInstituicaoFinanceiraID { get; set; }
        public string Observacao { get; set; }
        public int? MotivoFiscalizacaoArquivamentoID { get; set; }
        public string JustificativaArquivamento { get; set; }
        public ESituacaoFichaVisita SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? ArtID { get; set; }
        public int? FichaVisitaPaiID { get; set; }
        public string NumeroFichaVisitaMobile { get; set; }
        public DateTime? DataCadastroMobile { get; set; }
        public DateTime? DataTransmissao { get; set; }
        public int? UsuarioTransmissaoID { get; set; }
        public string NumeroDecisaoCamaraPlenario { get; set; }
        public int? AnoInicialSafra { get; set; }
        public int? AnoFinalSafra { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public int? MotivoFiscalizacaoSituacaoID { get; set; }
        public string JustificativaSituacao { get; set; }

        public bool FichaEstaPendente => SituacaoValorID == ESituacaoFichaVisita.PENDENTE;
        public bool PossuiEnderecoObraServico => EnderecosObraServico.Any();
        public virtual Municipio CartorioMunicipio { get; set; }
        public virtual Municipio MunicipioPropriedadeRural { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioTransmissao { get; set; }
        public virtual Pessoa PessoaProprietario { get; set; }
        public virtual Pessoa PessoaContratante { get; set; }
        public virtual PessoaFisica Fiscal { get; set; }
        public virtual Banco CartorioInstituicaoFinanceira { get; set; }
        public virtual Art Art { get; set; }
        public virtual FichaVisita FichaVisitaPai { get; set; }
        public virtual MotivoFiscalizacao LocalObraServicoMotivoFiscalizacao { get; set; }
        public virtual MotivoFiscalizacao MotivoFiscalizacaoArquivamento { get; set; }
        public virtual CoordenadaGeografica CoordenadaGeograficaPropriedadeRural { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual MotivoFiscalizacao MotivoSituacao { get; set; }

        public virtual ICollection<Telefone> TelefonesProprietario { get; set; } = new List<Telefone>();
        public virtual ICollection<Telefone> TelefonesContratante { get; set; } = new List<Telefone>();
        public virtual ICollection<EnderecoFiscalizacao> EnderecosProprietario { get; set; } = new List<EnderecoFiscalizacao>();
        public virtual ICollection<EnderecoFiscalizacao> EnderecosContratante { get; set; } = new List<EnderecoFiscalizacao>();
        public virtual ICollection<EnderecoFiscalizacao> EnderecosObraServico { get; set; } = new List<EnderecoFiscalizacao>();
        public virtual ICollection<ResponsavelFichaVisita> Responsaveis { get; set; } = new List<ResponsavelFichaVisita>();
        public virtual ICollection<FichaVisitaCedulaRuralItem> ItensCedulaRural { get; set; } = new List<FichaVisitaCedulaRuralItem>();
        public virtual ICollection<FichaVisita> FichasFilhas { get; set; } = new List<FichaVisita>();
        public virtual ICollection<ComunicadoFiscalizacao> Comunicados { get; set; } = new List<ComunicadoFiscalizacao>();
        public virtual ICollection<FichaVisitaSituacao> Situacoes { get; set; } = new List<FichaVisitaSituacao>();

        public List<Anexo> Anexos { get; set; } = new List<Anexo>();
        public IEnumerable<Telefone> TelefonesProprietarioValidos => TelefonesProprietario.Where(x => x.SituacaoValorID == ESituacaoTelefone.ATIVO);
        public IEnumerable<Telefone> TelefonesContratanteValidos => TelefonesContratante.Where(x => x.SituacaoValorID == ESituacaoTelefone.ATIVO);


        public bool EstaComSituacao(ESituacaoFichaVisita situacao) => SituacaoValorID == situacao;

        public bool PossuiIrregularidade() 
        {
            return Responsaveis.Any(r => r.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any() && a.IrregularidadesFiscalizadas.Any(ir => ir.PodeGerarAutoDeInfracao)));
        }

        public FichaVisita Clone()
        {
            var ficha = new FichaVisita
            {
                FiscalPessoaID = FiscalPessoaID,
                PessoaProprietarioID = PessoaProprietarioID,
                CpfCnpjProprietario = CpfCnpjProprietario,
                NomeProprietario = NomeProprietario,
                Email = Email,
                CaixaPostalProprietario = CaixaPostalProprietario,
                CepCaixaPostalProprietario = CepCaixaPostalProprietario,
                CpfCnpjContratante = CpfCnpjContratante,
                NomeContratante = NomeContratante,
                EmailContratante = EmailContratante,
                PessoaContratanteID = PessoaContratanteID,
                CaixaPostalContratante = CaixaPostalContratante,
                CepCaixaPostalContratante = CepCaixaPostalContratante,
                DataVisita = DataVisita,
                TipoLocalValorID = TipoLocalValorID,
                TipoLocalMotivoFiscalizacaoID = TipoLocalMotivoFiscalizacaoID,
                EhPropriedadeRural = EhPropriedadeRural,
                NomePropriedadeRural = NomePropriedadeRural,
                EnderecoPropriedadeRural = EnderecoPropriedadeRural,
                InscricaoEstadualPropriedadeRural = InscricaoEstadualPropriedadeRural,
                PropriedadeRuralMunicipioID = PropriedadeRuralMunicipioID,
                CartorioNumeroCedulaRural = CartorioNumeroCedulaRural,
                CartorioValorCedulaRural = CartorioValorCedulaRural,
                CoordenadaGeograficaPropriedadeRural = CoordenadaGeograficaPropriedadeRuralID.HasValue ? CoordenadaGeograficaPropriedadeRural.Clone() : null,
                NumeroDecisaoCamaraPlenario = NumeroDecisaoCamaraPlenario,
                AnoFinalSafra = AnoFinalSafra,
                AnoInicialSafra = AnoInicialSafra,
                CartorioNomeLocal = CartorioNomeLocal,
                CartorioNumeroRegistroCedula = CartorioNumeroRegistroCedula,
                CartorioNomeCartorio = CartorioNomeCartorio,
                CartorioMunicipioID = CartorioMunicipioID,
                CartorioDataEmissao = CartorioDataEmissao,
                CartorioDataValidade = CartorioDataValidade,
                CartorioInstituicaoFinanceiraID = CartorioInstituicaoFinanceiraID,
                Observacao = Observacao,
                ArtID = ArtID,
                FichaVisitaPaiID = FichaVisitaID
            };

            foreach (var telefone in TelefonesProprietarioValidos)
                ficha.TelefonesProprietario.Add(telefone.Clone());

            foreach (var telefone in TelefonesContratanteValidos)
                ficha.TelefonesContratante.Add(telefone.Clone());

            foreach (var endereco in EnderecosContratante)
                ficha.EnderecosContratante.Add(endereco.Clone());

            foreach (var endereco in EnderecosProprietario)
                ficha.EnderecosProprietario.Add(endereco.Clone());

            foreach (var endereco in EnderecosObraServico)
                ficha.EnderecosObraServico.Add(endereco.Clone());

            foreach (var responsavel in Responsaveis)
                ficha.Responsaveis.Add(responsavel.Clone());

            foreach (var item in ItensCedulaRural)
                ficha.ItensCedulaRural.Add(item.Clone());

            return ficha;
        }

        public void LimparCamposCartorio()
        {
            CartorioNumeroCedulaRural = null;
            CartorioValorCedulaRural = null;
            CartorioNomeLocal = null;
            CartorioNumeroRegistroCedula = null;
            CartorioNomeCartorio = null;
            CartorioMunicipioID = null;
            CartorioDataEmissao = null;
            CartorioDataValidade = null;
            CartorioInstituicaoFinanceiraID = null;
        }

        public void AtribuirValoresDeAcordoComTipoLocal(FichaVisita fichaVisita)
        {
            switch ((ETipoLocalObraServico?)TipoLocalMotivoFiscalizacaoID)
            {
                case ETipoLocalObraServico.Cartório:
                    CartorioNumeroCedulaRural = fichaVisita.CartorioNumeroCedulaRural;
                    CartorioValorCedulaRural = fichaVisita.CartorioValorCedulaRural;
                    CartorioNomeLocal = fichaVisita.CartorioNomeLocal;
                    CartorioNumeroRegistroCedula = fichaVisita.CartorioNumeroRegistroCedula;
                    CartorioNomeCartorio = fichaVisita.CartorioNomeCartorio;
                    CartorioMunicipioID = fichaVisita.CartorioMunicipioID;
                    CartorioDataEmissao = fichaVisita.CartorioDataEmissao;
                    CartorioDataValidade = fichaVisita.CartorioDataValidade;
                    CartorioInstituicaoFinanceiraID = fichaVisita.CartorioInstituicaoFinanceiraID;
                    AnoInicialSafra = fichaVisita.AnoInicialSafra;
                    AnoFinalSafra = fichaVisita.AnoFinalSafra;
                    break;
                case ETipoLocalObraServico.Decisão_de_Câmara_Especializada___________Plenário:
                    NumeroDecisaoCamaraPlenario = fichaVisita.NumeroDecisaoCamaraPlenario;
                    LimparCamposCartorio();
                    break;
                case ETipoLocalObraServico.Lavoura:
                case ETipoLocalObraServico.Receituário_Agronômico:
                case ETipoLocalObraServico.Revendas_de_Defensivos_Agricolas:
                    AnoInicialSafra = fichaVisita.AnoInicialSafra;
                    AnoFinalSafra = fichaVisita.AnoFinalSafra;
                    LimparCamposCartorio();
                    break;
                default:
                    LimparCamposCartorio();
                    AnoInicialSafra = null;
                    AnoFinalSafra = null;
                    NumeroDecisaoCamaraPlenario = null;
                    break;
            }
        }

        public bool FichaEhMobile()
        {
            return !string.IsNullOrEmpty(NumeroFichaVisitaMobile);
        }

        public bool ValidarFichaMobile()
        {
            if (FiscalPessoaID == null)
                AdicionarQuebraDeRegra("Fiscal não foi informadao!");

            if (!FichaEhMobile())
                AdicionarQuebraDeRegra("Ficha não possui número mobile!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Ficha não possui usuário de casdastro mobile!");

            if (!UsuarioTransmissaoID.HasValue || UsuarioTransmissaoID <= 0)
                AdicionarQuebraDeRegra("Ficha não possui Usuário de transmissão mobile!");

            if (!EnderecosObraServico.Any() || EnderecosObraServico.Any(t => t.CoordenadaGeografica == null))
                AdicionarQuebraDeRegra("Não foi informada a coordenada geográfica do local da obra/serviço!");

            return EhValido;
        }

        public void ValidaSeNomesDoMesmoCpfCnpjSaoIguais()
        {
            if (!string.IsNullOrEmpty(CpfCnpjContratante) && CpfCnpjContratante == CpfCnpjProprietario &&
                !string.IsNullOrEmpty(NomeContratante) && !NomeContratante.EhIgual(NomeProprietario))
                AdicionarQuebraDeRegra($"O {CpfCnpjContratante.FormatarIeCpfCnpj()} do contratante é o mesmo do proprietário porem os nomes estão divergentes, {NomeContratante} e {NomeProprietario}!");


            foreach (var responsavel in Responsaveis)
            {
                if(!string.IsNullOrEmpty(CpfCnpjContratante) && CpfCnpjContratante == responsavel.CpfCnpj &&
                    !string.IsNullOrEmpty(NomeContratante) && !NomeContratante.EhIgual(responsavel.Nome))
                    AdicionarQuebraDeRegra($"O {CpfCnpjContratante.FormatarIeCpfCnpj()} do contratante é o mesmo do responsável porem os nomes estão divergentes, {NomeContratante} e {responsavel.Nome}!");


                if (!string.IsNullOrEmpty(CpfCnpjProprietario) && CpfCnpjProprietario == responsavel.CpfCnpj &&
                    !string.IsNullOrEmpty(NomeProprietario) && !NomeProprietario.EhIgual(responsavel.Nome))
                    AdicionarQuebraDeRegra($"O {CpfCnpjProprietario.FormatarIeCpfCnpj()} do proprietário é o mesmo do responsável porem os nomes estão divergentes, {NomeProprietario} e {responsavel.Nome}!");
            }
        }


        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public bool TodosResponsaveisEstaoComAssinatura()
        {
            return Responsaveis.All(x => x.DataAssinatura.HasValue);
        }

        public void VerificaSeEstaComSituacao(ESituacaoFichaVisita situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A Ficha de Visita {FichaVisitaID} não está com a situação {situacao.Descricao()}!");
        }

        public void VerificaSeTodosResponsaveisEstaoComAssinatura()
        {
            if (TodosResponsaveisEstaoComAssinatura()) return;

            AdicionarQuebraDeRegra("Existe responsável sem PDF assinado!");
        }

        public void VerificaSeExisteResponsavelPorID(int responsavelFichaVisitaID)
        {
            if (Responsaveis.Any(x => x.ResponsavelFichaVisitaID == responsavelFichaVisitaID)) return;

            AdicionarQuebraDeRegra("Responsavel não encontrado!");
        }

        public void VerificaSePodeGerarComunicado()
        {
            if (!Responsaveis.Any(r => r.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any() && a.IrregularidadesFiscalizadas.Any(ir => !ir.Comunicados.Any() && !ir.AutosDeInfracao.Any() && ir.DeveGerarComunicado))))
            {
                AdicionarQuebraDeRegra("A ficha de visita não possui irregularidades pendentes de geração de comunicado!");
                return;
            }

            VerificaSeExisteAtividadeComPreenchimentoIncorreto();
        }

        public void VerificaSePodeGerarAutoInfracao()
        {
            var tiposNaoPermitidos = IrregularidadeFiscalizada.TiposQueNaoGeramAutoDeInfracao();

            if (!Responsaveis.Any(r => r.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any()
                && a.IrregularidadesFiscalizadas.Any(ir => !tiposNaoPermitidos.Contains((EIrregularidadeFiscalizada)ir.IrregularidadeFiscalizadaID))
                && a.IrregularidadesFiscalizadas.Any(ir => !tiposNaoPermitidos.Contains((EIrregularidadeFiscalizada)ir.IrregularidadeFiscalizadaID)
                && !ir.Comunicados.Any()
                && !ir.AutosDeInfracao.Any()))))
            {
                AdicionarQuebraDeRegra("A ficha de visita não possui irregularidades pendentes de geração de auto de infração!");
                return;
            }

            VerificaSeExisteAtividadeComPreenchimentoIncorreto();
        }

        public void VerificaSePodeArquivar()
        {
            if (SituacaoValorID == ESituacaoFichaVisita.ARQUIVADO)
            {
                AdicionarQuebraDeRegra($"A Ficha de Visita Nº {FichaVisitaID} já foi arquivada!");
                return;
            }

            if (Comunicados.Any())
            {
                AdicionarQuebraDeRegra("Não é possível arquivar uma Ficha de Visita com Comunicado gerado!!");
                return;
            }

            if (Responsaveis.Any(r => r.Atividades.Any(a => a.IrregularidadesFiscalizadas.Any(irf => irf.AutosDeInfracao.Any()))))
            {
                AdicionarQuebraDeRegra("Não é possível arquivar uma Ficha de Visita com Auto de Infração gerado!!");
                return;
            }
        }

        public bool PodeArquivar()
        {
            VerificaSePodeArquivar();
            return EhValido;
        }

        public bool VerificaSePodeEditar()
        {
            if (!FichaEstaPendente)
                AdicionarQuebraDeRegra("Essa Ficha de Visita não pode ser editada, pois não está pendente!");

            return EhValido;
        }

        public void AdicionarTelefoneProprietario(int usuarioID, Telefone telefone)
        {
            telefone.AtribuirSituacaoUsuarioDataCadastro(usuarioID);
            if (telefone.EstadoValido())
            {
                TelefonesProprietario.Add(telefone);
                return;
            }

            AdicionarQuebrasDeRegra(telefone.ObterMensagens());
        }

        public void AdicionarTelefoneContratante(int usuarioID, Telefone telefone)
        {
            telefone.AtribuirSituacaoUsuarioDataCadastro(usuarioID);
            if (telefone.EstadoValido())
            {
                TelefonesContratante.Add(telefone);
                return;
            }

            AdicionarQuebrasDeRegra(telefone.ObterMensagens());
        }

        public void CopiarDadosDoContratanteParaProprietario(int usuarioID)
        {
            if (!VerificaSePodeEditar()) return;

            CpfCnpjProprietario = CpfCnpjContratante;
            PessoaProprietarioID = PessoaContratanteID;
            NomeProprietario = NomeContratante;
            Email = EmailContratante;
            CaixaPostalProprietario = CaixaPostalContratante;
            CepCaixaPostalProprietario = CepCaixaPostalContratante;

            CopiarTelefoneContratanteParaProprietario(usuarioID);
        }

        internal void CopiarTelefoneContratanteParaProprietario(int usuarioID)
        {
            var telefones = CopiarTelefoneContratanteFichaVisita();
            if (telefones == null) return;

            if (telefones.All(t => TelefonesProprietarioValidos.Any(tel => tel.Numero == t.Numero && tel.TipoTelefoneValorID == t.TipoTelefoneValorID && tel.DDD == t.DDD && tel.OperadoraValorID == t.OperadoraValorID)))
            {
                AdicionarMensagem("Todos os telefones do contratante já foram incluídos no proprietário!", ETipoMensagem.INFORMATIVO);
                return;
            }

            foreach (var telefone in telefones)
            {
                if (TelefonesProprietarioValidos.Any(tel => tel.Numero == telefone.Numero && tel.TipoTelefoneValorID == telefone.TipoTelefoneValorID && tel.DDD == telefone.DDD && tel.OperadoraValorID == telefone.OperadoraValorID))
                    continue;

                AdicionarTelefoneProprietario(usuarioID, telefone);
                if (EhValido) continue;

                return;
            }
        }

        public void CopiarDadosDoProprietarioParaContratante(int usuarioID)
        {
            if (!VerificaSePodeEditar()) return;

            CpfCnpjContratante = CpfCnpjProprietario;
            PessoaContratanteID = PessoaProprietarioID;
            NomeContratante = NomeProprietario;
            EmailContratante = Email;
            CaixaPostalContratante = CaixaPostalProprietario;
            CepCaixaPostalContratante = CepCaixaPostalProprietario;

            CopiarTelefoneProprietarioParaContratante(usuarioID);
        }

        internal void CopiarTelefoneProprietarioParaContratante(int usuarioID)
        {
            var telefones = CopiarTelefoneProprietarioFichaVisita();
            if (telefones == null) return;

            if (telefones.All(t => TelefonesContratanteValidos.Any(tel => tel.Numero == t.Numero && tel.TipoTelefoneValorID == t.TipoTelefoneValorID && tel.DDD == t.DDD && tel.OperadoraValorID == t.OperadoraValorID)))
            {
                AdicionarMensagem("Todos os telefones do proprietário já foram incluídos no contratante!", ETipoMensagem.INFORMATIVO);
                return;
            }

            foreach (var telefone in telefones)
            {
                if (TelefonesContratanteValidos.Any(tel => tel.Numero == telefone.Numero && tel.TipoTelefoneValorID == telefone.TipoTelefoneValorID && tel.DDD == telefone.DDD && tel.OperadoraValorID == telefone.OperadoraValorID))
                    continue;

                AdicionarTelefoneContratante(usuarioID, telefone);
                if (EhValido) continue;

                return;
            }
        }

        public void AssinarPorResponsavel(int responsavelFichaVisitaID, int sumarioAnexoID, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoFichaVisita.AGUARDANDO_ASSINATURA);
            VerificaSeExisteResponsavelPorID(responsavelFichaVisitaID);
            if (!EhValido) return;

            var responsavel = Responsaveis.First(x => x.ResponsavelFichaVisitaID == responsavelFichaVisitaID);
            responsavel.Assinar(sumarioAnexoID, usuarioID);

            if (TodosResponsaveisEstaoComAssinatura()) FinalizarAssinatura(usuarioID);
        }

        public void FinalizarAssinatura(int usuarioID)
        {

            VerificaSeEstaComSituacao(ESituacaoFichaVisita.AGUARDANDO_ASSINATURA);
            VerificaSeTodosResponsaveisEstaoComAssinatura();

            if (!EhValido) return;

            SituacaoValorID = ESituacaoFichaVisita.CONCLUÍDA;
            InformarUsuarioDataAtualizacao(usuarioID);

            AdicionarSituacao(SituacaoValorID, usuarioID);
        }

        public void Arquivar(FichaVisita fichaVisitaTela, int usuarioID)
        {
            JustificativaArquivamento = fichaVisitaTela.JustificativaArquivamento;
            MotivoFiscalizacaoArquivamentoID = fichaVisitaTela.MotivoFiscalizacaoArquivamentoID;
            SituacaoValorID = ESituacaoFichaVisita.ARQUIVADO;
            InformarUsuarioDataAtualizacao(usuarioID);

            AdicionarSituacao(SituacaoValorID, usuarioID);
        }

        public void Concluir(int usuarioID)
        {
            SituacaoValorID = PossuiIrregularidade() ? ESituacaoFichaVisita.AGUARDANDO_VALIDAÇÃO : ESituacaoFichaVisita.AGUARDANDO_ASSINATURA;
            InformarUsuarioDataAtualizacao(usuarioID);

            AdicionarSituacao(SituacaoValorID, usuarioID);
        }

        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private void VerificaSeExisteAtividadeComPreenchimentoIncorreto()
        {
            if (!Responsaveis.Any(r => r.Atividades.Any(a => !a.AtividadeFiscalizadaID.HasValue || (!a.AreasModalidade.Any() && !a.ModalidadeValorID.HasValue) || !a.FaseExecucaoFiscalizacaoID.HasValue))) return;

            AdicionarQuebraDeRegra("A ficha de visita possui atividades com preenchimento incorreto!");
        }
        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private List<Telefone> CopiarTelefoneProprietarioFichaVisita()
        {
            if (TelefonesProprietarioValidos.Any())
                return TelefonesProprietarioValidos.Select(e => e.Clone()).ToList();

            AdicionarMensagem("O telefone do proprietário não foi informado na ficha!", ETipoMensagem.INFORMATIVO);
            return null;

        }
        private List<Telefone> CopiarTelefoneContratanteFichaVisita()
        {
            if (TelefonesContratanteValidos.Any()) return TelefonesContratante.Select(e => e.Clone()).ToList();

            AdicionarMensagem("O telefone do contratante não foi informado na ficha!", ETipoMensagem.INFORMATIVO);
            return null;
        }

        public void ValidarPeriodoSafra()
        {
            if (!new[]
            {
                ETipoLocalObraServico.Lavoura.ToInt32(),
                ETipoLocalObraServico.Cartório.ToInt32(),
                ETipoLocalObraServico.Receituário_Agronômico.ToInt32(),
                ETipoLocalObraServico.Revendas_de_Defensivos_Agricolas.ToInt32()
            }.Contains(TipoLocalMotivoFiscalizacaoID ?? 0)) return;

            if (!AnoInicialSafra.HasValue || !AnoFinalSafra.HasValue)
                AdicionarQuebraDeRegra("Na aba (Dados da Obra/Serviço) Informe o período da Safra (ano Início e Fim)!");

            if (AnoInicialSafra > AnoFinalSafra)
                AdicionarQuebraDeRegra("Na aba (Dados da Obra/Serviço) O ano inicial não pode ser maior que o final!");

        }

        public void LimparCamposPropriedadeRural()
        {
            NomePropriedadeRural = null;
            EnderecoPropriedadeRural = null;
            InscricaoEstadualPropriedadeRural = null;
            CoordenadaGeograficaPropriedadeRuralID = null;
            PropriedadeRuralMunicipioID = null;
        }

        public void EditarPropriedadeRural(FichaVisita fichaVisitaTela)
        {
            NomePropriedadeRural = fichaVisitaTela.NomePropriedadeRural;
            EnderecoPropriedadeRural = fichaVisitaTela.EnderecoPropriedadeRural;
            InscricaoEstadualPropriedadeRural = fichaVisitaTela.InscricaoEstadualPropriedadeRural;
            PropriedadeRuralMunicipioID = fichaVisitaTela.PropriedadeRuralMunicipioID;
        }
    }
}