using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Reflection;

namespace ConsoleApp24
{
    class Program
    {
        static void Main(string[] args)
        {
            int l = 1;

            while (l != 0)
            {
                Console.WriteLine("Выберите пункт меню:");
                Console.WriteLine("1. Получить список процессов");
                Console.WriteLine("2. Получить информацию о процессе по PID");
                Console.WriteLine("3. запустить notep");
                Console.WriteLine("4. завершить notep");
                Console.WriteLine("5. полная сборка");
                Console.WriteLine("0. Выход");
                Console.WriteLine("Ваш выбор: ");
                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        uttu();
                        break;
                    case "2":
                        Console.Write("Введите PID процесса: ");
                        string p = Console.ReadLine();
                        int pid = int.Parse(p);
                        sd(pid);
                        break;
                    case "3":
                        StarNotepadAndWait();
                       
                        break;
                    case "4":
                        Console.Write("введите имя процессора");
                        string name = Console.ReadLine();
                        KillProcessByName(name);
                        break;
                    case "5":
                        ShowAssemblyInfo();
                        break;
                    case "0":
                        l = 0;
                        break;
                    default:
                        Console.WriteLine("erro");
                        break;
                }

            }

        }
        static void uttu()
        {
            Process[] processes = Process.GetProcesses();

            foreach (Process pr in processes)
            {
                Console.WriteLine($"PID: { pr.Id}, NAme: { pr.ProcessName}, kallichestvo diskriptorov - { pr.HandleCount}");
            }
            Console.ReadLine();
        }
        static void sd(int i)
        {
            Process pr = Process.GetProcessById(i);
            Console.WriteLine($"Название { pr.ProcessName}");
            Console.WriteLine($"Prioritet { pr.BasePriority}");
            Console.WriteLine($"zapushen { pr.StartTime}");

        }
        static void StarNotepadAndWait()
        {
            Process pr = new Process();
            pr.StartInfo.FileName = "notepad.exe";
            pr.EnableRaisingEvents = true;
            pr.Exited += (s, e) =>
            {
                Console.WriteLine($"notepad zakrit. Cod vihoda: {pr.ExitCode}");

            };
            pr.Start();
            pr.WaitForExit();
          


        }
        static void KillProcessByName( string name)
        {
            foreach(Process pr in Process.GetProcessesByName(name))
            {
                Console.WriteLine($"завершение процесса PID= {pr.Id}");
                pr.Kill();
            }
        }
        static void ShowAssemblyInfo()
        {
            Assembly asm = Assembly.GetCallingAssembly();
            Console.WriteLine("полное имя сборки:");
            Console.WriteLine("месттопорложение файла:");
            Console.WriteLine("ьодулб сборки:");
            foreach (Module m in asm.GetModules()) 
            {
                Console.WriteLine("." + m.Name);
            }

        }
    }
}
