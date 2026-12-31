using System.ComponentModel.DataAnnotations;

namespace apicsharp.DTOs;

/// <summary>Recusa valores com mais casas decimais do que o permitido (10.100 conta como 10.1).</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public class CasasDecimaisAttribute : ValidationAttribute
{
    private readonly int _maximo;

    public CasasDecimaisAttribute(int maximo)
        : base($"O campo {{0}} deve ter no máximo {maximo} casas decimais.")
    {
        _maximo = maximo;
    }

    public override bool IsValid(object? value) =>
        value is not decimal valor || decimal.Round(valor, _maximo) == valor;
}
