using System;
using System.Collections.Generic;
using System.Linq;
using Core.Logic.Autenticacao;
using Core.Logic.Cadastro;
using Core.Logic.ConstantTypes;
using Core.Logic.Financeiro;
using Core.Logic.Fiscalizacao.Comunicado;
using Core.Logic.Fiscalizacao.Cadastro;

namespace Core.Logic.Fiscalizacao.FichaVisita
{
    public class FichaVisita
    {
        public FichaVisita()
        {
            Anexos = new List<Anexo>();
            TelefonesProprietario = new List<Telefone>();
            TelefonesContratante = new List<Telefone>();
            EnderecosProprietario = new List<EnderecoFiscalizacao>();
            EnderecosContratante = new List<EnderecoFiscalizacao>();
            EnderecosObraServico = new List<EnderecoFiscalizacao>();
            Responsaveis = new List<ResponsavelFichaVisita>();
            ItensCedulaRural = new List<FichaVisitaCedulaRuralItem>();
            Comunicados = new List<ComunicadoFiscalizacao>();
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
        public int? TipoLocalValorID { get; set; }
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public bool? EhPropriedadeRural { get; set; }
        public string NomePropriedadeRural { get; set; }
        public string EnderecoPropriedadeRural { get; set; }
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
        public ETipoJustificativaArquivamento? TipoJustificativaArquivamentoValorID { get; set; }
        public string JustificativaArquivamento { get; set; }
        public ESituacaoFicaVisita SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public int? ArtID { get; set; }
        public  int? FichaVisitaPaiID { get; set; }

        public bool FichaEstaPendente => SituacaoValorID == ESituacaoFicaVisita.PENDENTE;
        public bool PossuiEnderecoObraServico => EnderecosObraServico.Any();

        public virtual Municipio CartorioMunicipio { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Pessoa PessoaProprietario { get; set; }
        public virtual Pessoa PessoaContratante { get; set; }
        public virtual PessoaFisica Fiscal { get; set; }
        public virtual Banco CartorioInstituicaoFinanceira { get; set; }
        public virtual Art.Art Art { get; set; }
        public virtual FichaVisita FichaVisitaPai { get; set; }
        public virtual MotivoFiscalizacao LocalObraServicoMotivoFiscalizacao { get; set; } 

        public virtual ICollection<Telefone> TelefonesProprietario { get; set; }
        public virtual ICollection<Telefone> TelefonesContratante { get; set; }
        public virtual ICollection<EnderecoFiscalizacao> EnderecosProprietario { get; set; }
        public virtual ICollection<EnderecoFiscalizacao> EnderecosContratante { get; set; }
        public virtual ICollection<EnderecoFiscalizacao> EnderecosObraServico { get; set; }
        public virtual ICollection<ResponsavelFichaVisita> Responsaveis { get; set; }
        public virtual ICollection<FichaVisitaCedulaRuralItem> ItensCedulaRural { get; set; }
        public virtual ICollection<FichaVisita> FichasFilhas { get; set; }
        public virtual ICollection<ComunicadoFiscalizacao> Comunicados { get; set; }

        public List<Anexo> Anexos { get; set; }


        public FichaVisita(Art.Art art, int usuarioCadastroID)
        {
            TelefonesProprietario = new List<Telefone>();
            TelefonesContratante = new List<Telefone>();
            EnderecosProprietario = new List<EnderecoFiscalizacao>();
            EnderecosContratante = new List<EnderecoFiscalizacao>();
            EnderecosObraServico = new List<EnderecoFiscalizacao>();
            Responsaveis = new List<ResponsavelFichaVisita>();
            ItensCedulaRural = new List<FichaVisitaCedulaRuralItem>();
            Anexos = new List<Anexo>();

            var cont = art.Contratantes.First();

            ArtID = art.ArtID;
            UsuarioCadastroID = usuarioCadastroID;
            DataCadastro = DateTime.Now;
            SituacaoValorID = ESituacaoFicaVisita.PENDENTE;
            NomeContratante = cont.NomeContratante;
            CpfCnpjContratante = cont.CpfCnpjContratante;

            if (cont.EnderecoArt != null)
            {
                var end = new EnderecoFiscalizacao(cont.EnderecoArt);

                if (cont.EnderecoArt.CoordenadaGeograficaID.HasValue)
                    end.CoordenadaGeografica = cont.EnderecoArt.CoordenadaGeografica;

                EnderecosContratante.Add(end);
            }

            if (cont.ObraServicoArt != null)
            {
                NomeProprietario = cont.ObraServicoArt.NomeProprietario;
                CpfCnpjProprietario = cont.ObraServicoArt.CpfCnpjProprietario;

                foreach (var enderecoArt in cont.ObraServicoArt.Enderecos)
                {
                    var end = new EnderecoFiscalizacao(enderecoArt);

                    if (enderecoArt.CoordenadaGeograficaID.HasValue)
                        end.CoordenadaGeografica = enderecoArt.CoordenadaGeografica.Clone();

                    EnderecosProprietario.Add(end);
                }

                var resp = new ResponsavelFichaVisita(art.Profissional)
                {
                    UsuarioCadastroID = usuarioCadastroID,
                    DataCadastro = DateTime.Now
                };

                resp.Atividades.Add(new AtividadeResponsavelFichaVisita { DataCadastro = DateTime.Now, UsuarioCadastroID = usuarioCadastroID });
                resp.Atividades.First().ArtsRrtsAtividadeResponsavelFichaVisita.Add(new ArtRrtAtividadeResponsavelFichaVisita
                {
                    ArtID = art.ArtID,
                    NumeroArtRrt = art.Numero
                });

                Responsaveis.Add(resp);

            }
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
                CartorioNumeroCedulaRural = CartorioNumeroCedulaRural,
                CartorioValorCedulaRural = CartorioValorCedulaRural,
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

            foreach (var tele in TelefonesProprietario)
                ficha.TelefonesProprietario.Add(tele.Clone());

            foreach (var tele in TelefonesContratante)
                ficha.TelefonesContratante.Add(tele.Clone());

            foreach (var end in EnderecosContratante)
                ficha.EnderecosContratante.Add(end.Clone());

            foreach (var end in EnderecosProprietario)
                ficha.EnderecosProprietario.Add(end.Clone());

            foreach (var end in EnderecosObraServico)
                ficha.EnderecosObraServico.Add(end.Clone());

            foreach (var resp in Responsaveis)
                ficha.Responsaveis.Add(resp.Clone());

            foreach (var item in ItensCedulaRural)
                ficha.ItensCedulaRural.Add(item.Clone());

            return ficha;
        }

    }
}