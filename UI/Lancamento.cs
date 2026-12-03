using AssistenciaTecnica.Domain.Enums;
using AssistenciaTecnica.Domain.Models;

namespace AssistenciaTecnica.UI;

internal sealed class Lancamento : Tela
{
    private readonly OrdemDeServico _os;
    private readonly ComboBox _tipo = Lista(), _pasta = Lista(), _solda = Lista();
    private readonly NumericUpDown _mao = Numero(80), _volume = Numero(), _peca = Numero(),
        _garantia = Numero(0, 100), _horas = Numero(1), _taxa = Numero(80);
    private readonly TextBox _sistema = new(), _componente = new();
    private readonly CheckBox _backup = new() { Text = "Realizar backup", AutoSize = true },
        _aprovado = new() { Text = "Orçamento aprovado", AutoSize = true };
    private readonly Label _maoRotulo, _sistemaRotulo, _backupRotulo, _volumeRotulo, _pastaRotulo, _componenteRotulo, _pecaRotulo, _garantiaRotulo, _soldaRotulo, _horasRotulo, _taxaRotulo, _aprovadoRotulo;

    public Lancamento(OrdemDeServico os) : base("Lançar serviço", 520, 570)
    {
        _os = os;
        Campo("Tipo de serviço", _tipo);
        Preencher(_tipo, new[] { "Formatação", "Limpeza", "Reparo de hardware", "Diagnóstico avançado" });
        Preencher(_pasta, Enum.GetValues<TipoPastaTermica>());
        Preencher(_solda, Enum.GetValues<NivelComplexidadeSolda>());
        _maoRotulo = Opcao("Mão de obra (R$)", _mao);
        _sistemaRotulo = Opcao("Sistema operacional", _sistema);
        _backupRotulo = Opcao("Arquivos", _backup);
        _volumeRotulo = Opcao("Volume do backup (GB)", _volume);
        _pastaRotulo = Opcao("Pasta térmica", _pasta);
        _componenteRotulo = Opcao("Componente", _componente);
        _pecaRotulo = Opcao("Custo da peça (R$)", _peca);
        _garantiaRotulo = Opcao("Garantia sobre a peça (%)", _garantia);
        _soldaRotulo = Opcao("Complexidade da solda", _solda);
        _horasRotulo = Opcao("Horas de bancada", _horas);
        _taxaRotulo = Opcao("Taxa por hora (R$)", _taxa);
        _aprovadoRotulo = Opcao("Orçamento", _aprovado);
        _tipo.SelectedIndexChanged += (_, _) => ExibirCampos();
        _backup.CheckedChanged += (_, _) => ExibirCampos();
        Acoes(Botao("Adicionar à OS", Salvar));
        ExibirCampos();
    }

    private Label Opcao(string titulo, Control controle)
    {
        var rotulo = new Label { Text = titulo, AutoSize = true };
        controle.AccessibleName = titulo;
        Linha(rotulo);
        Linha(controle);
        return rotulo;
    }

    private void ExibirCampos()
    {
        Campos.SuspendLayout();
        Exibir(_maoRotulo, _mao, _tipo.SelectedIndex != 3);
        Exibir(_sistemaRotulo, _sistema, _tipo.SelectedIndex == 0);
        Exibir(_backupRotulo, _backup, _tipo.SelectedIndex == 0);
        Exibir(_volumeRotulo, _volume, _tipo.SelectedIndex == 0 && _backup.Checked);
        Exibir(_pastaRotulo, _pasta, _tipo.SelectedIndex == 1);
        Exibir(_componenteRotulo, _componente, _tipo.SelectedIndex == 2);
        Exibir(_pecaRotulo, _peca, _tipo.SelectedIndex == 2);
        Exibir(_garantiaRotulo, _garantia, _tipo.SelectedIndex == 2);
        Exibir(_soldaRotulo, _solda, _tipo.SelectedIndex == 2);
        Exibir(_horasRotulo, _horas, _tipo.SelectedIndex == 3);
        Exibir(_taxaRotulo, _taxa, _tipo.SelectedIndex == 3);
        Exibir(_aprovadoRotulo, _aprovado, _tipo.SelectedIndex == 3);
        Campos.ResumeLayout(true);
    }

    private static void Exibir(Label rotulo, Control controle, bool visivel)
    {
        rotulo.Visible = visivel;
        controle.Visible = visivel;
    }

    private void Salvar()
    {
        switch (_tipo.SelectedIndex)
        {
            case 0: _os.AdicionarFormatacao(_mao.Value, _sistema.Text, _backup.Checked, _backup.Checked ? _volume.Value : 0); break;
            case 1: _os.AdicionarLimpeza(_mao.Value, Escolhido<TipoPastaTermica>(_pasta, "a pasta")); break;
            case 2: _os.AdicionarReparo(_mao.Value, _componente.Text, _peca.Value, _garantia.Value, Escolhido<NivelComplexidadeSolda>(_solda, "a solda")); break;
            case 3: _os.AdicionarDiagnostico(_horas.Value, _taxa.Value, _aprovado.Checked); break;
        }
        DialogResult = DialogResult.OK;
    }
}
