public class MetaEterna : Meta
{
    public MetaEterna(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
    }

    public override int RegistrarEvento()
    {
        return Pontos;
    }

    public override string ObterStatus()
    {
        return "[∞]";
    }
}