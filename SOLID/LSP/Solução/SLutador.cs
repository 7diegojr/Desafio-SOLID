namespace SOLID.LSP.Solução;

public interface ISoco
{
    void Soco();
}

public interface IChute
{
    void Chute();
}

public class SLutadorMMA : ISoco, IChute
{
    public void Soco() { }
    public void Chute() { }
}

public class SLutadorKickboxing : ISoco, IChute
{
    public void Soco() { }
    public void Chute() { }
}

public class SLutadorBoxe : ISoco
{
    public void Soco() { }
    // Não implementa IChute, porque não é permitido chute no boxe
}

// Segue o princípio LSP, pois as 3 classes
// conseguem substituir suas classes Pais