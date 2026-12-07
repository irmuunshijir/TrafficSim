using System;
using TrafficSim.Model;
using TrafficSim.Sim;

namespace TrafficSim
{
    
    public static class ConsoleView
    {
        private static string ColorName(LightState s)
        {
            
            if (s == LightState.Green) return "НОГООН";
            if (s == LightState.Yellow) return "ШАР   ";
            return "УЛААН ";
        }

        public static void PrintStatus(Simulation sim)
        {
            Console.WriteLine("---- Алхам " + sim.Step + " (seed " + sim.Config.Seed + ") ----");
            for (int d = 0; d < Directions.Count; d++)
            {
                LightState st = sim.Light.ColorOf(d);
                string timer = st == LightState.Red ? "    " : "(" + sim.Light.Remaining + ")".PadRight(2);
                string flag = sim.IsClosed(d) ? " [ОСОЛ - ХААЛТТАЙ]" : "";
                int q = sim.QueueLength(d);
                string bar = new string('#', Math.Min(q, 40));
                Console.WriteLine(Directions.Letters[d] + " " + Directions.Names[d].PadRight(7) + ColorName(st) + timer.PadRight(5)
                    + " дараалал " + q.ToString().PadLeft(3) + " " + bar
                    + " | нэвтэрсэн " + sim.Stats.Passed[d] + flag);
            }
            if (sim.AccidentCount > 0)
            {
                string s = "Ослын стек (ёроолоос оройд): ";
                Accident[] arr = sim.ActiveAccidents();
                for (int i = 0; i < arr.Length; i++)
                    s += Directions.Letters[arr[i].Direction] + "(үлдсэн " + arr[i].Remaining + ") ";
                Console.WriteLine(s);
            }
        }

        public static void PrintCompact(Simulation sim)
        {
            string s = "t=" + sim.Step.ToString().PadLeft(4) + " ";
            for (int d = 0; d < Directions.Count; d++)
            {
                LightState st = sim.Light.ColorOf(d);
                string c = st == LightState.Green ? "G" : (st == LightState.Yellow ? "Y" : "R");
                s += Directions.Letters[d] + ":" + c + (sim.IsClosed(d) ? "X" : " ") + " q=" + sim.QueueLength(d).ToString().PadRight(3) + " ";
            }
            s += "| нэвтэрсэн " + sim.Stats.TotalPassed();
            Console.WriteLine(s);
        }

        public static void PrintReport(Simulation sim)
        {
            Console.WriteLine(sim.Stats.Report(sim.Step, sim.QueueLengths()));
        }

        public static void PrintConfig(Simulation sim)
        {
            SimConfig c = sim.Config;
            Console.WriteLine("Тохиргоо: seed=" + c.Seed + ", ногоон=" + c.GreenSeconds + "с, шар=" + c.YellowSeconds + "с, нэвтрэх хурд=" + c.PassRate + " машин/алхам");
            string p = "Ирэх магадлал: ";
            for (int d = 0; d < Directions.Count; d++)
                p += Directions.Letters[d] + "=" + c.Probability[d].ToString(System.Globalization.CultureInfo.InvariantCulture) + " ";
            Console.WriteLine(p);
        }

        public static void PrintHelp()
        {
            Console.WriteLine("Командууд:");
            Console.WriteLine("  step [n]              n алхам явуулна (анхдагч 1), төлөвийг харуулна");
            Console.WriteLine("  run n                 n алхмыг хурдан явуулж, төгсгөлд тайлан харуулна");
            Console.WriteLine("  live [n] [мс]         алхам бүрийг удаашруулж харуулна (ямар ч товч дарахад ЗОГСООНО)");
            Console.WriteLine("  add D [тоо]           D (N/E/S/W) чиглэлд гараар машин нэмнэ");
            Console.WriteLine("  prob D p | prob all p ирэх магадлал (0..1) тохируулна");
            Console.WriteLine("  green с | yellow с    гэрлийн хугацаа (секунд)");
            Console.WriteLine("  rate n                ногоон үед алхам бүрт нэвтрэх машины тоо");
            Console.WriteLine("  seed n                шинэ seed (reset хийхэд хүчинтэй болно)");
            Console.WriteLine("  accident D с          D чиглэлд осол үүсгэнэ, с секундэд арилгана");
            Console.WriteLine("  schedule D алхам с    осолыг товлоно (алхам дээр гарна)");
            Console.WriteLine("  clear                 хамгийн сүүлийн ослыг (стекийн орой) шууд арилгана");
            Console.WriteLine("  status | report | config   төлөв / статистик тайлан / тохиргоо");
            Console.WriteLine("  reset                 симуляцыг seed-ээс дахин эхлүүлнэ");
            Console.WriteLine("  help | quit");
        }
    }
}
