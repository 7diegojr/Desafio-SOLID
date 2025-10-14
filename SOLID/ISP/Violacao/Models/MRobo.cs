using SOLID.ISP.Violacao.Interfaces;

namespace SOLID.ISP.Violacao.Models;
public class MRobo : ITrabalhador, IComedor
{
    public void Trabalhar() { }
    // Erro: Robô não come
}

// Essa classe não funciona, pois robôs não comem.
// A classe está sendo obrigada a implementar um método desnecessário