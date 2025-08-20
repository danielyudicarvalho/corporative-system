using System.Collections.Generic;
using System.Linq;
using Commons.Util;

namespace Application.ViewModel.Google
{
    public class RetornoMaps
    {
        public List<Result> results { get; set; }
        public string status { get; set; }
    }

    public class AddressComponent
    {
        public string long_name { get; set; }
        public string short_name { get; set; }
        public List<string> types { get; set; }
    }

    public class Location
    {
        public decimal lat { get; set; }
        public decimal lng { get; set; }
    }

    public class Northeast
    {
        public double lat { get; set; }
        public double lng { get; set; }
    }

    public class Southwest
    {
        public double lat { get; set; }
        public double lng { get; set; }
    }

    public class Viewport
    {
        public Northeast northeast { get; set; }
        public Southwest southwest { get; set; }
    }

    public class Geometry
    {
        public Location location { get; set; }
        public string location_type { get; set; }
        public Viewport viewport { get; set; }
    }

    public class Result
    {
        public List<AddressComponent> address_components { get; set; }
        public string formatted_address { get; set; }
        public Geometry geometry { get; set; }
        public string place_id { get; set; }
        public List<string> types { get; set; }


        public string ObterLogradouro()
        {
            if (address_components == null || !address_components.Any()) return null;

            return address_components.FirstOrDefault(x => x.types.Contains("route"))?.long_name;
        }

        public string ObterNumero()
        {
            if (address_components == null || !address_components.Any()) return null;

            return address_components.FirstOrDefault(x => x.types.Contains("street_number"))?.long_name;
        }

        public string ObterBairro()
        {
            if (address_components == null || !address_components.Any()) return null;

            return address_components.FirstOrDefault(x => x.types.Contains("political") && x.types.Contains("sublocality") && x.types.Contains("sublocality_level_1"))?.long_name;
        }

        public string ObterMunicipio()
        {
            if (address_components == null || !address_components.Any()) return null;

            return address_components.FirstOrDefault(x =>  x.types.Contains("locality")&&  x.types.Contains("political"))?.long_name;

        }

        public string ObterUF()
        {
            if (address_components == null || !address_components.Any()) return null;

            return address_components.FirstOrDefault(x => x.types.Contains("administrative_area_level_1") && x.types.Contains("political"))?.short_name;
        }

        public string ObterCep()
        {
            if (address_components == null || !address_components.Any()) return null;

            return address_components.FirstOrDefault(x => x.types.Contains("postal_code") && !x.types.Contains("postal_code_prefix"))?.short_name?.RemoveMascara();
        }

    }

}
