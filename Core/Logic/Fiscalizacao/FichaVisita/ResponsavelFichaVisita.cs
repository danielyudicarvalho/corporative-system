using System;
using System.Collections.Generic;
using System.Linq;
using Commons.Util;
using Core.Logic.Cadastro;
using Core.Logic.ConstantTypes.Cadastro;
using Core.Logic.ConstantTypes.Fiscalizacao;

namespace Core.Logic.Fiscalizacao.FichaVisita
{
    public class ResponsavelFichaVisita
    {
        public ResponsavelFichaVisita()
        {
            MensagemValidacao = new List<string>();
            Atividades = new List<AtividadeResponsavelFichaVisita>();
        }

        public int ResponsavelFichaVisitaID { get; set; }
        public int FichaVisitaID { get; set; }
        public ETipoResponsavelFiscalizacao? TipoResponsavelValorID { get; set; }
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string NumeroRegistro { get; set; }
        public EUF? UFRegistroID { get; set; }
        public string NumeroVisto { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool EhDoSistema { get; set; }
        public bool FoiAdicionadoComoNovo { get; set; }
        public int? PessoaID { get; set; }
        public string ObservacaoEndereco { get; set; }
        public bool EhContratante { get; set; }

        public virtual FichaVisita FichaVisita { get; set; }
        public virtual Pessoa Pessoa { get; set; }
        public virtual ICollection<AtividadeResponsavelFichaVisita> Atividades { get; set; }


        public ResponsavelFichaVisita(ProfissionalSistema profissional)
        {
            Email = profissional.Email;
            CpfCnpj = profissional.CpfCnpj;
            EhDoSistema = true;
            Nome = profissional.Nome;
            NumeroRegistro = profissional.NumeroRegistro;
            UFRegistroID = profissional.UFRegistroID;
            PessoaID = profissional.PessoaID;
            Atividades = new List<AtividadeResponsavelFichaVisita>();
        }

        public ResponsavelFichaVisita Clone()
        {
            return new ResponsavelFichaVisita
            {
                TipoResponsavelValorID = TipoResponsavelValorID,
                CpfCnpj = CpfCnpj,
                Nome = Nome,
                Email = Email,
                NumeroRegistro = NumeroRegistro,
                NumeroVisto = NumeroVisto,
                EhDoSistema = EhDoSistema,
                FoiAdicionadoComoNovo = FoiAdicionadoComoNovo,
                PessoaID = PessoaID,
                ObservacaoEndereco = ObservacaoEndereco,
                EhContratante = EhContratante
            };
        }
        public string ResponsavelDescricao
        {
            get
            {
                var responsavelDescricao = string.Empty;

                if (!string.IsNullOrEmpty(CpfCnpj))
                    responsavelDescricao += CpfCnpj.FormatarIeCpfCnpj();

                if (!string.IsNullOrEmpty(CpfCnpj) && !string.IsNullOrEmpty(Nome))
                    responsavelDescricao += " - ";

                if (!string.IsNullOrEmpty(Nome))
                    responsavelDescricao += Nome;

                return responsavelDescricao;
            }
        }

        public bool EhArquiteto => TipoResponsavelValorID.HasValue && !new[] { ETipoResponsavelFiscalizacao.Empresa, ETipoResponsavelFiscalizacao.Leigo, ETipoResponsavelFiscalizacao.Profissional }.Contains(TipoResponsavelValorID.Value);
        public bool ValidoParaFinalizar { get { return !MensagemValidacao.Any(); } }
        public bool PossuiEnderecoCorrespondencia => Pessoa != null && Pessoa.EnderecosValidos.Any(x => x.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA);
        public string SituacaoProfissionalEmpresa => Pessoa != null ? Pessoa is ProfissionalSistema ? ((ProfissionalSistema)Pessoa).SituacaoProfissionalValorID.Descricao() : ((EmpresaSistema)Pessoa).SituacaoEmpresaSistemaValorID.Descricao() : string.Empty;
        public bool EmailFoiInformado => !string.IsNullOrWhiteSpace(Email);
        public bool PossuiApenasUmEndereco => Pessoa != null && Pessoa.EnderecosValidos.Count() == 1;
        public bool ResponsavelEhProfissionalDoSistema => Pessoa is ProfissionalSistema;
        public bool ResponsavelEhEmpresaDoSistema => Pessoa is EmpresaSistema;
        public List<string> MensagemValidacao { get; set; }
    }
}