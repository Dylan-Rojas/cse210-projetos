public class MetaChecklist : Meta
{
    private int _vezesCompletadas;
    private int _quantidadeNecessaria;
    private int _bonus;

    public MetaChecklist(
        string nome,
        string descricao,
        int pontos,
        int quantidadeNecessaria,
        int bonus)
        : base(nome, descricao, pontos)
    {
        _vezesCompletadas = 0;
        _quantidadeNecessaria = quantidadeNecessaria;
        _bonus = bonus;
    }

    public override int RegistrarEvento()
    {
        if (_vezesCompletadas < _quantidadeNecessaria)
        {
            _vezesCompletadas++;

            if (_vezesCompletadas == _quantidadeNecessaria)
            {
                return Pontos + _bonus;
            }

            return Pontos;
        }

        return 0;
    }

    public override string ObterStatus()
    {
        if (_vezesCompletadas >= _quantidadeNecessaria)
        {
            return $"[X] {_vezesCompletadas}/{_quantidadeNecessaria}";
        }

        return $"[ ] {_vezesCompletadas}/{_quantidadeNecessaria}";
    }
}