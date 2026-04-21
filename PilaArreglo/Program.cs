using PilaArreglo;

PilaAr p = new PilaAr();
if (p.Empty()) {
    Console.WriteLine("Sin elementos");
} 
p.Push(1);
p.Push(2);
p.Push(3);
Console.WriteLine(p.Top().ToString());
Console.WriteLine(p.ToString());
if (p.Empty()) {
    Console.WriteLine("Sin elementos");
}