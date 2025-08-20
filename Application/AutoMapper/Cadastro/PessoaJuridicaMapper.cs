namespace Application.AutoMapper.Cadastro
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using global::AutoMapper;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Cadastro.Componentes.Endereco;
    using ViewModel.Cadastro.Componentes.Telefone;
    using ViewModel.Cadastro.Pessoa;
    using ViewModel.Cadastro.Pessoa.Juridica.Visualizar;
    using ViewModel.Cadastro.Pessoa.Simplificada;
    using static System.DateTime;

    public partial class CadastroMapper
    {
        public void MapearPessoaJuridica()
        {
            CreateMap<PessoaJuridica, PessoaFiscalizacaoViewModel>()
                .ForMember(x => x.Nome, vw => vw.MapFrom(e => e.RazaoSocial));

            CreateMap<PessoaJuridicaViewModel, PessoaJuridica>()
                .ForMember(x => x.CpfCnpj, vw => vw.MapFrom(y => Funcoes.RemoveMascara(y.CpfCnpj)))
                .ForMember(c => c.DataAbertura, opt =>
                {
                    opt.Condition(x => x.DataAbertura != null && x.DataAbertura != MinValue);
                    opt.MapFrom(s => s.DataAbertura);
                })
                .ForMember(c => c.DataFechamento, opt =>
                {
                    opt.Condition(x => x.DataFechamento != null && x.DataFechamento != MinValue);
                    opt.MapFrom(s => s.DataFechamento);
                })
                .ForMember(x => x.CapitalSocial, vm => vm.MapFrom(f => Convert.ToDecimal(f.CapitalSocial)))
                .ForMember(v => v.Telefones, opt =>
                {
                    opt.Condition(x => x.TelefoneViewModel.Telefones.Any());
                    opt.MapFrom(s => s.TelefoneViewModel.Telefones);
                })
                .ForMember(x => x.Enderecos, vw => vw.MapFrom(y => from endereco in y.EnderecoViewModel.Enderecos select Mapper.Map<Endereco>(endereco)));
            CreateMap<PessoaJuridica, PessoaJuridicaViewModel>()
                .ForMember(x => x.PodeSerEditadoPeloUsuarioExterno, y => y.MapFrom(j => j.PodeSerEditadoPeloUsuarioExterno()))
                .ForMember(x => x.ContasBancarias, y => y.MapFrom(z => z.ContasBancariasAtivas))
                .ForMember(x => x.CpfCnpj, vw => vw.MapFrom(y => y.CpfCnpj.FormatarCNPJ()))
                .ForMember(x => x.NomeMatriz, o => o.MapFrom(x => x.Matriz != null ? x.Matriz.Nome : string.Empty))
                .ForMember(x => x.CpfCnpjMatriz, o => o.MapFrom(x => x.Matriz != null ? x.Matriz.CpfCnpj : string.Empty))
                .ForMember(p => p.TelefoneViewModel, o =>
                {
                    o.Condition(x => x.TelefonesValidos != null);
                    o.MapFrom(x => new TelefoneViewModel { Telefones = x.TelefonesValidos.ToList() });
                })
                .ForMember(p => p.EnderecoViewModel, o =>
                {
                    o.Condition(x => x.EnderecosValidos != null && x.EnderecosValidos.Any());
                    o.MapFrom(x => new EnderecoViewModel { Enderecos = x.EnderecosValidos.ToList() });
                })
                .ForMember(x => x.AtividadesEconomicas, y => y.MapFrom(z => z.AtividadesEconomicasAtivas))
                .ForMember(x => x.Componentes, y => y.MapFrom(z => z.ComponentesAtivos));
            CreateMap<PessoaJuridica, PessoaJuridicaPasso2ViewModel>()
                .ForMember(x => x.EmpresaNome, vw => vw.MapFrom(y => y.RazaoSocial))
                .ForMember(x => x.CnpjEmpresa, vw => vw.MapFrom(y => y.CpfCnpj.FormatarCNPJ()))
                .ForMember(x => x.QuantidadeTotalCotas, vw => vw.MapFrom(y => y.QuantidadeCotas ?? 0))
                .ForMember(x => x.PossuiEngenhariaOuAgronomiaNaRazaoSocial, vw => vw.MapFrom(y => y.PossuiEngenhariaOuAgronomiaNaRazaoSocial))
                .ForMember(p => p.GrupoNaturezaJuridicaID, o =>
                {
                    o.Condition(x => x.NaturezaJuridica != null);
                    o.MapFrom(x => x.NaturezaJuridica.GrupoNaturezaValorID);
                })
                .ForMember(p => p.Naturezas, o =>
                {
                    o.Condition(x => x.NaturezaJuridica != null);
                    o.MapFrom(x => new List<SelectListItem> { new SelectListItem { Value = x.NaturezaJuridicaID.ToString(), Text = x.NaturezaJuridica.Nome } });
                });
            CreateMap<PessoaJuridicaPasso2ViewModel, PessoaJuridica>()
                .ForMember(x => x.QuantidadeCotas, vw => vw.MapFrom(y => y.QuantidadeTotalCotas));
            CreateMap<PesquisaPessoaJuridicaViewModel, PessoaJuridica>()
                .ForMember(x => x.CpfCnpj, vw => vw.MapFrom(y => Funcoes.RemoveMascara(y.CpfCnpj)))
                .ForMember(p => p.TipoEmpresaValorID, o =>
                {
                    o.Condition(x => x.TipoEmpresaValorID != null && x.TipoEmpresaValorID != 0);
                    o.MapFrom(x => x.TipoEmpresaValorID);
                })
                .ForMember(p => p.SituacaoValorID, o =>
                {
                    o.Condition(x => x.SituacaoValorID != null && x.SituacaoValorID != 0);
                    o.MapFrom(x => x.SituacaoValorID);
                });
            CreateMap<ComponenteEmpresa, ComponenteEmpresaViewModel>()
                .ForMember(t => t.PessoaJuridicaID, vm => vm.MapFrom(x => x.PessoaID))
                .ForMember(t => t.EhProfissionalHabilitado, vm => vm.MapFrom(x => x.ProfissionalSistemaID.HasValue))
                .ForMember(t => t.EhEmpresaHabilitada, vm => vm.MapFrom(x => x.EmpresaSistemaID.HasValue))
                .ForMember(t => t.TipoEmpresaValorID, vm => vm.MapFrom(x => x.PessoaJuridica.TipoEmpresaValorID));
            CreateMap<ComponenteEmpresaViewModel, ComponenteEmpresa>()
                .ForMember(t => t.PessoaID, vm => vm.MapFrom(x => x.PessoaJuridicaID))
                .ForMember(t => t.CpfCnpj, vm => vm.MapFrom(x => x.CpfCnpj.RemoveMascara()));
            CreateMap<PessoaSimplificadaPJViewModel, PessoaJuridica>()
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(z => z.Cnpj.RemoveMascara()))
                .ForMember(x => x.Nome, y => y.MapFrom(z => z.NomeFantasia))
                .ForMember(x => x.Enderecos, y =>
                {
                    y.Condition(z => z.Endereco != null || z.Enderecos.Any());
                    y.MapFrom(z => z.Endereco != null ? new List<Endereco> { Mapper.Map<Endereco>(z.Endereco) } : Mapper.Map<List<Endereco>>(z.Enderecos));
                })
                .ForMember(x => x.Telefones, y =>
                {
                    y.Condition(z => z.Telefone != null || z.Telefones.Any());
                    y.MapFrom(z => z.Telefone != null ? new List<Telefone> { Mapper.Map<Telefone>(z.Telefone) } : Mapper.Map<List<Telefone>>(z.Telefones));
                });
            CreateMap<PessoaJuridica, PessoaSimplificadaPJViewModel>()
                .ForMember(x => x.Cnpj, y => y.MapFrom(z => z.CpfCnpj))
                .ForMember(x => x.NomeFantasia, y => y.MapFrom(z => z.Nome))
                .ForMember(x => x.Enderecos, y => y.MapFrom(z => Mapper.Map<List<Endereco>>(z.EnderecosValidos)))
                .ForMember(x => x.Telefones, y => y.MapFrom(z => Mapper.Map<List<Telefone>>(z.TelefonesValidos)));
            CreateMap<ComponenteEmpresa, VisualizarComponenteEmpresaViewModel>()
                .ForMember(x => x.Tipo, y => y.MapFrom(z => !z.ProfissionalSistemaID.HasValue && !z.EmpresaSistemaID.HasValue ? "Não Habilitado" : "Habilitado"))
                .ForMember(x => x.GrauInstrucaoValorID, y => y.MapFrom(z => (EGrauInstrucao?)z.GrauInstrucaoValorID));
            CreateMap<AtividadeEconomicaPessoaJuridica, VisualizarAtividadeEconomicaPessoaJuridicaViewModel>()
                .ForMember(x => x.TipoAtividadeEconomicaValorID, y => y.MapFrom(z => z.AtividadePrimaria ? ETipoAtividadeEconomica.Primária : ETipoAtividadeEconomica.Secundária));
            CreateMap<PessoaJuridicaMovimento, VisualizarPessoaJuridicaMovimentoViewModel>()
                .ForMember(x => x.NomeNaturezaJuridica, y => y.MapFrom(z => z.NaturezaJuridica != null ? z.NaturezaJuridica.Nome : string.Empty));
            CreateMap<PessoaJuridica, VisualizarPessoaJuridicaViewModel>()
                .ForMember(x => x.CpfCnpj, y => y.MapFrom(z => z.CpfCnpj))
                .ForMember(x => x.NomeMatriz, y => y.MapFrom(z => z.Matriz != null ? z.Matriz.Nome : string.Empty))
                .ForMember(x => x.CpfCnpjMatriz, y => y.MapFrom(z => z.Matriz != null ? z.Matriz.CpfCnpj : string.Empty))
                .ForMember(x => x.CapitalSocialMatriz, y => y.MapFrom(z => z.Matriz != null ? z.Matriz.CapitalSocial ?? 0 : 0))
                .ForMember(x => x.GrupoNaturezaValorID, y => y.MapFrom(z => (EGrupoNaturezaJuridica?)(z.NaturezaJuridica != null ? z.NaturezaJuridica.GrupoNaturezaValorID : (int?)null)))
                .ForMember(x => x.NomeNaturezaJuridica, y => y.MapFrom(z => z.NaturezaJuridica != null ? z.NaturezaJuridica.Nome : string.Empty))
                .ForMember(x => x.ContasBancarias, y => y.MapFrom(z => z.ContasBancariasAtivas))
                .ForMember(x => x.ChavesPix, y => y.MapFrom(z => z.ChavesPixAtivas))
                .ForMember(x => x.Enderecos, y => y.MapFrom(z => z.EnderecosValidos))
                .ForMember(x => x.Telefones, y => y.MapFrom(z => z.TelefonesValidos))
                .ForMember(x => x.Solicitacoes, y => y.MapFrom(z => z.SolicitacoesComProtocolo))
                .ForMember(x => x.ProcessosAtendimento, y => y.MapFrom(z => z.SolicitacoesComProcesso.Select(s => s.Processo)))
                .ForMember(x => x.DividasAtiva, y => y.MapFrom(z => z.DividasAtivaValidas))
                .ForMember(x => x.MovimentosPessoaJuridica, y => y.MapFrom(z => z.Movimentos))
                .ForMember(x => x.AtividadesEconomicas, y => y.MapFrom(z => z.AtividadesEconomicasAtivas))
                .ForMember(x => x.Componentes, y => y.MapFrom(z => z.ComponentesAtivos));
        }
    }
}