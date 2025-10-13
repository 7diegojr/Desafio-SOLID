namespace SOLID.LSP.Violação;

public class VLutador
{
    public void Soco() { }
    public void Chute() { }
}

public class VLutadorMMA : VLutador
{
    public override Soco() { }
    public override Chute() { }
}

public class VLutadorKickboxing : VLutador
{
    public override Soco() { }
    public override Chute() { }
}

public class VLutadorBoxe : VLutador
{
    public override Soco() { }
    public override Chute() { } // Erro: não é permitido chute no boxe
}

// Não segue o princípio LSP, pois a classe "VLutadorBoxe"
// não substitui a classe Pai "VLutador"