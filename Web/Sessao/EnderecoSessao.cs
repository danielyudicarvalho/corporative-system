using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Application.ViewModel.Cadastro.Componentes.Endereco;
using AutoMapper;
using Commons.Util;
using Domain.Logic.ConstantTypes.Cadastro;

namespace MVC.Sessao
{
    public class EnderecoSessao : IDisposable
    {
        /// <summary>
        /// 
        /// </summary>
        public static EnderecoSessao Sessao
        {
            get
            {
                if (HttpContext.Current.Session["EnderecoSessao"] == null)
                {
                    HttpContext.Current.Session["EnderecoSessao"] = new EnderecoSessao();
                }
                return (EnderecoSessao)(HttpContext.Current.Session["EnderecoSessao"]);
            }
        }
        private int Id { get; set; }
        private List<EnderecoViewModel> _Enderecos;
        private List<Mensagem> _Mensagens { get; set; }
        public bool EhValido { get; set; }
        public bool PaisEhObrigatorio { get; set; }

        public EnderecoSessao()
        {
            EhValido = true;
            Id = 1;
            _Enderecos = new List<EnderecoViewModel>();
            _Mensagens = new List<Mensagem>();
        }

        /// <summary>
        /// 
        /// </summary>
        public List<EnderecoViewModel> Enderecos
        {
            get { return _Enderecos ?? new List<EnderecoViewModel>(); }
        }
        public List<Mensagem> ObterMensagens => _Mensagens;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="endereco"></param>
        public void InserirEndereco(EnderecoViewModel endereco, bool paisEhObrigatorio = true)
        {
            PaisEhObrigatorio = paisEhObrigatorio;
            EhValido = true;
            _Mensagens = new List<Mensagem>();
            EstadoValido(endereco);
            if (EhValido)
            {
                if (!endereco.EnderecoID.HasValue)
                {
                    endereco.EnderecoID = Id;
                    Id++;
                }
                _Enderecos.Add(endereco);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="endereco"></param>
        public void EditarEndereco(EnderecoViewModel endereco, bool paisEhObrigatorio = true)
        {
            PaisEhObrigatorio = paisEhObrigatorio;
            EhValido = true;
            _Mensagens = new List<Mensagem>();
            EstadoValido(endereco);
            if (EhValido)
            {
                EnderecoViewModel _endereco = Enderecos.Where(artra => artra.EnderecoID == endereco.EnderecoID).Single();
                endereco.RegistroBanco = _endereco.RegistroBanco;
                ExcluirEndereco(_endereco);
                _endereco = Mapper.Map<EnderecoViewModel>(endereco);
                _Enderecos.Add(_endereco);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="endereco"></param>
        public void ExcluirEndereco(EnderecoViewModel endereco)
        {
            EnderecoViewModel _endereco = Enderecos.Where(artra => artra.EnderecoID == endereco.EnderecoID).SingleOrDefault();
            if (_endereco != null)
                _Enderecos.Remove(_endereco);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="endereco"></param>
        public void EstadoValido(EnderecoViewModel endereco)
        {
            if (PaisEhObrigatorio && !endereco.PaisID.HasValue)
            {
                EhValido = false;
                _Mensagens.Add(new Mensagem("Obrigatório informar o País!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
            }

            if (endereco.PaisID.HasValue && EPais.Brasil != (EPais)endereco.PaisID.Value)
            {
                if (string.IsNullOrWhiteSpace(endereco.MunicipioNome))
                {
                    EhValido = false;
                    _Mensagens.Add(new Mensagem("Obrigatório informar a Município!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                }
                if (string.IsNullOrWhiteSpace(endereco.UnidadeFederativaNome))
                {
                    EhValido = false;
                    _Mensagens.Add(new Mensagem("Obrigatório informar o Estado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                }
            }
            else if (endereco.PaisID.HasValue && EPais.Brasil == (EPais)endereco.PaisID.Value)
            {
                if (string.IsNullOrWhiteSpace(endereco.Cep))
                {
                    EhValido = false;
                    _Mensagens.Add(new Mensagem("Obrigatório informar o Cep!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                }

                if (!endereco.UnidadeFederativaEnderecoID.HasValue)
                {
                    EhValido = false;
                    _Mensagens.Add(new Mensagem("Obrigatório informar o Estado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                }

                if (!endereco.MunicipioEnderecoID.HasValue)
                {
                    EhValido = false;
                    _Mensagens.Add(new Mensagem("Obrigatório informar o Município!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                }
            }

            if (string.IsNullOrWhiteSpace(endereco.Logradouro))
            {
                EhValido = false;
                _Mensagens.Add(new Mensagem("Obrigatório informar o Logradouro!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
            }

            if (string.IsNullOrWhiteSpace(endereco.Numero))
            {
                EhValido = false;
                _Mensagens.Add(new Mensagem("Obrigatório informar o Número!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
            }

            if (string.IsNullOrWhiteSpace(endereco.Bairro))
            {
                EhValido = false;
                _Mensagens.Add(new Mensagem("Obrigatório informar o Bairro!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
            }
            if (endereco.CoordenadaGeografica != null)
            {
                if (!endereco.CoordenadaGeografica.TipoPosicaoGeograficaLatitudeValorID.HasValue && (endereco.CoordenadaGeografica.LatitudeGrau.HasValue || endereco.CoordenadaGeografica.LatitudeMinuto.HasValue || (endereco.CoordenadaGeografica.LatitudeSegundo.HasValue && endereco.CoordenadaGeografica.LatitudeSegundo > 0)))
                {
                    _Mensagens.Add(new Mensagem("Obrigatório informar a Posição Geográfica da Latitude!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                    EhValido = false;
                }
                if ((!endereco.CoordenadaGeografica.LatitudeGrau.HasValue || !endereco.CoordenadaGeografica.LatitudeMinuto.HasValue || !endereco.CoordenadaGeografica.LatitudeSegundo.HasValue) && endereco.CoordenadaGeografica.TipoPosicaoGeograficaLatitudeValorID.HasValue)
                {
                    _Mensagens.Add(new Mensagem("Obrigatório informar a LatitudeGrau, LatitudeMinuto e LatitudeSegundo da Latitude!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                    EhValido = false;
                }
                if (endereco.CoordenadaGeografica.LatitudeSegundo.HasValue && endereco.CoordenadaGeografica.LatitudeSegundo.Value > 59)
                {
                    _Mensagens.Add(new Mensagem("Latitude Segundo não pode ser maior que 59 segundos!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                    EhValido = false;
                }
                if (!endereco.CoordenadaGeografica.TipoPosicaoGeograficaLongitudeValorID.HasValue && (endereco.CoordenadaGeografica.LongitudeGrau.HasValue || endereco.CoordenadaGeografica.LongitudeMinuto.HasValue || (endereco.CoordenadaGeografica.LongitudeSegundo.HasValue && endereco.CoordenadaGeografica.LongitudeSegundo > 0)))
                {
                    _Mensagens.Add(new Mensagem("Obrigatório informar a Posição Geográfica da Longitude!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                    EhValido = false;
                }
                if ((!endereco.CoordenadaGeografica.LongitudeGrau.HasValue || !endereco.CoordenadaGeografica.LongitudeMinuto.HasValue || !endereco.CoordenadaGeografica.LongitudeSegundo.HasValue) && endereco.CoordenadaGeografica.TipoPosicaoGeograficaLongitudeValorID.HasValue)
                {
                    _Mensagens.Add(new Mensagem("Obrigatório informar a LongitudeGrau, LongitudeMinuto e LongitudeSegundo da Longitude!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                    EhValido = false;
                }
                if (endereco.CoordenadaGeografica.LongitudeSegundo.HasValue && endereco.CoordenadaGeografica.LongitudeSegundo.Value > 59)
                {
                    _Mensagens.Add(new Mensagem("Longitude Segundo não pode ser maior que 59 segundos!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                    EhValido = false;
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing"></param>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                HttpContext.Current.Session.Remove("EnderecoSessao");
            }
        }
    }
}