using AssistenciaTecnica.Domain.Enums;
using AssistenciaTecnica.Domain.Exceptions;

namespace AssistenciaTecnica.Domain.Models.Servicos;

public sealed class ReparoHardware : Servico
{
    public string Componente { get; }
    public decimal CustoPeca { get; }
    public decimal GarantiaPercentual { get; }
    public decimal Fator { get; }

    internal ReparoHardware(int id, decimal maoDeObra, string componente, decimal custoPeca,
        decimal garantia, NivelComplexidadeSolda nivel) : base(id, "Reparo de hardware", maoDeObra)
    {
        Componente = Validacao.Texto(componente, "o componente");
        CustoPeca = Validacao.NaoNegativo(custoPeca, "Custo da peça");
        GarantiaPercentual = Validacao.Percentual(garantia);
        switch (nivel)
        {
            case NivelComplexidadeSolda.Baixa:
                Fator = 1m;
                break;
            case NivelComplexidadeSolda.Media:
                Fator = 1.5m;
                break;
            case NivelComplexidadeSolda.Alta:
                Fator = 2m;
                break;
            default:
                throw new DominioException("Nível de solda desconhecido.");
        }
    }

    public override decimal CalcularValor()
    {
        decimal maoDeObraAjustada = MaoDeObra * Fator;
        decimal garantia = CustoPeca * GarantiaPercentual / 100m;
        return Validacao.Moeda(maoDeObraAjustada + CustoPeca + garantia);
    }
}
