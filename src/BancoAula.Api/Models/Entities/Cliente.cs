namespace BancoAula.Api.Models.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;

    public ICollection<Conta> Contas { get; set; } = new List<Conta>();
    public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();
}