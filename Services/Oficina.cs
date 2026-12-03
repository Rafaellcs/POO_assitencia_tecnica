using AssistenciaTecnica.Domain.Exceptions;
using AssistenciaTecnica.Domain.Models;

namespace AssistenciaTecnica.Services;

public sealed class Oficina
{
    private readonly List<Cliente> _clientes = new List<Cliente>();
    private readonly List<OrdemDeServico> _ordens = new List<OrdemDeServico>();
    public IReadOnlyList<Cliente> Clientes => _clientes.AsReadOnly();
    public IReadOnlyList<OrdemDeServico> Ordens => _ordens.AsReadOnly();
    public IReadOnlyList<Tecnico> Tecnicos { get; } = Array.AsReadOnly<Tecnico>([
        new("T01", "Kaio Jorge", "Hardware"), new("T02", "Lyanco", "Software")
    ]);

    public Oficina()
    {
        Cliente cliente = CadastrarCliente("Wilton Pereira Sampaio", "037.410.862-58",
            "(00) 00000-0000", "cliente.demo@example.org");
        CadastrarEquipamento(cliente, "ASUS", "TUF Gaming", "DEMO-TUF-01", "Notebook");
    }

    public Cliente? BuscarCliente(string cpf)
    {
        string numero = Cliente.NormalizarCpf(cpf);
        foreach (Cliente cliente in _clientes)
        {
            if (cliente.Cpf == numero) return cliente;
        }
        return null;
    }

    public Cliente CadastrarCliente(string nome, string cpf, string telefone, string email)
    {
        if (BuscarCliente(cpf) != null) throw new DominioException("CPF já cadastrado. Selecione o cliente existente.");
        Cliente cliente = new Cliente(_clientes.Count + 1, nome, cpf, telefone, email);
        _clientes.Add(cliente);
        return cliente;
    }

    public Computador CadastrarEquipamento(Cliente cliente, string marca, string modelo, string serie, string tipo)
    {
        if (!_clientes.Contains(cliente)) throw new DominioException("Selecione um cliente cadastrado.");
        serie = Validacao.Texto(serie, "o número de série");
        foreach (Cliente cadastrado in _clientes)
        {
            foreach (Computador equipamento in cadastrado.Equipamentos)
            {
                if (string.Equals(equipamento.NumeroSerie, serie, StringComparison.OrdinalIgnoreCase))
                    throw new DominioException("Número de série já cadastrado.");
            }
        }
        return cliente.AdicionarComputador(marca, modelo, serie, tipo);
    }

    public OrdemDeServico AbrirOS(Computador computador, Tecnico tecnico, string defeito)
    {
        if ((computador == null || !_clientes.Contains(computador.Proprietario) || !computador.Proprietario.Equipamentos.Contains(computador)) || !Tecnicos.Contains(tecnico))
            throw new DominioException("Selecione um equipamento e um técnico cadastrados na oficina.");
        OrdemDeServico ordem = new OrdemDeServico(_ordens.Count + 1, computador, tecnico, defeito);
        _ordens.Add(ordem);
        return ordem;
    }
}
