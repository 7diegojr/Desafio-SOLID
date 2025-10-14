using SOLID.ISP.Violação.Interfaces;

namespace SOLID.ISP.Violação.Models;
public class Humano : VITrabalhador
{
    public void Trabalhar() { }
    public void Comer() { }
}

public class Robo : VITrabalhador
{
    public void Trabalhar() { }
    // Erro: Robô não come
}