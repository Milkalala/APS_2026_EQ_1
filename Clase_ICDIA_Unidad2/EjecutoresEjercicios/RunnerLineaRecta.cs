using Clase_ICDIA_Unidad2.HandlersEjerciciosBasicos;

namespace Clase_ICDIA_Unidad2.EjecutoresEjercicios;

public class RunnerLineaRecta
{
    public RunnerLineaRecta()
    {
        int m, x, b;
        bool se_ejecuto = false;
        while (!se_ejecuto)
        {
            try
            {
                m = 10;
                
                x = -2;
               
                b = 4;

                Ejercicio ejercicio;
                ejercicio = new Ejercicio_LineaRecta<int>(m, x, b);
                ejercicio.Ejecutar();

                se_ejecuto = true;
            } 
            catch (Exception ex)
            {
                Console.WriteLine("Error encontrado: " + ex.Message);
                se_ejecuto = false;
            }
            finally
            {
                Console.WriteLine("Intento de Ejecución Terminado!");
            }
        }
        
    }
}