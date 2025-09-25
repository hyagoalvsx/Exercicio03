public class Voo
{
    public int numero_voo;
    public DateTime data;
    public int numeroMaximo_passageiros;
    public bool[] assentos;

    public Voo(int numerovoo, DateTime datavoo, int numero_maximoPassageiro)
    {

        numero_voo = numerovoo;
        data = datavoo;
        numeroMaximo_passageiros = numero_maximoPassageiro;
        assentos = new bool[numero_maximoPassageiro];

    }

    public int ProximoLivre()

    {
        for (int i = 0; i < this.assentos.Length; i++)
        {
            if (this.assentos[i] == false)

                {

                return i + 1;

                }
        }
        return -1;
    }

    public bool Verifica(int numeroPassageiro)

    {
        if (numeroPassageiro <= numeroMaximo_passageiros && numeroPassageiro > 0)
        {
            return assentos[numeroPassageiro - 1];
        }
        else 
        {
            //lançar uma excessão/erro

            throw new Exception("Assento não existe!");
        }
    }

    public void Ocupa(int numeroPassageiro)

    { 
        bool r = Verifica(numeroPassageiro);
        if (r == true)
        {
            throw new Exception("Assento ocupado!");
        }
        else 
        { 
            assentos[numeroPassageiro - 1] = true;
        }
    }

    public int Vagas()

    {
        int vagas = 0;
        for (int i = 0; i < this.assentos.Length; i++)
        { 
            if(assentos[i] == false) 
                { 
                    vagas++;
                }
        }
        return vagas;
    }
}

