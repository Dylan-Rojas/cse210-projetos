public class MetaChecklist : Meta
{
    private int _vezesCompletadas;
    private int _metaFinal;
    private int _bonus;

    public MetaChecklist(
        string nome,
        string descricao,
        int pontos,
        int metaFinal,
        int bonus)
        : base(nome, descricao, pontos)
    {
        _vezesCompletadas = 0;
        _metaFinal = metaFinal;
        _bonus = bonus;
    }

    public override int RegistrarEvento()
    {
        if (_vezesCompletadas < _metaFinal)
        {
            _vezesCompletadas++;

            if (_vezesCompletadas == _metaFinal)
            {
                return _pontos + _bonus;
            }

            return _pontos;
        }

        return 0;
    }

    public override string ObterStatus()
    {
        return $"[{(_vezesCompletadas == _metaFinal ? "X" : " ")}] {_vezesCompletadas}/{_metaFinal}";
    }
}