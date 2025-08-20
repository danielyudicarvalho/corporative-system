namespace Api.Controllers
{
    using Application.Interfaces.Modules.Art;
    using AutoMapper;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art.SincronizacaoMobile;
    using Microsoft.AspNetCore.Mvc;
    using System.Collections.Generic;

    [ApiController]
    [Route("api/[controller]")]
    public class ArtController : ControllerBase
    {
        private readonly IArtJsonSincronizacaoMobileApplication _artJsonSincronizacaoMobileApp;
        private readonly IMapper _mapper;

        public ArtController(IArtJsonSincronizacaoMobileApplication artJsonSincronizacaoMobileApp, IMapper mapper)
        {
            _artJsonSincronizacaoMobileApp = artJsonSincronizacaoMobileApp;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("artssincronizacao/{sysKey}/{municipioID}/{tipoArt}/{artID}")]
        public List<ArtJsonSincronizacaoMobile> GetArtsSincronizacaoMobile(string sysKey, int municipioID, ETipoArt tipoArt, int artID)
        {
            return new List<ArtJsonSincronizacaoMobile>();
            //return _artJsonSincronizacaoMobileApp.ObterArtsSincronizacaoMobile(municipioID, tipoArt, 500, artID);
        }
    }
}