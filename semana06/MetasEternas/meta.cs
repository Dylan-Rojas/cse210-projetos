public abstract class Meta
{
    private string _nome;
    private string _descricao;
    private int _pontos;

    protected int Pontos => _pontos;

    public Meta(string nome, string descricao, int pontos)
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    public string ObterNome()
    {
        return _nome;
    }

    public string ObterDescricao()
    {
        return _descricao;
    }

    public abstract int RegistrarEvento();
    public abstract string ObterStatus();
}