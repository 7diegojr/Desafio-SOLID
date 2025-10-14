namespace SOLID.DIP.Violacao;

public class PagamentoCartao
{
    public void Pagar() { }
}

public class ProcessadorPagamento
{
    private PagamentoCartao _pagamento;

    public ProcessadorPagamento()
    {
        _pagamento = new PagamentoCartao(); // Dependência direta
    }

    public void Processar()
    {
        _pagamento.Pagar();
    }
}

/* Não segue o princípio DIP, pois a classe ProcessadorPagamento depende
diretamente de PagamentoCartao, um detalhe de baixo nível. Isso faz com que seja
difícil trocar ou adicionar outros métodos de pagamento sem modificar a classe de alto nível. */