namespace SOLID.OCP.Violacao;

public class VBonusMetaV1
{
    public required string Tipo { get; set; }
    public required double valorSalario { get; set; }
    public int CalcularBonus(string Tipo, int valorSalario)
    {
        if (Tipo == "Alcançado") return (valorSalario + (valorSalario * (20 / 100)));  // salário + 20%
        else if (Tipo == "Parcial") return (valorSalario + (valorSalario * (10 / 100)));  // salário + 10%
        else return valorSalario;  // salário + 0%
    }
}

public class VBonusMetaV2
{
    public required string Tipo { get; set; }
    public required double valorSalario { get; set; }
    public int CalcularBonus(string Tipo, double valorSalario)
    {
        if (Tipo == "Meta extra") return (valorSalario + (valorSalario * (30 / 100)));  // salário + 30%
        else if (Tipo == "Alcançado") return (valorSalario + (valorSalario * (20 / 100)));  // salário + 20%
        else if (Tipo == "Parcial") return (valorSalario + (valorSalario * (10 / 100)));  // salário + 10%
        else return valorSalario;  // salário + 0%
    }

}

/* Não segue o princípio OCP, pois para adicionar um novo tipo de bônus é preciso 
modificar o método existente, alterando a lógica interna */