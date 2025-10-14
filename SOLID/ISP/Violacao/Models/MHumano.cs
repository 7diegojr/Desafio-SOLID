using SOLID.ISP.Violacao.Interfaces;

namespace SOLID.ISP.Violacao.Models;
public class MHumano : ITrabalhador, IComedor
{
    public void Trabalhar() { }
    public void Comer() { }
}

// Essa classe funciona, pois humanos trabalham e comem