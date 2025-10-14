namespace SOLID.ISP.Violacao.Interfaces;

public interface ITrabalhador
{
    void Trabalhar();
    void Comer();
}

/* Essa interface força métodos desnecessários para certas classes,
além de não seguir o princípio SRP */