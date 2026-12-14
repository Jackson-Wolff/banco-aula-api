namespace BancoAula.Api.Models.Entities;

public class Agencia
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;

    public ICollection<Conta> Contas { get; set; } = new List<Conta>();
}