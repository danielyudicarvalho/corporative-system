namespace Domain.Logic.Entities.Fiscalizacao.FichaVisita
{
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Fiscalizacao;
    using Entities.Cadastro;
    using Entities.Cadastro.Arquivo;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Cadastro.PJ.Empresa;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public class ResponsavelFichaVisita
    {
        public ResponsavelFichaVisita() { }

        public ResponsavelFichaVisita(ProfissionalSistema profissional)
        {
            Email = profissional.Email;
            CpfCnpj = profissional.CpfCnpj;
            EhDoSistema = true;
            TipoResponsavelValorID = ETipoResponsavelFiscalizacao.PROFISSIONAL;
            Nome = profissional.Nome;
            NumeroRegistro = profissional.NumeroRegistro;
            UFRegistroID = profissional.UFRegistroID;
            PessoaID = profissional.PessoaID;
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
        public int? EnderecoFiscalizacaoID { get; set; }
        public int? SumarioAnexoPdfAssinadoID { get; set; }
        public int? UsuarioAssinaturaID { get; set; }
        public DateTime? DataAssinatura { get; set; }

        public virtual SumarioAnexo SumarioAnexoPdfAssinado { get; set; }
        public virtual FichaVisita FichaVisita { get; set; }
        public virtual Pessoa Pessoa { get; set; }
        public virtual EnderecoFiscalizacao Endereco { get; set; }
        public virtual Usuario UsuarioAssinatura { get; set; }

        public virtual ICollection<AtividadeResponsavelFichaVisita> Atividades { get; set; } = new List<AtividadeResponsavelFichaVisita>();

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
                EhContratante = EhContratante,
                Endereco = EnderecoFiscalizacaoID.HasValue ? Endereco.Clone() : null
            };
        }

        public string ObterIrregulariadaFiscalizada() 
        {
            if (!Atividades.Any() || Atividades.Any(i=>!i.IrregularidadesFiscalizadas.Any())) return null; 

            var str = new StringBuilder();
            foreach (var atividade in Atividades)
                foreach (var item in atividade.IrregularidadesFiscalizadas)                
                    str.Append(item.IrregularidadeFiscalizada?.Descricao);                

            return str.ToString();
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

        public bool EhArquiteto => TipoResponsavelValorID.HasValue && !new[] { ETipoResponsavelFiscalizacao.EMPRESA, ETipoResponsavelFiscalizacao.LEIGO, ETipoResponsavelFiscalizacao.PROFISSIONAL }.Contains(TipoResponsavelValorID.Value);
        public bool ValidoParaFinalizar => !MensagemValidacao.Any();
        public bool PossuiEnderecoCorrespondencia => Pessoa != null && Pessoa.EnderecosValidos.Any(x => x.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA);
        public string SituacaoProfissionalEmpresa => Pessoa != null ? Pessoa is ProfissionalSistema ? ((ProfissionalSistema)Pessoa).SituacaoProfissionalValorID.Descricao() : ((EmpresaSistema)Pessoa).SituacaoEmpresaSistemaValorID.Descricao() : string.Empty;
        public bool EmailFoiInformado => !string.IsNullOrWhiteSpace(Email);
        public bool PossuiApenasUmEndereco => Pessoa != null && Pessoa.EnderecosValidos.Count() == 1;
        public bool ResponsavelEhProfissionalDoSistema => Pessoa is ProfissionalSistema;
        public bool ResponsavelEhEmpresaDoSistema => Pessoa is EmpresaSistema;
        public ETipoPessoa TipoPessoa => Pessoa?.ObterTipoPessoa() ?? (string.IsNullOrWhiteSpace(CpfCnpj) ? 0 : CpfCnpj.ValidarCPF() ? ETipoPessoa.FÍSICA : CpfCnpj.ValidarCnpj() ? ETipoPessoa.JURÍDICA : 0);
        public List<string> MensagemValidacao { get; set; } = new List<string>();

        public void Assinar(int sumarioAnexoID, int usuarioID)
        {
            if (SumarioAnexoPdfAssinadoID.HasValue) return;

            SumarioAnexoPdfAssinadoID = sumarioAnexoID;
            DataAssinatura = DateTime.Now;
            UsuarioAssinaturaID = usuarioID;
        }
    }
}