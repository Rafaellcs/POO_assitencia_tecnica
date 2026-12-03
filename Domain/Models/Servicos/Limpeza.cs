using AssistenciaTecnica.Domain.Enums;
using AssistenciaTecnica.Domain.Exceptions;

namespace AssistenciaTecnica.Domain.Models.Servicos;

public sealed class Limpeza : Servico
{
    public TipoPastaTermica Pasta { get; }
    public decimal CustoPasta { get; }
    internal Limpeza(int id, decimal maoDeObra, TipoPastaTermica pasta) : base(id, "Limpeza", maoDeObra)
    {
        Pasta = pasta;
        switch (pasta)
        {
            case TipoPastaTermica.Comum:
                CustoPasta = 10m;
                break;
            case TipoPastaTermica.Prata:
                CustoPasta = 25m;
                break;
            case TipoPastaTermica.Ceramica:
                CustoPasta = 35m;
                break;
            default:
                throw new DominioException("Tipo de pasta desconhecido.");
        }
    }

    public override decimal CalcularValor() => Validacao.Moeda(MaoDeObra + CustoPasta);
}
