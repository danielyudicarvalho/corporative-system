namespace Application.AutoMapper.Cadastro
{
    using Commons.Util;
    using Domain.Logic.Entities;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.Avaliacao;
    using Domain.Logic.Entities.Cadastro.Calendario;
    using Domain.Logic.Entities.Cadastro.Correios;
    using Domain.Logic.Entities.Cadastro.Curriculo;
    using Domain.Logic.Entities.Cadastro.Judicial;
    using Domain.Logic.Entities.Cadastro.Noticia;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PJ;
    using global::AutoMapper;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Cadastro;
    using ViewModel.Cadastro.Avaliacao;
    using ViewModel.Cadastro.Calendario;
    using ViewModel.Cadastro.Calendario.Manutencao;
    using ViewModel.Cadastro.Cartorio;
    using ViewModel.Cadastro.Componentes;
    using ViewModel.Cadastro.Componentes.Endereco;
    using ViewModel.Cadastro.Componentes.Telefone;
    using ViewModel.Cadastro.Convenio;
    using ViewModel.Cadastro.Correios;
    using ViewModel.Cadastro.Curriculo;
    using ViewModel.Cadastro.Curriculo.Inserir;
    using ViewModel.Cadastro.Curso;
    using ViewModel.Cadastro.Enquete;
    using ViewModel.Cadastro.InstituicaoCampus;
    using ViewModel.Cadastro.Judicial;
    using ViewModel.Cadastro.Municipio;
    using ViewModel.Cadastro.Noticia;
    using ViewModel.Cadastro.Pergunta;
    using ViewModel.Cadastro.Pergunta.Resposta;
    using ViewModel.Cadastro.Pessoa;
    using ViewModel.Cadastro.Pessoa.Simplificada;
    using ViewModel.Cadastro.Restricao;
    using ViewModel.Cadastro.TituloProfissional;
    using ViewModel.Cadastro.Valor;
    using ViewModel.Financeiro.ContaBancaria;

    public partial class CadastroMapper : Profile
    {
        public CadastroMapper()
        {
            MapearArquivo();
            MapearPostagem();
            MapearPessoaFisica();
            MapearProfissionalSistema();
            MapearPessoaJuridica();
            MapearEmpresaSistema();
            MapearTarefa();
            MapearRenovacaoTerco();
            FeriadoMapper();

            CreateMap<Protocolo, ProtocoloViewModel>();
            CreateMap<ProtocoloViewModel, Protocolo>();
            CreateMap<Pessoa, PessoaViewModel>();
            CreateMap<PessoaViewModel, Pessoa>();
            CreateMap<ValorViewModel, Valor>();
            CreateMap<Valor, ValorViewModel>();
            CreateMap<TipoViewModel, Tipo>();
            CreateMap<TelefoneViewModel, Telefone>()
                .ForMember(t => t.DDD, vm => vm.MapFrom(x => x.DDD.Descricao().SoNumeros()));
            CreateMap<Telefone, TelefoneViewModel>();
            CreateMap<EnderecoViewModel, Endereco>()
                .ForMember(x => x.Cep, vw => vw.MapFrom(y => Funcoes.RemoveMascara(y.Cep)))
                .ForMember(x => x.MunicipioID, vw => vw.MapFrom(y => y.MunicipioEnderecoID));
            CreateMap<Endereco, EnderecoViewModel>()
                  .ForMember(x => x.MunicipioNome, vw => vw.MapFrom(y => y.Municipio.Nome))
                  .ForMember(x => x.MunicipioEnderecoID, vm => vm.MapFrom(j => j.MunicipioID))
                  .ForMember(x => x.UnidadeFederativaNome, vm => vm.MapFrom(j => j.Municipio.UnidadeFederativa.UF))
                  .ForMember(x => x.PaisNome, vw => vw.MapFrom(y => y.Pais.Nome))
                  .ForMember(x => x.UnidadeFederativaEnderecoID, vw => vw.MapFrom(y => y.Municipio.UnidadeFederativaID));
            CreateMap<Endereco, VisualizarEnderecoViewModel>()
                .ForMember(p => p.MunicipioNome, o =>
                {
                    o.Condition(x => x.Municipio != null);
                    o.MapFrom(x => x.Municipio.Nome);
                })
                .ForMember(p => p.UnidadeFederativaNome, o =>
                {
                    o.Condition(x => x.Municipio != null);
                    o.MapFrom(x => x.Municipio.UnidadeFederativa.UF);
                })
                .ForMember(p => p.UnidadeFederativaID, o =>
                {
                    o.Condition(x => x.Municipio != null);
                    o.MapFrom(x => x.Municipio.UnidadeFederativaID);
                })
                .ForMember(p => p.PaisNome, o =>
                {
                    o.Condition(x => x.Pais != null);
                    o.MapFrom(x => x.Pais.Nome);
                });

            CreateMap<Curso, CursoViewModel>();
            CreateMap<CursoViewModel, Curso>();
            CreateMap<PesquisaCursoViewModel, Curso>();
            CreateMap<InstituicaoCurso, CursoViewModel>()
                 .ForMember(x => x.Nome, y => y.MapFrom(h => h.Curso.Nome))
                 .ForMember(x => x.CursoID, y => y.MapFrom(h => h.CursoID));
            CreateMap<CursoViewModel, InstituicaoCurso>()
                 .ForMember(x => x.Curso, y => y.MapFrom(h => new Curso { CursoID = h.CursoID, Nome = h.Nome }));
            CreateMap<InstituicaoCurso, InstituicaoCursoViewModel>();
            CreateMap<InstituicaoCursoViewModel, InstituicaoCurso>();
            CreateMap<PesquisaInstituicaoCampusViewModel, InstituicaoCampus>()
                .ForMember(t => t.Instituicao, vm =>
                {
                    vm.Condition(x => !string.IsNullOrWhiteSpace(x.Cnpj));
                    vm.MapFrom(x => new PessoaJuridica { CpfCnpj = x.Cnpj });
                });
            CreateMap<InstituicaoCampus, InstituicaoCampusViewModel>()
                .ForMember(t => t.NomeInstituicao, vm => vm.MapFrom(x => x.Instituicao.Nome))
                .ForMember(t => t.Cnpj, vm => vm.MapFrom(x => x.Instituicao.CpfCnpj))
                .ForMember(t => t.EmailInstituicao, vm => vm.MapFrom(x => x.Instituicao.Email))
                .ForMember(t => t.UnidadeFederativaID, vm =>
                {
                    vm.PreCondition(x => x.Municipio != null);
                    vm.MapFrom(x => x.Municipio.UnidadeFederativaID);
                })
                .ForMember(t => t.Enderecos, vm => vm.MapFrom(x => x.Enderecos.Where(e => e.SituacaoValorID == ESituacaoEndereco.ATIVO).Select(Mapper.Map<EnderecoViewModel>)))
                .ForMember(t => t.Telefones, vm => vm.MapFrom(x => x.Telefones.Where(t => t.SituacaoValorID == ESituacaoTelefone.ATIVO).Select(Mapper.Map<TelefoneViewModel>)))
                .ForMember(t => t.Cursos, vm => vm.MapFrom(x => x.CursosCampus.Where(e => e.SituacaoValorID == ESituacao.ATIVO).Select(Mapper.Map<CursoViewModel>)));
            CreateMap<InstituicaoCampusViewModel, InstituicaoCampus>()
                .ForMember(t => t.Nome, vm => vm.MapFrom(x => x.Nome))
                .ForMember(t => t.Instituicao, vm => vm.MapFrom(x => new PessoaJuridica
                {
                    CpfCnpj = x.Cnpj,
                    Nome = x.NomeInstituicao,
                    Email = x.EmailInstituicao
                }));
            CreateMap<PesquisaRestricaoViewModel, Pessoa>();
            CreateMap<PesquisaRestricaoViewModel, Restricao>()
                .ForMember(t => t.Pessoa, vm => vm.MapFrom(x => Mapper.Map<Pessoa>(x)));
            CreateMap<RestricaoViewModel, Restricao>()
                .ForMember(t => t.Tipos, vm =>
                {
                    vm.PreCondition(x => x.TiposSelecionados.Any());
                    vm.MapFrom(x => x.TiposSelecionados.Select(v=> new Valor {ValorID = v}));
                });
            CreateMap<Restricao, RestricaoViewModel>()
                .ForMember(t => t.TiposSelecionados, vm =>
                {
                    vm.PreCondition(x => x.Tipos.Any());
                    vm.MapFrom(x => x.Tipos.Select(v =>  v.ValorID));
                });
            CreateMap<Restricao, VisualizarRestricaoViewModel>();
            CreateMap<Restricao, ResultadoPesquisaRestricaoViewModel>();
            CreateMap<PesquisaConvenioViewModel, Pessoa>();
            CreateMap<PesquisaConvenioViewModel, Convenio>()
                .ForMember(t => t.Pessoa, vm => vm.MapFrom(x => Mapper.Map<Pessoa>(x)));
            CreateMap<ConvenioViewModel, Convenio>()
                .ForMember(t => t.ValorReferenciaContrato, vm =>
                {
                    vm.PreCondition(x => x.ValorReferenciaContrato != null && x.ValorReferenciaContrato > 0);
                    vm.MapFrom(x => x.ValorReferenciaContrato);
                });
            CreateMap<Convenio, ConvenioViewModel>();
            CreateMap<Pessoa, ViewModel.Cadastro.Componentes.PessoaSimplificadaViewModel>()
                .ForMember(t => t.EnderecoViewModel, vm =>
                {
                    vm.PreCondition(x => x.PossuiEnderecoCorrespondenciaAtivo());
                    vm.MapFrom(x => Mapper.Map<EnderecoViewModel>(x.EnderecosValidos.First(e => e.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA)));
                });
            CreateMap<ViewModel.Cadastro.Componentes.PessoaSimplificadaViewModel, PessoaFisica>()
                .ForMember(t => t.Enderecos, vm =>
                {
                    vm.PreCondition(x => x.EnderecoViewModel != null);
                    vm.MapFrom(x => new List<Endereco> { Mapper.Map<Endereco>(x.EnderecoViewModel) });
                });

            CreateMap<ViewModel.Cadastro.Componentes.PessoaSimplificadaViewModel, PessoaJuridica>()
                .ForMember(t => t.RazaoSocial, vw => vw.MapFrom(u => u.Nome))
                .ForMember(t => t.Enderecos, vm =>
                {
                    vm.PreCondition(x => x.EnderecoViewModel != null);
                    vm.MapFrom(x => new List<Endereco> { Mapper.Map<Endereco>(x.EnderecoViewModel) });
                });

            CreateMap<PesquisaPerguntaViewModel, Pergunta>();
            CreateMap<PerguntaViewModel, Pergunta>();
            CreateMap<Pergunta, PerguntaViewModel>();
            CreateMap<RespostaViewModel, Resposta>();
            CreateMap<Resposta, RespostaViewModel>();
            CreateMap<PesquisaEnqueteViewModel, Enquete>();
            CreateMap<EnqueteViewModel, Enquete>();
            CreateMap<Enquete, EnqueteViewModel>()
                .ForMember(t => t.Perguntas, vm => vm.MapFrom(x => new List<Pergunta> { new Pergunta { PerguntaID = x.PerguntaID, Descricao = x.Pergunta.Descricao } }));
            CreateMap<Enquete, VisualizarEnqueteViewModel>();
            CreateMap<CadastrarParAvaliacaoViewModel, AvaliacaoPessoa>();
            CreateMap<AvaliacaoPessoa, CadastrarParAvaliacaoViewModel>();
            CreateMap<ConsultaAvaliacaoViewModel, Avaliacao>();
            CreateMap<AvaliacaoViewModel, Avaliacao>();
            CreateMap<Avaliacao, AvaliacaoViewModel>();
            CreateMap<AvaliarViewModel, AvaliacaoPessoa>()
                  .ForMember(t => t.RespostasPares, vm =>
                  {
                      vm.Condition(x => x.AvaliacaoRespostas != null);
                      vm.MapFrom(x => x.AvaliacaoRespostas);
                  });
            CreateMap<AvaliacaoPessoa, AvaliarViewModel>()
                  .ForMember(t => t.AvaliacaoPessoaID, vm => vm.MapFrom(x => x.AvaliacaoPessoaID))
                  .ForMember(t => t.AvaliacaoPessoa, vm => vm.MapFrom(x => x))
                  .ForMember(t => t.AvaliacaoRespostas, vm =>
                  {
                      vm.Condition(x => x.RespostasPares != null);
                      vm.MapFrom(x => x.RespostasPares);
                  });

            CreateMap<AvaliacaoPessoa, AvaliacaoPessoaViewModel>()
                .ForMember(t => t.Avaliado, vm => vm.MapFrom(x => x.Avaliado.Nome))
                .ForMember(t => t.Avaliador, vm => vm.MapFrom(x => x.Avaliador.Nome));

            CreateMap<Avaliacao, ResultadoConsultaAvaliacaoViewModel>()
                .ForMember(t => t.PodeCancelar, vm => vm.MapFrom(x => x.PodeCancelar()));


            CreateMap<CurriculoViewModel, Curriculo>()
                  .ForMember(t => t.CursosCurriculo, vm => vm.MapFrom(x => x.CursosCurriculo))
                  .ForMember(t => t.UrlsCurriculo, vm => vm.MapFrom(x => x.UrlsCurriculo))
                  .ForMember(t => t.IdiomasCurriculo, vm => vm.MapFrom(x => x.IdiomasCurriculo))
                  .ForMember(t => t.Enderecos, vm => vm.MapFrom(x => x.EnderecoIDSelecionados.Select(enderecoID => new Endereco() { EnderecoID = enderecoID })))
                  .ForMember(t => t.Telefones, vm => vm.MapFrom(x => x.TelefoneIDSelecionados.Select(telefoneID => new Telefone() { TelefoneID = telefoneID })));
            CreateMap<ConsultaConvenioCorreiosViewModel, ConvenioCorreios>();
            CreateMap<ConvenioCorreiosViewModel, ConvenioCorreios>();
            CreateMap<ConvenioCorreios, ConvenioCorreiosViewModel>();
            CreateMap<Curriculo, CurriculoViewModel>()
                  .ForMember(t => t.CursosCurriculo, vm => vm.MapFrom(x => x.CursosCurriculo.Where(cc => cc.SituacaoValorID == ESituacaoCursoCurriculo.ATIVO)))
                  .ForMember(t => t.UrlsCurriculo, vm => vm.MapFrom(x => x.UrlsCurriculo.Where(uc => uc.SituacaoValorID == ESituacaoUrlCurriculo.ATIVO)))
                  .ForMember(t => t.IdiomasCurriculo, vm => vm.MapFrom(x => x.IdiomasCurriculo.Where(ic => ic.SituacaoValorID == ESituacaoIdiomaCurriculo.ATIVO)))
                  .ForMember(t => t.EnderecoIDSelecionados, vm => vm.MapFrom(x => x.Enderecos.Select(endereco => endereco.EnderecoID)))
                  .ForMember(t => t.TelefoneIDSelecionados, vm => vm.MapFrom(x => x.Telefones.Select(telefone => telefone.TelefoneID)));
            CreateMap<ConsultaPublicaCurriculoViewModel, ConsultaPublicaCurriculo>()
                  .ForMember(t => t.QuantidadeMaximaApresentar, vm => vm.MapFrom(x => 20));
            CreateMap<Municipio, MunicipioViewModel>();

            CreateMap<Municipio, SelectListItem>()
                .ForMember(x => x.Value, m => m.MapFrom(t => t.MunicipioID))
                .ForMember(x => x.Text, m => m.MapFrom(t => t.Descricao));

            CreateMap<MunicipioViewModel, Municipio>();
            CreateMap<UnidadeFederativa, UnidadeFederativaViewModel>();
            CreateMap<NoticiaViewModel, Noticia>()
                .ForMember(p => p.Anexo, o => o.MapFrom(vm => Mapper.Map<Anexo>(vm.Anexo)));
            CreateMap<Noticia, NoticiaViewModel>()
                .ForMember(p => p.NomeUsuarioCadastro, o =>
                {
                    o.PreCondition(x => x.UsuarioCadastro != null);
                    o.MapFrom(x => x.UsuarioCadastro.PessoaFisica.Nome.ToUpper());
                })
                .ForMember(p => p.NomeUsuarioAtivacao, o =>
                {
                    o.PreCondition(x => x.UsuarioAtivacao != null);
                    o.MapFrom(x => x.UsuarioAtivacao.PessoaFisica.Nome.ToUpper());
                })
                .ForMember(p => p.NomeUsuarioAtualizacao, o =>
                {
                    o.PreCondition(x => x.UsuarioAtualizacao != null);
                    o.MapFrom(x => x.UsuarioAtualizacao.PessoaFisica.Nome.ToUpper());
                })
                .ForMember(t => t.TotalLeitura, vm => vm.MapFrom(x => x.Leituras.Count));
            CreateMap<Pessoa, ConsultaContaBancariaViewModel>()
                .ForMember(x => x.ContasBancarias, y => y.MapFrom(z => z.ContasBancariasAtivas))
                .ForMember(x => x.ChavesPix, y => y.MapFrom(z => z.ChavesPixAtivas));
            CreateMap<PessoaLogEmailViewModel, PessoaLogEmail>();
            CreateMap<PessoaLogEmail, PessoaLogEmailViewModel>();
            CreateMap<Noticia, AtivarNoticiaViewModel>();
            CreateMap<Noticia, ApresentacaoNoticiaViewModel>();
            CreateMap<CoordenadaGeografica, CoordenadaViewModel>()
                .ForMember(t => t.LatitudeGrau, vm => vm.MapFrom(x => Math.Abs(x.LatitudeGrau)))
                .ForMember(t => t.LatitudeMinuto, vm => vm.MapFrom(x => Math.Abs(x.LatitudeMinuto)))
                .ForMember(t => t.LatitudeSegundo, vm => vm.MapFrom(x => Math.Abs(x.LatitudeSegundo)))
                .ForMember(t => t.LongitudeGrau, vm => vm.MapFrom(x => Math.Abs(x.LongitudeGrau)))
                .ForMember(t => t.LongitudeMinuto, vm => vm.MapFrom(x => Math.Abs(x.LongitudeMinuto)))
                .ForMember(t => t.LongitudeSegundo, vm => vm.MapFrom(x => Math.Abs(x.LongitudeSegundo)));
            CreateMap<MensagemPadrao, MensagemPadraoViewModel>();
            CreateMap<Pessoa, ResultadoConsultaPessoaSimplificadaViewModel>()
                //.ForMember(x => x.PodeSerEditadoPessoaSimplificada,
                //    y => y.MapFrom(z => z.EmailPodeSerEditadoPessoaSimplificada()))
                .ForMember(x => x.PossuiUsuario, y => y.MapFrom(z => z.PossuiUsuarioCadastrado()))
                .ForMember(x => x.TipoPessoaValorID, y => y.MapFrom(z => z.ObterTipoPessoa()));
            //.ForMember(x => x.UsuarioCadastro, y => y.MapFrom(z => z.UsuarioCadastro.Nome))
            //.ForMember(x => x.UsuarioAtualizacao, y =>
            //{
            //    y.Condition(z => z.UsuarioAtualizacao != null);
            //    y.MapFrom(z => z.UsuarioAtualizacao.Nome);
            //});
            CreateMap<Pessoa, ViewModel.Cadastro.Pessoa.Simplificada.PessoaSimplificadaViewModel>()
                .ForMember(x => x.Enderecos, y => y.MapFrom(z => Mapper.Map<List<EnderecoViewModel>>(z.EnderecosValidos)))
                .ForMember(x => x.Telefones, y => y.MapFrom(z => Mapper.Map<List<TelefoneViewModel>>(z.TelefonesValidos)));
            CreateMap<ViewModel.Cadastro.Pessoa.Simplificada.PessoaSimplificadaViewModel, Pessoa>()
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
            CreateMap<MensagemValidacao, VisualizarMensagemValidacaoViewModel>();
            CreateMap<OrgaoJulgadorViewModel, OrgaoJulgador>();
            CreateMap<OrgaoJulgador, VisualizarOrgaoJulgadorViewModel>()
                .ForMember(x => x.NomeUsuarioCadastro, y => y.MapFrom(z => z.UsuarioCadastro.Nome))
                .ForMember(x => x.NomeUsuarioAtualizacao, y =>
                {
                    y.Condition(z => z.UsuarioAtualizacaoID.HasValue);
                    y.MapFrom(z => z.UsuarioAtualizacao.Nome);
                });
            CreateMap<Solicitacao, VisualizarSolicitacaoPessoaViewModel>()
                .ForMember(x => x.DescricaoServico, y => y.MapFrom(z => z.Servico != null ? z.Servico.Descricao : string.Empty))
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.Protocolo != null ? z.Protocolo.ProtocoloFormatado : string.Empty))
                .ForMember(x => x.Situacaoes, y => y.MapFrom(z => $"<ul>{string.Join(string.Empty, z.Situacoes.OrderByDescending(x => x.DataCadastro).AsEnumerable().Select(x => $"<li>{x.SituacaoValorID.Descricao()} - {x.DataCadastro.ToShortDateString()}</li>"))}</ul>"));
            CreateMap<Processo, VisualizarProcessoAtendimentoPessoaViewModel>()
                .ForMember(x => x.DescricaoServico, y => y.MapFrom(z => z.Solicitacao != null && z.Solicitacao.Servico != null ? z.Solicitacao.Servico.Descricao : string.Empty))
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.Solicitacao != null && z.Solicitacao.Protocolo != null ? z.Solicitacao.Protocolo.ProtocoloFormatado : string.Empty));


            CreateMap<Cartorio, VisualizarCartorioViewModel>()
                .ForMember(x => x.UsuarioCadastro, y => y.MapFrom(z => z.UsuarioCadastro.Nome))
                .ForMember(x => x.UsuarioAtualizacao, y =>
                {
                    y.Condition(z => z.UsuarioAtualizacaoID.HasValue);
                    y.MapFrom(z => z.UsuarioAtualizacao.Nome);
                });
            CreateMap<Cartorio, CartorioViewModel>();
            CreateMap<CartorioViewModel, Cartorio>();
            CreateMap<Telefone, VisualizarTelefoneViewModel>();

            CreateMap<CalendarioPerfil, VisualizarCalendarioPerfilViewModel>()
                .ForMember(x => x.Controle, y =>
                {
                    y.PreCondition(z => z.Metodo != null);
                    y.MapFrom(z => z.Metodo.Controle);
                })
                .ForMember(x => x.Acao, y =>
                {
                    y.PreCondition(z => z.Metodo != null);
                    y.MapFrom(z => z.Metodo.Acao);
                });
            CreateMap<Calendario, VisualizarCalendarioViewModel>()
                .ForMember(t => t.PodeCancelar, vm => vm.MapFrom(x => x.PodeEditarOuCancelar()))
                .ForMember(t => t.PodeEditar, vm => vm.MapFrom(x => x.PodeEditarOuCancelar()));
            CreateMap<CalendarioPerfilViewModel, CalendarioPerfil>()
                .ForMember(x => x.Metodo, t => t.Ignore())
                .ForMember(x=>x.Perfil,t=>t.Ignore());
            CreateMap<CalendarioPerfil, CalendarioPerfilViewModel>()
                .ForMember(x => x.Metodo, t => t.MapFrom(e => e.Metodo.ControleComNomeApresentacao()))
                .ForMember(x => x.Perfil, t => t.MapFrom(e=>e.Perfil.Nome));
            CreateMap<Calendario, ResultadoConsultaCalendarioViewModel>()
                .ForMember(t => t.PodeEditar, vm => vm.MapFrom(x => x.PodeEditarOuCancelar()));
            CreateMap<Calendario, CalendarioViewModel>()
                .ForMember(x => x.PerfisAtivos, y =>
               
                    y.MapFrom(z => Mapper.Map<List<CalendarioPerfilViewModel>>(z.ObterPerfisAtivos())));
               
            CreateMap<CalendarioViewModel, Calendario>()
                .ForMember(x => x.Perfis, y =>

                    y.MapFrom(z => z.PerfisAtivos));
            CreateMap<SelectListItem, Select2>()
                .ForMember(x => x.text, y =>
                {
                    y.PreCondition(z => z.Text != null);
                    y.MapFrom(z => z.Text);
                })
                .ForMember(x => x.id, y =>
                {
                    y.PreCondition(z => z.Value != null);
                    y.MapFrom(z => z.Value);
                });
            CreateMap<TituloProfissional, VisualizarTituloProfissionalViewModel>();
        }
    }
}