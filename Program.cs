using System;
using System.Globalization;
using System.Text;
using System.Threading;
using TrafficSim.Model;
using TrafficSim.Sim;
using TrafficSim.Tests;

namespace TrafficSim
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            try { Console.OutputEncoding = Encoding.UTF8; } catch (Exception) { }

            if (args.Length > 0 && args[0] == "--test") return TestRunner.RunAll();

            SimConfig cfg = new SimConfig();
            int steps = 100;
            bool batch = false;
            bool seedGiven = false;
            string[] plans = new string[Simulation.MaxPlans];
            int planN = 0;
            int iv;
            double dv;

            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                string next = i + 1 < args.Length ? args[i + 1] : null;
                if (a == "--batch") batch = true;
                else if (a == "--seed" && next != null && int.TryParse(next, out iv)) { cfg.Seed = iv; seedGiven = true; i++; }
                else if (a == "--steps" && next != null && int.TryParse(next, out iv) && iv >= 0) { steps = iv; i++; }
                else if (a == "--green" && next != null && int.TryParse(next, out iv) && iv >= 1) { cfg.GreenSeconds = iv; i++; }
                else if (a == "--yellow" && next != null && int.TryParse(next, out iv) && iv >= 1) { cfg.YellowSeconds = iv; i++; }
                else if (a == "--rate" && next != null && int.TryParse(next, out iv) && iv >= 1) { cfg.PassRate = iv; i++; }
                else if (a == "--p" && next != null)
                {
                    string[] parts = next.Split(',');
                    if (parts.Length == 1 && TryDouble(parts[0], out dv) && SimConfig.IsValidProbability(dv))
                    {
                        for (int d = 0; d < Directions.Count; d++) cfg.Probability[d] = dv;
                    }
                    else if (parts.Length == Directions.Count)
                    {
                        for (int d = 0; d < Directions.Count; d++)
                            if (TryDouble(parts[d], out dv) && SimConfig.IsValidProbability(dv)) cfg.Probability[d] = dv;
                    }
                    else Console.WriteLine("Буруу --p утга: " + next);
                    i++;
                }
                else if (a == "--accident" && next != null && planN < plans.Length) { plans[planN++] = next; i++; }
                else Console.WriteLine("Танигдаагүй/буруу аргумент: " + a);
            }

            if (!batch && !seedGiven)
            {
                Console.Write("Seed оруулна уу (Enter = 42): ");
                string line = Console.ReadLine();
                if (line != null && int.TryParse(line.Trim(), out iv)) cfg.Seed = iv;
            }

            Simulation sim = new Simulation(cfg);
            sim.OnEvent = delegate (string m) { Console.WriteLine("  ! " + m); };

            for (int i = 0; i < planN; i++)
            {
                string[] f = plans[i].Split(',');
                int d, st, du;
                if (f.Length == 3 && (d = Directions.Parse(f[0])) >= 0 && int.TryParse(f[1], out st) && int.TryParse(f[2], out du) && sim.SchedulePlan(d, st, du)) { }
                else Console.WriteLine("Буруу --accident (D,алхам,хугацаа): " + plans[i]);
            }

            if (batch)
            {
                ConsoleView.PrintConfig(sim);
                sim.Run(steps);
                ConsoleView.PrintStatus(sim);
                ConsoleView.PrintReport(sim);
                return 0;
            }

            Console.WriteLine("DSA221 - Гэрлэн дохионы симуляц (Хувилбар B)  |  help гэж бичвэл командыг харна");
            ConsoleView.PrintConfig(sim);
            ConsoleView.PrintStatus(sim);
            Interactive(sim);
            return 0;
        }

        private static bool TryDouble(string s, out double v)
        {
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v);
        }

        private static void Interactive(Simulation sim)
        {
            while (true)
            {
                Console.Write("> ");
                string line = Console.ReadLine();
                if (line == null) return;
                string[] t = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (t.Length == 0) continue;
                string cmd = t[0].ToLowerInvariant();
                int n, d, a, b;
                double p;

                if (cmd == "quit" || cmd == "exit") return;
                else if (cmd == "help") ConsoleView.PrintHelp();
                else if (cmd == "status") ConsoleView.PrintStatus(sim);
                else if (cmd == "report") ConsoleView.PrintReport(sim);
                else if (cmd == "config") ConsoleView.PrintConfig(sim);
                else if (cmd == "step")
                {
                    n = 1;
                    if (t.Length > 1 && (!int.TryParse(t[1], out n) || n < 1)) { Console.WriteLine("Буруу тоо"); continue; }
                    sim.Run(n);
                    ConsoleView.PrintStatus(sim);
                }
                else if (cmd == "run")
                {
                    if (t.Length < 2 || !int.TryParse(t[1], out n) || n < 1) { Console.WriteLine("Хэрэглээ: run n"); continue; }
                    sim.Run(n);
                    ConsoleView.PrintStatus(sim);
                    ConsoleView.PrintReport(sim);
                }
                else if (cmd == "live")
                {
                    n = 60;
                    int delay = 300;
                    if (t.Length > 1 && (!int.TryParse(t[1], out n) || n < 1)) { Console.WriteLine("Буруу тоо"); continue; }
                    if (t.Length > 2 && (!int.TryParse(t[2], out delay) || delay < 0)) { Console.WriteLine("Буруу хугацаа"); continue; }
                    RunLive(sim, n, delay);
                }
                else if (cmd == "add")
                {
                    if (t.Length < 2 || (d = Directions.Parse(t[1])) < 0) { Console.WriteLine("Хэрэглээ: add N|E|S|W [тоо]"); continue; }
                    int times = 1;
                    if (t.Length > 2 && (!int.TryParse(t[2], out times) || times < 1)) { Console.WriteLine("Буруу тоо"); continue; }
                    int added = 0;
                    for (int i = 0; i < times; i++) if (sim.AddCarManual(d)) added++;
                    Console.WriteLine(added + " машин нэмлээ" + (added < times ? " (чиглэл хаалттай тул " + (times - added) + " татгалзсан)" : ""));
                }
                else if (cmd == "prob")
                {
                    if (t.Length < 3 || !TryDouble(t[2], out p) || !SimConfig.IsValidProbability(p)) { Console.WriteLine("Хэрэглээ: prob D|all p  (p: 0..1)"); continue; }
                    if (t[1].ToLowerInvariant() == "all")
                    {
                        for (int i = 0; i < Directions.Count; i++) sim.SetProbability(i, p);
                    }
                    else if ((d = Directions.Parse(t[1])) >= 0) sim.SetProbability(d, p);
                    else { Console.WriteLine("Буруу чиглэл"); continue; }
                    ConsoleView.PrintConfig(sim);
                }
                else if (cmd == "green")
                {
                    if (t.Length < 2 || !int.TryParse(t[1], out n) || !sim.SetGreen(n)) Console.WriteLine("Хэрэглээ: green секунд (>=1)");
                    else ConsoleView.PrintConfig(sim);
                }
                else if (cmd == "yellow")
                {
                    if (t.Length < 2 || !int.TryParse(t[1], out n) || !sim.SetYellow(n)) Console.WriteLine("Хэрэглээ: yellow секунд (>=1)");
                    else ConsoleView.PrintConfig(sim);
                }
                else if (cmd == "rate")
                {
                    if (t.Length < 2 || !int.TryParse(t[1], out n) || !sim.SetPassRate(n)) Console.WriteLine("Хэрэглээ: rate n (>=1)");
                    else ConsoleView.PrintConfig(sim);
                }
                else if (cmd == "seed")
                {
                    if (t.Length < 2 || !int.TryParse(t[1], out n)) Console.WriteLine("Хэрэглээ: seed n");
                    else { sim.Config.Seed = n; Console.WriteLine("Seed = " + n + " (reset хийхэд хүчинтэй болно)"); }
                }
                else if (cmd == "accident")
                {
                    if (t.Length < 3 || (d = Directions.Parse(t[1])) < 0 || !int.TryParse(t[2], out n) || !sim.TriggerAccident(d, n))
                        Console.WriteLine("Осол үүсгэж чадсангүй. Хэрэглээ: accident D секунд (чиглэл нээлттэй байх ёстой)");
                }
                else if (cmd == "schedule")
                {
                    if (t.Length < 4 || (d = Directions.Parse(t[1])) < 0 || !int.TryParse(t[2], out a) || !int.TryParse(t[3], out b) || !sim.SchedulePlan(d, a, b))
                        Console.WriteLine("Хэрэглээ: schedule D алхам секунд");
                    else Console.WriteLine("Товлолоо: " + Directions.Letters[d] + " чиглэлд " + a + "-р алхамд " + b + " сек");
                }
                else if (cmd == "clear")
                {
                    if (!sim.ClearLastAccident()) Console.WriteLine("Идэвхтэй осол байхгүй");
                }
                else if (cmd == "reset")
                {
                    sim.Reset();
                    Console.WriteLine("Дахин эхэллээ.");
                    ConsoleView.PrintConfig(sim);
                    ConsoleView.PrintStatus(sim);
                }
                else Console.WriteLine("Үл мэдэгдэх команд. help гэж бичнэ үү.");
            }
        }

        private static void RunLive(Simulation sim, int steps, int delayMs)
        {
            Console.WriteLine("(ямар ч товч дарвал зогсооно; дараа нь live гэж үргэлжлүүлнэ)");
            for (int i = 0; i < steps; i++)
            {
                sim.StepOnce();
                ConsoleView.PrintCompact(sim);
                Thread.Sleep(delayMs);
                try
                {
                    if (Console.KeyAvailable)
                    {
                        Console.ReadKey(true);
                        Console.WriteLine("Зогсоолоо (алхам " + sim.Step + ").");
                        return;
                    }
                }
                catch (InvalidOperationException) { }
            }
        }
    }
}
