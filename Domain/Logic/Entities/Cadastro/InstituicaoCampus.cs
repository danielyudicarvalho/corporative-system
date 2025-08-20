namespace Domain.Logic.Entities.Cadastro
{
    using Commons.Util;
    using Architecture;
    using System.Linq;
    using PJ;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes.Cadastro;

    public class InstituicaoCampus : BaseEntity
    {
        public InstituicaoCampus()
        {
            Enderecos = new List<Endereco>();
            Telefones = new List<Telefone>();
            CursosCampus = new List<InstituicaoCurso>();
        }

        public int InstituicaoCampusID { get; set; }
        public int PessoaJuridicaID { get; set; }
        public int MunicipioID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual PessoaJuridica Instituicao { get; set; }
        public virtual Municipio Municipio { get; set; }
        public virtual ICollection<Endereco> Enderecos { get; set; }
        public virtual ICollection<Telefone> Telefones { get; set; }
        public virtual ICollection<InstituicaoCurso> CursosCampus { get; set; }



        public void AtribuirSituacaoUsuarioDataCadastro(int usuarioID)
        {
            if (InstituicaoCampusID != 0) return;

            foreach (var endereco in Enderecos)
                endereco.AtribuirSituacaoUsuarioDataCadastro(usuarioID);

            foreach (var telefone in Telefones)
                telefone.AtribuirSituacaoUsuarioDataCadastro(usuarioID);

            foreach (var curso in CursosCampus)
            {
                curso.SituacaoValorID = ESituacao.ATIVO;
                curso.Curso = null;
            }

            if (Instituicao.PessoaID == 0)
                ConfigurarCampoCadastroPessoaJuridica(usuarioID);

            SituacaoValorID = ESituacao.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = DateTime.Now;
        }


        public void Editar(InstituicaoCampus instituicaoCampusTela, int usuarioID)
        {
            Nome = instituicaoCampusTela.Nome;
            Email = instituicaoCampusTela.Email;
            MunicipioID = instituicaoCampusTela.MunicipioID;
            Instituicao = instituicaoCampusTela.Instituicao;

            AtualizarCampus(instituicaoCampusTela);
            AtualizarEnderecos(instituicaoCampusTela, usuarioID);
            AtualizarTelefones(instituicaoCampusTela, usuarioID);

            if (Instituicao.PessoaID == 0)
                ConfigurarCampoCadastroPessoaJuridica(usuarioID);

            InformarUsuarioDataAtualizacao(usuarioID);
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = DateTime.Now;
        }

        public void InformarPessoaJuridica(PessoaJuridica pessoaJuridica, int usuarioID)
        {
            if (pessoaJuridica == null) return;
            Instituicao.SituacaoValorID = pessoaJuridica.SituacaoValorID;
            Instituicao.RazaoSocial = pessoaJuridica.RazaoSocial;
            pessoaJuridica.AdicionarMovimento(EOrigemCadastroPJ.Instituição, pessoaJuridica, Instituicao, usuarioID);

            pessoaJuridica.Nome = Instituicao.Nome;
            pessoaJuridica.Email = Instituicao.Email;
            Instituicao = pessoaJuridica;
            Instituicao.Nome = pessoaJuridica.Nome;
            Instituicao.Email = pessoaJuridica.Email;
            PessoaJuridicaID = pessoaJuridica.PessoaID;
        }

        private void ConfigurarCampoCadastroPessoaJuridica(int usuarioID)
        {
            Instituicao.TipoEmpresaValorID = ETipoEmpresa.Instituição_de_Ensino;
            Instituicao.RazaoSocial = Instituicao.Nome;
            Instituicao.ConfiguraPropriedadeEhMatriz();
            Instituicao.PossuiEngenhariaOuAgronomiaNaRazaoSocial = Instituicao.Nome.ToLower().Contains("engenharia");
            Instituicao.ConfigurarCamposParaInsercao(usuarioID);
            Instituicao.SituacaoValorID = ESituacaoPessoa.ATIVO;
            Instituicao.AdicionarMovimento(EOrigemCadastroPJ.Instituição, null, Instituicao, usuarioID);
        }

        private void AtualizarCampus(InstituicaoCampus instituicaoCampusTela)
        {
            List<InstituicaoCurso> cursosNovos = instituicaoCampusTela.CursosCampus.Where(cc => !CursosCampus.Any(x => x.CursoID == cc.CursoID && x.SituacaoValorID == ESituacao.ATIVO)).ToList();
            List<int> cursosExcluidos = CursosCampus.Where(cc => cc.SituacaoValorID == ESituacao.ATIVO && instituicaoCampusTela.CursosCampus.Except(cursosNovos).All(x => x.CursoID != cc.CursoID)).Select(c => c.CursoID).ToList();
            foreach (var item in CursosCampus.Where(c => cursosExcluidos.Any(x => x == c.CursoID)))
                item.SituacaoValorID = ESituacao.EXCLUÍDO;

            foreach (var curso in cursosNovos)
            {
                curso.SituacaoValorID = ESituacao.ATIVO;
                curso.Curso = null;
                CursosCampus.Add(curso);
            }
        }

        private void AtualizarEnderecos(InstituicaoCampus instituicaoCampusTela, int usuarioID)
        {
            List<Endereco> enderecosNovos = instituicaoCampusTela.Enderecos.Where(e => e.EnderecoID == 0).ToList();
            List<int> enderecosExcluidos = Enderecos.Where(cc => cc.SituacaoValorID == ESituacaoEndereco.ATIVO && instituicaoCampusTela.Enderecos.Except(enderecosNovos).All(x => x.EnderecoID != cc.EnderecoID)).Select(c => c.EnderecoID).ToList();
            foreach (var item in Enderecos.Where(e => enderecosExcluidos.Any(x => x == e.EnderecoID)))
                item.Excluir(usuarioID);

            foreach (var endereco in enderecosNovos)
            {
                endereco.AtribuirSituacaoUsuarioDataCadastro(usuarioID);
                if (endereco.ValidarNovoEndereco())
                    Enderecos.Add(endereco);
            }
        }

        private void AtualizarTelefones(InstituicaoCampus instituicaoCampusTela, int usuarioID)
        {
            List<Telefone> telefonesNovos = instituicaoCampusTela.Telefones.Where(e => e.TelefoneID == 0).ToList();
            List<int> enderecosExcluidos = Telefones.Where(cc => cc.SituacaoValorID == ESituacaoTelefone.ATIVO && instituicaoCampusTela.Telefones.Except(telefonesNovos).All(x => x.TelefoneID != cc.TelefoneID)).Select(c => c.TelefoneID).ToList();
            foreach (var item in Telefones.Where(e => enderecosExcluidos.Any(x => x == e.TelefoneID)))
                item.Excluir(usuarioID);

            foreach (var telefone in telefonesNovos)
            {
                telefone.AtribuirSituacaoUsuarioDataCadastro(usuarioID);
                if (telefone.ValidarNovoTelefone())
                    Telefones.Add(telefone);
            }
        }

        public void Excluir(int usuarioID)
        {
            if (SituacaoValorID == ESituacao.EXCLUÍDO) return;

            SituacaoValorID = ESituacao.EXCLUÍDO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(Instituicao.CpfCnpj))
                AdicionarQuebraDeRegra("Informe o CNPJ!");
            else if (!Instituicao.CpfCnpj.RemoveMascara().ValidarCnpj())
                AdicionarQuebraDeRegra("O CNPJ não é válido!");

            if (string.IsNullOrWhiteSpace(Instituicao.Nome))
                AdicionarQuebraDeRegra("Informe o Nome da Instituição!");

            if (!string.IsNullOrWhiteSpace(Instituicao.Email) && !Funcoes.ValidaEmail(Instituicao.Email))
                AdicionarQuebraDeRegra("O E-mail da Instituição não é válido!");

            if (string.IsNullOrWhiteSpace(Nome))
                AdicionarQuebraDeRegra("Informe o Nome Fantasia!");

            if (!string.IsNullOrWhiteSpace(Email) && !Funcoes.ValidaEmail(Email))
                AdicionarQuebraDeRegra("O E-mail não é válido!");

            if (!CursosCampus.Any())
                AdicionarQuebraDeRegra("Informe ao menos um Curso!");

            if (!Enderecos.Any())
                AdicionarQuebraDeRegra("Informe ao menos um Endereço!");
            else
            {
                int municipioid = Enderecos.First().MunicipioID;
                if (Enderecos.Any(x => x.MunicipioID != municipioid))
                    AdicionarQuebraDeRegra("Todos os endereços devem corresponder ao mesmo município!");
            }

            if (Instituicao.TipoEmpresaValorID != ETipoEmpresa.Instituição_de_Ensino)
                AdicionarQuebraDeRegra($"A Empresa {Instituicao.CpfCnpj.FormatarCNPJ()} - {Nome} não é uma instituição de ensino!");

            if (Enderecos.Count > 4)
                AdicionarQuebraDeRegra("Só e permitido adicionar no máximo quatro endereços!");

            if (!Telefones.Any())
                AdicionarQuebraDeRegra("Informe ao menos um Telefone!");

            if (!Instituicao.EhValido)
            {
                AdicionarMensagens(Instituicao.ObterMensagens());
                EhValido = false;
            }

            return EhValido;
        }
    }
}
