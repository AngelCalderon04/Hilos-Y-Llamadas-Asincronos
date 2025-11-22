using System;

namespace PracticaHislosAsync

{
    class program

    {
        static async Task  Main(string[] args)

        {
            Console.WriteLine("Ejemplo deHilos");
            Console.WriteLine("Hilo principal:" +Thread.CurrentThread.ManagedThreadId);

            Console.WriteLine("\nPresione Enter para iniciar los hilos .....");

            Console.ReadLine();

            DemoHilosSimples();

            Console.WriteLine("Fin de la demostracion de loshilos");
            Console.WriteLine("Presione ENTER para coninuar alaparte asincrono ");
            Console.ReadLine();

            await DemoAsyncBasico();
           // await DemoTareaEnParalelo();

            static void DemoHilosSimples()

            {

                void TrabajoEnHilo(object? nombre)

                { 
                  for (int i=1; i<= 5; i++)

                    {
                        Console.WriteLine($"[{nombre}] Iteracion {i} en ilo {Thread.CurrentThread.ManagedThreadId}");
                        Thread.Sleep(500);
                    }


                }

                Thread hilo1 = new Thread(TrabajoEnHilo);
                Thread hilo2 = new Thread(TrabajoEnHilo);
                Thread hilo3 = new Thread(TrabajoEnHilo);

                hilo1.Start("Hilo 1");
                hilo2.Start("Hilo 2");
                hilo3.Start("hilo 3");

                Console.WriteLine("Hilos iniciados desde elhilo principal" +
                    Thread.CurrentThread.ManagedThreadId);

                hilo1.Join();
                hilo2.Join();
                hilo3.Join();
            }

            static void DemosinHilos()

            {
                void Trabajo(string nombre)
                {
                    for (int i=1; i<= 5; i++)

                    {
                        Console.WriteLine($"[{nombre}] Iteracion {i} en hilos  {Thread.CurrentThread.ManagedThreadId}");
                        Thread.Sleep(500);    
                        
                    }
                }

                Trabajo("Tarea A");
                Trabajo("Tarea B");
                Trabajo("Tarea c");


            }

            Console.WriteLine("\n Primero sinhilos ");
            DemoHilosSimples();

            Console.WriteLine("\n Ahora con hilos");
            DemoHilosSimples();

            static async Task  DemoAsyncBasico()
            {
                Console.WriteLine("Demo Asyn Basico");

                async Task TareaLentaAsync (string nombre, int miliseundos)

                {
                    Console.WriteLine($"[{nombre}] Inicio en hilo {Thread.CurrentThread.ManagedThreadId}");
                    await Task.Delay(miliseundos);

                    Console.WriteLine($"[{nombre}] Fin en hilo {Thread.CurrentThread.ManagedThreadId}");

                }

                Console.WriteLine($"Llamada a una tarealenta de fomra asincrona");
                await TareaLentaAsync("Tarea Lenta 1", 3000);

                Console.WriteLine("Ya termino la tarea lenta ");
                
            }



        }
    }
}
