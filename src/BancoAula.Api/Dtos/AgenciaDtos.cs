using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

public record CriarAgenciaDto(
    [Required(ErrorMessage = "Nome é obrigatório.")] string Nome,
    [Required(ErrorMessage = "Cidade é obrigatória.")] string Cidade
);

public record AtualizarAgenciaDto(
    [Required(ErrorMessage = "Nome é obrigatório.")] string Nome,
    [Required(ErrorMessage = "Cidade é obrigatória.")] string Cidade
);

public record AgenciaResponseDto(int Id, string Nome, string Cidade);