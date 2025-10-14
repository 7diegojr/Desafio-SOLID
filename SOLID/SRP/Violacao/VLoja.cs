namespace SOLID.SRP.Violação;

public class Vendedor
{
    public void Vender() { }
    public void Administrar() { }
    public void Limpar() { }
}

// Não segue o princípio SRP, pois a classe "Vendedor" tem várias funções