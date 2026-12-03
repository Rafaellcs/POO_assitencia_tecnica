using System.Text;
using AssistenciaTecnica.Domain.Enums;
using AssistenciaTecnica.Domain.Exceptions;
using AssistenciaTecnica.Domain.Models.Servicos;

namespace AssistenciaTecnica.Domain.Models;

public sealed class OrdemDeServico
{
    private readonly List<Servico> _itens = new List<Servico>();
    private int _proximoItem = 1;
    public int Numero { get; }
    public Computador Computador { get; }
    public Tecnico Tecnico { get; }
    public string DefeitoRelatado { get; }
    public DateTime Abertura { get; } = DateTime.Now;
    public DateTime? Conclusao { get; private set; }
    public StatusOS Status { get; private set; } = StatusOS.Aberta;
    public decimal DescontoPercentual { get; private set; }
    public IReadOnlyList<Servico> Itens => _itens.AsReadOnly();

    public OrdemDeServico(int numero, Computador computador, Tecnico tecnico, string defeito)
    {
        Numero = Validacao.Id(numero);
        Computador = computador ?? throw new DominioException("Selecione o equipamento.");
        if (tecnico == null || !tecnico.Ativo) throw new DominioException("Selecione um técnico ativo.");
        Tecnico = tecnico;
        DefeitoRelatado = Validacao.Texto(defeito, "o defeito desta visita");
    }

    public void IniciarAtendimento()
    {
        if (Status != StatusOS.Aberta) throw new DominioException("Apenas uma OS aberta pode ser iniciada.");
        Status = StatusOS.EmAndamento;
    }

    private void ExigirAtendimento()
    {
        if (Status != StatusOS.EmAndamento) throw new DominioException("A OS precisa estar em andamento.");
    }

    public void AdicionarFormatacao(decimal baseServico, string sistema, bool backup, decimal volumeGB)
    {
        ExigirAtendimento();
        Formatacao item = new Formatacao(_proximoItem, baseServico, sistema, backup, volumeGB);
        _itens.Add(item);
        _proximoItem++;
    }

    public void AdicionarLimpeza(decimal baseServico, TipoPastaTermica pasta)
    {
        ExigirAtendimento();
        Limpeza item = new Limpeza(_proximoItem, baseServico, pasta);
        _itens.Add(item);
        _proximoItem++;
    }

    public void AdicionarReparo(decimal baseServico, string componente, decimal custo, decimal garantia, NivelComplexidadeSolda nivel)
    {
        ExigirAtendimento();
        ReparoHardware item = new ReparoHardware(_proximoItem, baseServico, componente, custo, garantia, nivel);
        _itens.Add(item);
        _proximoItem++;
    }

    public void AdicionarDiagnostico(decimal horas, decimal taxa, bool aprovado)
    {
        ExigirAtendimento();
        DiagnosticoAvancado item = new DiagnosticoAvancado(_proximoItem, horas, taxa, aprovado);
        _itens.Add(item);
        _proximoItem++;
    }

    private Servico LocalizarItem(int id)
    {
        ExigirAtendimento();
        foreach (Servico item in _itens)
        {
            if (item.Id == id) return item;
        }
        throw new DominioException("Selecione um serviço da ficha.");
    }

    public void RemoverServico(int id) => _itens.Remove(LocalizarItem(id));
    public void ConcluirServico(int id) => LocalizarItem(id).Concluir();

    public void DefinirDesconto(decimal percentual)
    {
        ExigirAtendimento();
        DescontoPercentual = Validacao.Percentual(percentual);
    }

    public decimal Subtotal
    {
        get
        {
            decimal total = 0;
            foreach (Servico item in _itens)
            {
                total += item.CalcularValor();
            }
            return total;
        }
    }
    public decimal ValorDesconto => Validacao.Moeda(Subtotal * DescontoPercentual / 100m);
    public decimal CalcularValorTotal() => Subtotal - ValorDesconto;

    private bool TodosOsItensConcluidos()
    {
        if (_itens.Count == 0) return false;
        foreach (Servico item in _itens)
        {
            if (!item.Concluido) return false;
        }
        return true;
    }

    public void FinalizarOS()
    {
        ExigirAtendimento();
        if (!TodosOsItensConcluidos())
            throw new DominioException("Inclua pelo menos um serviço e conclua todos os itens antes de finalizar.");
        Conclusao = DateTime.Now;
        Status = StatusOS.Concluida;
    }

    public string GerarRecibo()
    {
        if (Status != StatusOS.Concluida) throw new DominioException("Finalize a OS antes de emitir o recibo.");
        StringBuilder texto = new StringBuilder();
        texto.AppendLine($"RECIBO · OS {Numero}");
        texto.AppendLine($"Abertura: {Abertura:g}    Conclusão: {Conclusao:g}");
        texto.AppendLine($"Cliente: {Computador.Proprietario}");
        texto.AppendLine($"Equipamento: {Computador} ({Computador.Tipo})");
        texto.AppendLine($"Técnico: {Tecnico.Nome} · {Tecnico.Matricula}");
        texto.AppendLine($"Defeito relatado: {DefeitoRelatado}");
        texto.AppendLine();
        foreach (Servico item in _itens) texto.AppendLine($"{item.Id}. {item.Descricao} — {item.CalcularValor():C}");
        texto.AppendLine($"Subtotal: {Subtotal:C}");
        texto.AppendLine($"Desconto ({DescontoPercentual:0.##}%): {ValorDesconto:C}");
        texto.Append($"Total: {CalcularValorTotal():C}");
        return texto.ToString();
    }
}
