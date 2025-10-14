using SOLID.ISP.Solucao.Interfaces;

namespace SOLID.ISP.Solucao.Models;

public class MHumano : ITrabalhador, IComedor
{
    public void Trabalhar() { }
    public void Comer() { }
}

// Essa classe funciona, pois está implementando apenas o necessário