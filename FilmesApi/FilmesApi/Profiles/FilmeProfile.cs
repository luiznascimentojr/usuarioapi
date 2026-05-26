using AutoMapper;
using FilmesApi.Data.Dtos;
using FilmesApi.Models;

namespace FilmesApi.Profiles;

public class FilmeProfile : Profile
{
    public FilmeProfile()
    {

        CreateMap<CreateFilmeDTO, Filme>();//mapeia o objeto dto com a classe filme
        CreateMap<UpdateFilmeDto, Filme>();//mapeia o objeto dto com a classe filme
        CreateMap<Filme, UpdateFilmeDto>();
        CreateMap<Filme, ReadFilmeDto >();
    }
}
