int[] A = new int [8];
int contadorReprobados=0;
int total=0;
double promedio=0;
System.Console.WriteLine("Bienvenido");
System.Console.WriteLine("Ingrese las respectivas notas de cada estudiante");
for(int i=0; i<A.Length; i++)
{
    System.Console.Write("Estudiante "+ (i+1)+ ": ");
    A[i]=int.Parse(Console.ReadLine()!);
    total+=A[i];
    if(A[i]<70)
    {
        contadorReprobados++;
    }
}
promedio = total/8;
System.Console.WriteLine("Las notas aprobadas fueron: ");
for (int i=0; i<A.Length; i++)
{
    if(A[i]>70)
    {
        System.Console.WriteLine("Estudiante " + (i+1) + " con: " + A[i]);
    }
}
System.Console.WriteLine("Hubo un total de " + contadorReprobados + " estudiantes reprobados.");
System.Console.WriteLine("El promedio del grupo fue de " + promedio);