using Core.Logic.ConstantTypes.Art;

namespace Core.Logic.Art
{
    using Atendimento;
    using Cadastro;
    using ConstantTypes;
    using Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Receituario;

    public class Art
    {
        public Art()
        {
            Contratantes = new List<ContratanteArt>();
            AtividadesTecnicas = new List<AtividadeTecnicaArt>();
            Complementares = new List<Art>();
            Vinculadas = new List<Art>();
            Certidoes = new List<CertidaoAcervoTecnico>();
            Titulos = new List<TituloProfissionalArt>();
            QuadrosTecnicos = new List<QuadroTecnico>();
            BlocosReceitaAgronomica = new List<BlocoReceitaAgronomica>();
        }

        public int ArtID { get; set; }
        public ETipoArt TipoArtValorID { get; set; }
        public string Numero { get; set; }
        public int? ArtVinculadaID { get; set; }
        public int? ArtSubistituidaID { get; set; }
        public string NumeroArtVinculada { get; set; }
        public int? ArtComplementarID { get; set; }
        public ETipoVinculoParticipacaoTecnica? TipoVinculoParticipacaoTecnicaValorID { get; set; }
        public ETipoParticipacaoTecnica? TipoParticipacaoTecnicaValorID { get; set; }
        public int? EmpresaContratadaID { get; set; }
        public int ProfissionalID { get; set; }
        public string Observacao { get; set; }
        public int? EntidadeClasseID { get; set; }
        public bool? Lei9307 { get; set; }
        public bool? Decreto5296 { get; set; }
        public bool? PossuiContratosSubEmpreitada { get; set; }
        public int? TituloFinenceiroID { get; set; }
        public ESituacaoART SituacaoValorID { get; set; }
        public DateTime? DataConclusao { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataBaixa { get; set; }
        public DateTime? DataCancelamento { get; set; }
        public bool EhAposteriori { get; set; }
        public string NumeroArtSubstituida { get; set; }
        public int? UsuarioAprovouDeferiuSubID { get; set; }
        public string MotivoIndeferimentoSubstituicao { get; set; }

        public bool Excluido { get; set; }
        public DateTime? DataExclusao { get; set; }

        public virtual EmpresaSistema EmpresaContratada { get; set; }
        public virtual ProfissionalSistema Profissional { get; set; }
        public virtual PessoaJuridica EntidadeClasse { get; set; }
        public virtual Art ArtComplementar { get; set; }
        public virtual Art ArtSubistituida { get; set; }
        public virtual Art ArtVinculada { get; set; }
        public virtual Titulo TituloFinenceiro { get; set; }
        public virtual ICollection<ContratanteArt> Contratantes { get; set; }
        public virtual ICollection<AtividadeTecnicaArt> AtividadesTecnicas { get; set; }
        public virtual ICollection<Art> Complementares { get; set; }
        public virtual ICollection<Art> Vinculadas { get; set; }
        public virtual ICollection<CertidaoAcervoTecnico> Certidoes { get; set; }
        public virtual ICollection<TituloProfissionalArt> Titulos { get; set; }
        public virtual ICollection<SolicitacaoItemArt> SolicitacoesItemArt { get; set; }
        public virtual ICollection<QuadroTecnico> QuadrosTecnicos { get; set; }
        public virtual ICollection<BlocoReceitaAgronomica> BlocosReceitaAgronomica { get; set; }

        //Campos não mapeados
        public string TitulosStr => string.Join(" - ", Titulos.Select(t => t.ProfissionalTitulo.DescricaoTitulo));
        public string NomeContratante => TipoArtValorID == ETipoArt.OBRA_SERVIÇO || TipoArtValorID == ETipoArt.CARGO__FUNÇÃO ? (Contratantes.Any() ? Contratantes.First().NomeContratante : string.Empty) : Contratantes.Count > 1 ? "Vários" : (Contratantes.Any() ? Contratantes.First().NomeContratante : string.Empty);
        public string ControllerArt => TipoArtValorID == ETipoArt.OBRA_SERVIÇO ? "ArtObraServico" : TipoArtValorID == ETipoArt.CARGO__FUNÇÃO ? "ArtCargoFuncao" : "ArtMultiplaMensal";
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string NumeroRegistroVistoProfissional { get; set; }
        public string CpfCnpjContratante { get; set; }
        public bool PodeSerComplementada => SituacaoValorID == ESituacaoART.ATIVA && TipoArtValorID == ETipoArt.OBRA_SERVIÇO && !ArtComplementarID.HasValue;
        public bool PodeSerSubstituida => SituacaoValorID == ESituacaoART.ATIVA;
        public bool PodeExcluir => SituacaoValorID == ESituacaoART.CONCLUÍDA || SituacaoValorID == ESituacaoART.PENDENTE;


        public bool EhSubstituicao => !string.IsNullOrEmpty(NumeroArtSubstituida) || ArtSubistituidaID.HasValue;


        public EnderecoArt EnderecoDaObra()
        {

            if (TipoArtValorID == 0) return null;

            switch (TipoArtValorID)
            {
                case ETipoArt.OBRA_SERVIÇO:
                    return Contratantes.Any() ? Contratantes.First().ObraServicoArt.Enderecos.FirstOrDefault() : null;

                case ETipoArt.MULTIPLA_MENSAL:
                case ETipoArt.CARGO__FUNÇÃO:
                    return Contratantes.Any() ? Contratantes.First().EnderecoArt : null;

            }

            return null;
        }

        public Art Clone()
        {
            DateTime now = DateTime.Now;
            Art a = new Art
            {
                AtividadesTecnicas = AtividadesTecnicas.Select(at => new AtividadeTecnicaArt
                {
                    AtividadeArtID = at.AtividadeArtID, TipoObraServicoArtID = at.TipoObraServicoArtID, TipoObraServicoComplementoArtID = at.TipoObraServicoComplementoArtID, Quantidade = at.Quantidade, UnidadeMedidaAtividadeArtID = at.UnidadeMedidaAtividadeArtID
                }).ToList(),
                DataCadastro = now, DataConclusao = now, Decreto5296 = Decreto5296, EmpresaContratadaID = EmpresaContratadaID, EntidadeClasseID = EntidadeClasseID, Lei9307 = Lei9307, ProfissionalID = ProfissionalID, PossuiContratosSubEmpreitada = PossuiContratosSubEmpreitada, Observacao = Observacao, Titulos = Titulos.Select(t => new TituloProfissionalArt {ProfissionalTituloID = t.ProfissionalTituloID}).ToList(), SituacaoValorID = ESituacaoART.PENDENTE, TipoArtValorID = TipoArtValorID, TipoParticipacaoTecnicaValorID = TipoParticipacaoTecnicaValorID, TipoVinculoParticipacaoTecnicaValorID = TipoVinculoParticipacaoTecnicaValorID,
            };
            foreach (var item in Contratantes)
            {
                ContratanteArt ca = new ContratanteArt
                {
                    CpfCnpjContratante = item.CpfCnpjContratante, EnderecoArt = new EnderecoArt
                    {
                        Bairro = item.EnderecoArt.Bairro, Cep = item.EnderecoArt.Cep, Cidade = item.EnderecoArt.Cidade, Complemento = item.EnderecoArt.Complemento, CoordenadaGeografica = item.EnderecoArt.CoordenadaGeograficaID.HasValue ? new CoordenadaGeografica
                        {
                            LatitudeGrau = item.EnderecoArt.CoordenadaGeografica.LatitudeGrau, LatitudeMinuto = item.EnderecoArt.CoordenadaGeografica.LatitudeMinuto, LatitudeSegundo = item.EnderecoArt.CoordenadaGeografica.LatitudeSegundo, LongitudeGrau = item.EnderecoArt.CoordenadaGeografica.LongitudeGrau, LongitudeMinuto = item.EnderecoArt.CoordenadaGeografica.LongitudeMinuto, LongitudeSegundo = item.EnderecoArt.CoordenadaGeografica.LongitudeSegundo, TipoPosicaoGeograficaLatitudeValorID = item.EnderecoArt.CoordenadaGeografica.TipoPosicaoGeograficaLatitudeValorID, TipoPosicaoGeograficaLongitudeValorID = item.EnderecoArt.CoordenadaGeografica.TipoPosicaoGeograficaLongitudeValorID
                        } : null,
                        Estado = item.EnderecoArt.Estado, Logradouro = item.EnderecoArt.Logradouro, MunicipioID = item.EnderecoArt.MunicipioID, Numero = item.EnderecoArt.Numero, PaisID = item.EnderecoArt.PaisID
                    },
                    NomeContratante = item.NomeContratante, TipoContratanteValorID = item.TipoContratanteValorID
                };
                switch (TipoArtValorID)
                {
                    case ETipoArt.OBRA_SERVIÇO:
                        ca.ObraServicoArt = new ObraServicoArt
                        {
                            AtividadeRealizadaEscritorioProfissional = item.ObraServicoArt.AtividadeRealizadaEscritorioProfissional, CodigoObraPublica = item.ObraServicoArt.CodigoObraPublica, CpfCnpjProprietario = item.ObraServicoArt.CpfCnpjProprietario, CustoObraValorContrato = item.ObraServicoArt.CustoObraValorContrato, DataCelebracaoContrato = item.ObraServicoArt.DataCelebracaoContrato, DataInicio = item.ObraServicoArt.DataInicio, Finalidade = item.ObraServicoArt.Finalidade, NomeProprietario = item.ObraServicoArt.NomeProprietario, NumeroContrato = item.ObraServicoArt.NumeroContrato, NumeroConvenio = item.ObraServicoArt.NumeroConvenio, PrevisaoTermino = item.ObraServicoArt.PrevisaoTermino, TipoAcaoInstitucionalValorID = item.ObraServicoArt.TipoAcaoInstitucionalValorID, EhPericiaJudicial = item.ObraServicoArt.EhPericiaJudicial, Enderecos = item.ObraServicoArt.Enderecos.Select(e => new EnderecoArt
                            {
                                Bairro = e.Bairro, Cep = e.Cep, Cidade = e.Cidade, Complemento = e.Complemento, CoordenadaGeografica = e.CoordenadaGeograficaID.HasValue ? new CoordenadaGeografica
                                {
                                    LatitudeGrau = e.CoordenadaGeografica.LatitudeGrau, LatitudeMinuto = e.CoordenadaGeografica.LatitudeMinuto, LatitudeSegundo = e.CoordenadaGeografica.LatitudeSegundo, LongitudeGrau = e.CoordenadaGeografica.LongitudeGrau, LongitudeMinuto = e.CoordenadaGeografica.LongitudeMinuto, LongitudeSegundo = e.CoordenadaGeografica.LongitudeSegundo, TipoPosicaoGeograficaLatitudeValorID = e.CoordenadaGeografica.TipoPosicaoGeograficaLatitudeValorID, TipoPosicaoGeograficaLongitudeValorID = e.CoordenadaGeografica.TipoPosicaoGeograficaLongitudeValorID
                                } : null,
                                Estado = e.Estado, Logradouro = e.Logradouro, MunicipioID = e.MunicipioID, Numero = e.Numero, PaisID = e.PaisID
                            }).ToList()
                        };
                        break;
                    case ETipoArt.MULTIPLA_MENSAL:
                        ca.ObraServicoArtMultiplaMensal = new ObraServicoArtMultiplaMensal
                        {
                            DataInicio = item.ObraServicoArtMultiplaMensal.DataInicio, NumeroConvenio = item.ObraServicoArtMultiplaMensal.NumeroConvenio, NumeroDocumento = item.ObraServicoArtMultiplaMensal.NumeroDocumento, PrevisaoTermino = item.ObraServicoArtMultiplaMensal.PrevisaoTermino, TipoAcaoInstitucionalValorID = item.ObraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID, TipoDocumentoValorID = item.ObraServicoArtMultiplaMensal.TipoDocumentoValorID, ValorContrato = item.ObraServicoArtMultiplaMensal.ValorContrato
                        };
                        break;
                    case ETipoArt.CARGO__FUNÇÃO:
                        ca.VinculoContratual = new VinculoContratual
                        {
                            DataInicio = item.VinculoContratual.DataInicio, DesignacaoCargoFuncao = item.VinculoContratual.DesignacaoCargoFuncao, EnderecoArt = new EnderecoArt
                            {
                                Bairro = item.VinculoContratual.EnderecoArt.Bairro, Cep = item.VinculoContratual.EnderecoArt.Cep, Cidade = item.VinculoContratual.EnderecoArt.Cidade, Complemento = item.VinculoContratual.EnderecoArt.Complemento, CoordenadaGeografica = item.VinculoContratual.EnderecoArt.CoordenadaGeograficaID.HasValue ? new CoordenadaGeografica
                                {
                                    LatitudeGrau = item.VinculoContratual.EnderecoArt.CoordenadaGeografica.LatitudeGrau, LatitudeMinuto = item.VinculoContratual.EnderecoArt.CoordenadaGeografica.LatitudeMinuto, LatitudeSegundo = item.VinculoContratual.EnderecoArt.CoordenadaGeografica.LatitudeSegundo, LongitudeGrau = item.VinculoContratual.EnderecoArt.CoordenadaGeografica.LongitudeGrau, LongitudeMinuto = item.VinculoContratual.EnderecoArt.CoordenadaGeografica.LongitudeMinuto, LongitudeSegundo = item.VinculoContratual.EnderecoArt.CoordenadaGeografica.LongitudeSegundo, TipoPosicaoGeograficaLatitudeValorID = item.VinculoContratual.EnderecoArt.CoordenadaGeografica.TipoPosicaoGeograficaLatitudeValorID, TipoPosicaoGeograficaLongitudeValorID = item.VinculoContratual.EnderecoArt.CoordenadaGeografica.TipoPosicaoGeograficaLongitudeValorID
                                } : null,
                                Estado = item.VinculoContratual.EnderecoArt.Estado, Logradouro = item.VinculoContratual.EnderecoArt.Logradouro, MunicipioID = item.VinculoContratual.EnderecoArt.MunicipioID, Numero = item.VinculoContratual.EnderecoArt.Numero, PaisID = item.VinculoContratual.EnderecoArt.PaisID
                            },
                            PrevisaoTermino = item.VinculoContratual.PrevisaoTermino, TipoVinculoValorID = item.VinculoContratual.TipoVinculoValorID, UnidadeAdministrativaID = item.VinculoContratual.UnidadeAdministrativaID
                        };
                        break;
                }
                a.Contratantes.Add(ca);
            }
            return a;
        }
    }
}
