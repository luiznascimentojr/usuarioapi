
using AutoMapper;
using FilmesApi.Data;
using FilmesApi.Data.Dtos;
using FilmesApi.Models;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace FilmesApi.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento de filmes.
/// </summary>
[ApiController]
[Route("[controller]")]
public class FilmeController : ControllerBase
{
    private FilmeContext _context;
    private IMapper _mapper;

    /// <summary>
    /// Construtor do controller de filmes.
    /// </summary>
    /// <param name="context">Contexto do banco de dados.</param>
    /// <param name="mapper">Serviço de mapeamento AutoMapper.</param>
    public FilmeController(FilmeContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    /// <summary>
    /// Adiciona um novo filme.
    /// </summary>
    /// <param name="filmeDto">Dados do filme a ser cadastrado.</param>
    /// <returns>Retorna o filme criado.</returns>
    /// <response code="201">Filme criado com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public IActionResult AdicionarFilme([FromBody] CreateFilmeDTO filmeDto)
    {
        // Mapeia o DTO para a entidade Filme
        Filme filme = _mapper.Map<Filme>(filmeDto);

        // Adiciona o filme ao banco de dados
        _context.Filme.Add(filme);

        // Salva as alterações
        _context.SaveChanges();

        // Retorna o objeto criado juntamente com a rota para consulta
        return CreatedAtAction(nameof(RecuperaFilmePorId), new { id = filme.Id }, filme);
    }

    /// <summary>
    /// Recupera uma lista de filmes com paginação.
    /// </summary>
    /// <param name="skip">Quantidade de registros a serem ignorados.</param>
    /// <param name="take">Quantidade de registros a serem retornados.</param>
    /// <returns>Lista de filmes cadastrados.</returns>
    /// <response code="200">Lista retornada com sucesso.</response>
    [HttpGet]
    public IEnumerable<ReadFilmeDto> RecuperaFilmes(
        [FromQuery] int skip = 0,
        [FromQuery] int take = 10)
    {
        return _mapper.Map<List<ReadFilmeDto>>(
            _context.Filme.Skip(skip).Take(take)
        );
    }

    /// <summary>
    /// Recupera um filme pelo ID.
    /// </summary>
    /// <param name="id">ID do filme.</param>
    /// <returns>Filme encontrado.</returns>
    /// <response code="200">Filme encontrado com sucesso.</response>
    /// <response code="404">Filme não encontrado.</response>
    [HttpGet("{id}")]
    public IActionResult RecuperaFilmePorId(int id)
    {
        // Busca o filme pelo ID
        var filme = _context.Filme.FirstOrDefault(filme => filme.Id == id);

        // Verifica se o filme existe
        if (filme == null)
            return NotFound();

        // Mapeia a entidade para DTO
        var filmeDto = _mapper.Map<ReadFilmeDto>(filme);

        return Ok(filmeDto);
    }

    /// <summary>
    /// Atualiza completamente um filme.
    /// </summary>
    /// <param name="id">ID do filme.</param>
    /// <param name="filmeDto">Dados atualizados do filme.</param>
    /// <returns>Sem conteúdo.</returns>
    /// <response code="204">Filme atualizado com sucesso.</response>
    /// <response code="404">Filme não encontrado.</response>
    /// <response code="400">Dados inválidos.</response>
    [HttpPut("{id}")]
    public IActionResult AtualizarFilme(int id, [FromBody] UpdateFilmeDto filmeDto)
    {
        // Busca o filme no banco
        var filme = _context.Filme.FirstOrDefault(filme => filme.Id == id);

        // Verifica se o filme existe
        if (filme == null)
            return NotFound();

        // Atualiza os dados da entidade
        _mapper.Map(filmeDto, filme);

        // Salva as alterações
        _context.SaveChanges();

        return NoContent();
    }

    /// <summary>
    /// Atualiza parcialmente um filme.
    /// </summary>
    /// <param name="id">ID do filme.</param>
    /// <param name="patch">Objeto JsonPatch com as alterações.</param>
    /// <returns>Sem conteúdo.</returns>
    /// <response code="204">Filme atualizado parcialmente com sucesso.</response>
    /// <response code="400">Alterações inválidas.</response>
    /// <response code="404">Filme não encontrado.</response>
    [HttpPatch("{id}")]
    public IActionResult AtualizarFilmeParcial(
        int id,
        JsonPatchDocument<UpdateFilmeDto> patch)
    {
        // Busca o filme pelo ID
        var filme = _context.Filme.FirstOrDefault(filme => filme.Id == id);

        // Verifica se o filme existe
        if (filme == null)
            return NotFound();

        // Cria um DTO para atualização parcial
        var filmeParaAtualizar = _mapper.Map<UpdateFilmeDto>(filme);

        // Aplica o patch no DTO
        patch.ApplyTo(filmeParaAtualizar, ModelState);

        // Valida o modelo após aplicar o patch
        if (!TryValidateModel(filmeParaAtualizar))
        {
            return ValidationProblem(ModelState);
        }

        // Atualiza a entidade original
        _mapper.Map(filmeParaAtualizar, filme);

        // Salva as alterações
        _context.SaveChanges();

        return NoContent();
    }

    /// <summary>
    /// Remove um filme pelo ID.
    /// </summary>
    /// <param name="id">ID do filme.</param>
    /// <returns>Sem conteúdo.</returns>
    /// <response code="204">Filme removido com sucesso.</response>
    /// <response code="404">Filme não encontrado.</response>
    [HttpDelete("{id}")]
    public IActionResult DeletaFilme(int id)
    {
        // Busca o filme pelo ID
        var filme = _context.Filme.FirstOrDefault(filme => filme.Id == id);

        // Verifica se o filme existe
        if (filme == null)
            return NotFound();

        // Remove o filme do banco
        _context.Remove(filme);

        // Salva as alterações
        _context.SaveChanges();

        return NoContent();
    }
}

