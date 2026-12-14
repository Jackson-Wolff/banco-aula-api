using System.ComponentModel.DataAnnotations;

namespace BancoAula.Api.Dtos;

public record CriarClienteDto(
    [Required(ErrorMessage = "Nome é obrigatório.")] string Nome,
    [Required(ErrorMessage = "CPF é obrigatório.")] string Cpf,
    [Required(ErrorMessage = "E-mail é obrigatório.")][EmailAddress(ErrorMessage = "Formato de e-mail inválido.")] string Email,
    [Required(ErrorMessage = "Cidade é obrigatória.")] string Cidade
);

public record AtualizarClienteDto(
    [Required(ErrorMessage = "Nome é obrigatório.")] string Nome,
    [Required(ErrorMessage = "E-mail é obrigatório.")][EmailAddress(ErrorMessage = "Formato de e-mail inválido.")] string Email,
    [Required(ErrorMessage = "Cidade é obrigatória.")] string Cidade
);

public record ClienteResponseDto(int Id, string Nome, string Cpf, string Email, string Cidade);