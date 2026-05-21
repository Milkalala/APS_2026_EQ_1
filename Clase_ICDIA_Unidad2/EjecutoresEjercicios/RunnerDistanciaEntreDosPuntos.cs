using Clase_ICDIA_Unidad2.HandlersEjerciciosBasicos;

namespace Clase_ICDIA_Unidad2.EjecutoresEjercicios;

public class RunnerDistanciaEntreDosPuntos
{
    public RunnerDistanciaEntreDosPuntos()
    {
        int a,b, c, d;
        
        a = 2;
        b = 4;
        c = 5;
        d = 3;

        Ejercicio ejercicio;
        ejercicio = new Ejercicio_DistanciaEntreDosPuntos<int>(
            a, b, c, d);
        ejercicio.Ejecutar();
    }
    
}

