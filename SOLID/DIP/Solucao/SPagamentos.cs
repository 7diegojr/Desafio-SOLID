namespace SOLID.DIP.Solucao;

public interface IPagamento
{
    void Pagar();
}

public class PagamentoCartao : IPagamento
{
    public void Pagar() { }
}

public class PagamentoBoleto : IPagamento
{
    public void Pagar() { }
}

public class ProcessadorPagamento
{
    private IPagamento _pagamento;

    public ProcessadorPagamento(IPagamento pagamento)
    {
        _pagamento = pagamento; // Depende da abstração
    }

    public void Processar()
    {
        _pagamento.Pagar();
    }
}

/* Não segue o princípio DIP, pois a classe ProcessadorPagamento depende
da abstração IPagamento e não das implementações concretas, permitindo
trocar o tipo de pagamento sem modificar a classe. */