namespace Clase_ICDIA_Unidad2.ListasGenericas;

public class Ej3_Lista
{
    public Ej3_Lista()
    {

        List<int> califs_parcial1; 
        califs_parcial1 = new List<int>(); 

       
        Random random;
        
        random = new Random(5);
        
        for (int i = 0; i < 10; i++)
        {
            int v = random.Next(0,11);
            Console.WriteLine(v);
            califs_parcial1.Add(v);
        }
        
        Console.WriteLine();
        

    }
    
}