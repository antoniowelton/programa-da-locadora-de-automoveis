using System;

// 1. A CLASSE ABSTRATA (SEU PONTO DE PARTIDA)
public abstract class Veiculo {
    protected double TaxaDiaria { get; set; }
    public abstract double CalcularValorTotal(int numDiarias);
}

// 2. AS CLASSES FILHAS
public class Carro : Veiculo {
    public Carro(double taxa) {
        this.TaxaDiaria = taxa;
    }
    public override double CalcularValorTotal(int numDiarias) {
        return TaxaDiaria * numDiarias;
    }
}

public class Moto : Veiculo {
    public Moto(double taxa) {
        this.TaxaDiaria = taxa;
    }
    public override double CalcularValorTotal(int numDiarias) {
        return TaxaDiaria * numDiarias;
    }
}

// 3. O PROGRAMA QUE TESTA TUDO
public class Program {
    public static void Main() {
        // Criando os objetos
        Carro meuCarro = new Carro(110.0);
        Moto minhaMoto = new Moto(25.0);

        // Testando para 10 diárias
        Console.WriteLine("Valor Carro (10 dias): R$ " + meuCarro.CalcularValorTotal(10));
        Console.WriteLine("Valor Moto (10 dias): R$ " + minhaMoto.CalcularValorTotal(20));
    }
}