namespace AssistenciaTecnica.Domain.Models.Servicos;

public sealed class DiagnosticoAvancado : Servico
{
    public decimal Horas { get; }
    public decimal TaxaHora { get; }

    internal DiagnosticoAvancado(int id, decimal horas, decimal taxaHora)
        : base(id, "Diagnóstico avançado", 0)
    {
        Horas = Validacao.NaoNegativo(horas, "Horas de bancada");
        TaxaHora = Validacao.NaoNegativo(taxaHora, "Taxa por hora");
    }

    public override decimal CalcularValor()
    {
        return Validacao.Moeda(Horas * TaxaHora);
    }
}
