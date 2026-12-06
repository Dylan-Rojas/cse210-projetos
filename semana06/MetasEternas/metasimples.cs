public class MetaSimples : Meta
{
    private bool _concluida;

    public MetaSimples(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
        _concluida = false;
    }

    public override int RegistrarEvento()
    {
        if (!_concluida)
        {
            _concluida = true;
            return _pontos;
        }

        return 0;
    }

    public override string ObterStatus()
    {
        return _concluida ? "[X]" : "[ ]";
    }
}