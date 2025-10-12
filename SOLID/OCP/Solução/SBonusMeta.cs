namespace SOLID.OCP.Solucao;

// Classe Pai
public abstract class BonusMeta
{
    public abstract double Calcular(double valorSalario);
}

// Classes Filhas
public class BonusMetaExtra : BonusMeta
{
    public override double Calcular(double valorSalario)
    {
        return valorSalario + (valorSalario * 0.30);
    }
}

public class BonusAlcancado : BonusMeta
{
    public override double Calcular(double valorSalario)
    {
        return valorSalario + (valorSalario * 0.20);
    }
}

public class BonusParcial : BonusMeta
{
    public override double Calcular(double valorSalario)
    {
        return valorSalario + (valorSalario * 0.10);
    }
}

public class SemBonus : BonusMeta
{
    public override double Calcular(double valorSalario)
    {
        return valorSalario;
    }
}


/* Segue o princípio OCP, pois se for necessário criar um novo tipo de bônus,
basta adicionar uma nova classe que herde de BonusMeta e implementar
o método Calcular, sem alterar nenhuma das classes existentes */