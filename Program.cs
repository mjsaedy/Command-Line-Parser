using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CmdLineParser;

namespace cmdline1 {
    
    class Program {
        
        static void Main(string[] args) {

            //using args[] is subject to the `\"` glitch !
            //CmdLineParser p = new CmdLineParser(args, true);
            //CmdLineParser p = new CmdLineParser(args); //case sensitive switch names

            //fix the `\"` glitch
            //CmdLineParser p = new CmdLineParser(CmdLineParser.CmdLineToArray(Environment.CommandLine), true);
            
            //the parameterless overload uses the fix automatically (and is case insensitive)
            //not usable if compiled as DLL
            CmdLineParser.CmdParser p = new CmdLineParser.CmdParser();

            //all files
            Console.WriteLine("files:");
            foreach (string x in p.Files) {
                Console.WriteLine(x);
            }


            //all switches
            p.EatArg("3"); //affects Switches but not RawSwitches

            Console.WriteLine("===========");
            Console.WriteLine("\nRaw Switches:");
            foreach (string x in p.RawSwitches) {
                Console.WriteLine(x);
            }

            Console.WriteLine("===========");
            Console.WriteLine("\nSwitches:");
            foreach (KeyValuePair<string, string> x in p.Switches) {
                Console.WriteLine("{0} : {1}", x.Key, x.Value);
            }
            Console.WriteLine();


            //verify existence of args:
            Console.WriteLine(p.HasArg("M"));
            Console.WriteLine(p.HasArg("q", "4"));
            Console.WriteLine(p.HasArg("Q"));
            Console.WriteLine(p.HasArg("4"));
            Console.WriteLine("-------");
            //retrieve arg value:
            Console.WriteLine(p.GetValue("q") );
            Console.WriteLine(p.GetValue("Q"));
            Console.WriteLine(p.GetValue("4"));
            Console.WriteLine("-------");

            //use indexer to verfiy and retrieve:
            Console.WriteLine(p["q"]);
            Console.WriteLine(p["Q"]);
            Console.WriteLine(p["NONE"] == null);
            //Console.WriteLine(CmdLineParser.Ex.IsNull(p["name"])); //use extension method as ordinary method
            //Console.WriteLine(((Object)p["name"]).IsNull());   //use extension method as extension method !

            Console.WriteLine("---------------------------------------");


            string[] a = Utils.Unique(p.Files);
            foreach (var s in a) {
                Console.WriteLine(s);
            }

            Console.WriteLine("**************************");
            foreach (var f in p.Files) {
                Console.WriteLine(f);
            }
            Console.WriteLine("______GLOB-GLOB-GLOB-GLOB-GLOB______");
            p.Glob();
            foreach (var f in p.Files) {
                Console.WriteLine(f);
            }
            Console.WriteLine("______GLOB & VALIDATE______");
            p.Glob();
            foreach (var f in p.Files) {
                Console.WriteLine(f);
            }
            Console.WriteLine("**************************");        
        }
    }
}
