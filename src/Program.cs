// fixes fucked audio quality when using FL studio

using System.Diagnostics;

Process[] audiodg;
while (true)
{
    Thread.Sleep(1000);
    
    audiodg = Process.GetProcessesByName("audiodg");
    if (audiodg.Length is 1)
        break;
} 
audiodg[0].PriorityClass = ProcessPriorityClass.High;
audiodg[0].ProcessorAffinity = 1;