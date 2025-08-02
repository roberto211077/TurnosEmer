using AutoMapper;
using TurnosEmer.Models;

namespace TurnosEmer.Servicios
{
    public class AutoMapperProfiles: Profile
    {

        public AutoMapperProfiles()
        {
            CreateMap<TurnoActualizacionViewModel, Turno>().ReverseMap();
        }
    }
}
