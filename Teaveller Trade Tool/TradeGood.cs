using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teaveller_Trade_Tool
{
    public class TradeGood
    {
        public int Key { get; set; }
        string Type { get; set; }
        public int Tons { get; set; }
        int BasePrice { get; set; }
        int PurchaseDM { get; set; }
        int SaleDM { get; set; }

        public TradeGood(int key,List<String> availCodes,int popMod)
        {
            Key = key;
            PurchaseDM = 0;
            SaleDM = 0;
            switch (key)
            {
                case 11:
                    Type = "Common Electronics";
                    Tons = Roll(2,popMod)*10;
                    BasePrice = 20000;
                    if (availCodes.Contains("ht"))
                    {
                        PurchaseDM = 3;
                    } else if (availCodes.Contains("in"))
                    {
                        PurchaseDM = 2;
                    } else if (availCodes.Contains("ri"))
                    {
                        PurchaseDM = 1;
                    } 
                    if (availCodes.Contains("ni"))
                    {
                        SaleDM = 2;
                    } else if (availCodes.Contains("lt") || availCodes.Contains("po"))
                    {
                        SaleDM = 1;
                    } 
                    break;
                case 12:
                    Type = "Common Industrial Goods";
                    Tons = Roll(2, popMod) * 10;
                    BasePrice = 10000;
                    if (availCodes.Contains("in"))
                    {
                        PurchaseDM = 5;
                    } else if (availCodes.Contains("na"))
                    {
                        PurchaseDM = 2;
                    } 
                    if (availCodes.Contains("ni"))
                    {
                        SaleDM = 3;
                    } else if (availCodes.Contains("ag"))
                    {
                        SaleDM = 2;
                    }
                    break;
                case 13:
                    Type = "Common Manufactured Goods";
                    Tons = Roll(2,popMod) * 10;
                    BasePrice = 20000;
                    if (availCodes.Contains("in")) {
                        PurchaseDM = 5;
                    } else if (availCodes.Contains("na"))
                    {
                        PurchaseDM = 2;
                    }
                    if (availCodes.Contains("ni"))
                    {
                        SaleDM = 3;
                    } else if (availCodes.Contains("hi")) 
                    {
                        SaleDM = 2;
                    }
                    break;
                case 14:
                    Type = "Common Raw Materials";
                    Tons = Roll(2, popMod) * 20;
                    BasePrice = 5000;
                    if (availCodes.Contains("ag"))
                    {
                        PurchaseDM = 3;
                    } else if (availCodes.Contains("ga"))
                    {
                        PurchaseDM = 2;
                    }
                    if (availCodes.Contains("in") || availCodes.Contains("po"))
                    {
                        SaleDM = 2;
                    }
                    break;
                case 15:
                    Type = "Common Consumables";
                    Tons = Roll(2, popMod) * 20;
                    BasePrice = 500;
                    if (availCodes.Contains("ag"))
                    {
                        PurchaseDM = 3;
                    } else if (availCodes.Contains("wa"))
                    {
                        PurchaseDM = 2; 
                    } else if (availCodes.Contains("ga"))
                    {
                        PurchaseDM = 1;
                    } else if (availCodes.Contains("as"))
                    {
                        PurchaseDM = -4;
                    }
                    if (availCodes.Contains("as") ||
                        availCodes.Contains("fl") ||
                        availCodes.Contains("ic") || 
                        availCodes.Contains("hi"))
                    {
                        SaleDM = 1;
                    }
                    break;
                case 16:
                    Type = "Common Ore";
                    Tons = Roll(2,popMod) * 20;
                    BasePrice = 1000;
                    if (availCodes.Contains("as"))
                    {
                        PurchaseDM = 4;
                    }
                    if (availCodes.Contains("in"))
                    {
                        SaleDM = 3;
                    } else if (availCodes.Contains("ni"))
                    {
                        SaleDM = 1;
                    }
                    break;
                case 21:
                    Type = "Advanced Electronics";
                    Tons = Roll(1, popMod) * 5;
                    BasePrice = 100000;
                    if (availCodes.Contains("ht"))
                    {
                        PurchaseDM = 3;
                    } else if (availCodes.Contains("in"))
                    {
                        PurchaseDM = 2;
                    }
                    if (availCodes.Contains("as"))
                    {
                        SaleDM = 3;
                    } else if (availCodes.Contains("ri"))
                    {
                        SaleDM = 2;
                    } else if (availCodes.Contains("ni"))
                    {
                        SaleDM = 1;
                    }
                    break;
                case 22:
                    Type = "Advanced Machine Goods";
                    Tons = Roll(1, popMod) * 5;
                    BasePrice = 75000;
                    if (availCodes.Contains("in"))
                    {
                        PurchaseDM = 2;
                    } else if (availCodes.Contains("ht"))
                    {
                        PurchaseDM = 1;
                    }
                    if (availCodes.Contains("as"))
                    {
                        SaleDM = 2;
                    } else if (availCodes.Contains("ni"))
                    {
                        SaleDM = 1;
                    }
                    break;
                case 23:
                    Type = "Advanced Manufacture Goods";
                    Tons = Roll(1, popMod) * 5;
                    BasePrice = 100000;
                    foreach (string code in availCodes)
                    {
                        if (code.Equals("in")) {
                            PurchaseDM = 1;
                            break;
                        }
                        if (code.Equals("hi"))
                        {
                            SaleDM = Math.Max(SaleDM, 1);
                            break;
                        }
                        if (code.Equals("ri")) { 
                            SaleDM = Math.Max(SaleDM, 2); 
                        }

                    }
                    break;
                case 24:
                    Type = "Advanced Weapons";
                    Tons = Roll(1, popMod) * 5;
                    BasePrice = 150000;
                    foreach (string code in availCodes)
                    {
                        if (code.Equals("ht"))
                        {
                            PurchaseDM = 2;
                        }
                        if (code.Equals("po"))
                        {
                            SaleDM = Math.Max(SaleDM, 1);
                            break;
                        }
                        if (code.Equals("amb"))
                        {
                            SaleDM = Math.Max(SaleDM, 2);
                            break;
                        }
                        if (code.Equals("red"))
                        {
                            SaleDM = Math.Max(SaleDM, 4);
                        }
                    }
                    break;
                case 25:
                    Type = "Advanced Vehicles";
                    Tons = Roll(1, popMod) * 5;
                    BasePrice = 180000;
                    foreach (string code in availCodes) { 
                        if (code.Equals("ht")) { PurchaseDM = 2; }
                        if (code.Equals("as")) { SaleDM = Math.Max(SaleDM, 2); }
                        if (code.Equals("ri")) { SaleDM = Math.Max(SaleDM, 2); }
                    }
                    break;
                case 26:
                    Type = "Biochemicals";
                    Tons = Roll(1, popMod) * 5;
                    BasePrice = 50000;
                    foreach (string code in availCodes) { 
                        if (code.Equals("ag")) { PurchaseDM = Math.Max(PurchaseDM, 1); }
                        if (code.Equals("wa")) { PurchaseDM = Math.Max(PurchaseDM, 2); }
                        if (code.Equals("in")) { SaleDM = 2; }
                    }
                    break;
                case 31:
                    Type = "Crystals & Gems";
                    Tons = Roll(1,popMod) * 5;
                    BasePrice = 20000;
                    foreach (string code in availCodes)
                    {
                        if (code.Equals("as")) { PurchaseDM = Math.Max(PurchaseDM, 2); }
                        if (code.Equals("de")) { PurchaseDM = Math.Max(PurchaseDM, 1); }
                        if (code.Equals("ic")) { PurchaseDM = Math.Max(PurchaseDM, 1); }
                        if (code.Equals("in")) { SaleDM = Math.Max(SaleDM, 3); }
                        if (code.Equals("ri")) { SaleDM = Math.Max(SaleDM, 2); }
                    }
                    break;
                case 32:
                    Type = "Cybernetics";
                    Tons = Roll(1);
                    BasePrice = 250000;
                    foreach (string code in availCodes)
                    {
                        if (code.Equals("ht")) { PurchaseDM = 1; }
                        if (code.Equals("as")) { SaleDM = Math.Max(SaleDM, 1); }
                        if (code.Equals("ic")) { SaleDM = Math.Max(SaleDM, 1); }
                        if (code.Equals("ri")) { SaleDM = Math.Max(SaleDM, 2); }
                    }
                    break;
                case 33:
                    Type = "Live Animals";
                    Tons = Roll(1, popMod) * 10;
                    BasePrice = 10000;
                    foreach (string code in availCodes)
                    {
                        if (code.Equals("ag")) { PurchaseDM = 2; }
                        if (code.Equals("lo")) { SaleDM = 3; }
                    }
                    break;
                case 34:
                    Type = "Luxury Consumables";
                    Tons = Roll(1, popMod) * 10;
                    BasePrice = 20000;
                    foreach (string code in availCodes)
                    {
                        if (code.Equals("ag")) { PurchaseDM = Math.Max(PurchaseDM, 2); }
                        if (code.Equals("wa")) { PurchaseDM = Math.Max(PurchaseDM, 1); }
                        if (code.Equals("ri")) { SaleDM = Math.Max(SaleDM, 2); }
                        if (code.Equals("hi")) { SaleDM = Math.Max(SaleDM, 2); }
                    }
                    break;
                case 35:
                    Type = "Luxury Goods";
                    Tons = Roll(1, popMod);
                    BasePrice = 200000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("hi")) { PurchaseDM = 1; }
                        if (code.Equals("ri")) { SaleDM = 4; }
                    }
                    break;
                case 36:
                    Type = "Medical Supplies";
                    Tons = Roll(1, popMod) * 5;
                    BasePrice = 50000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("ht")) { PurchaseDM = 2; }
                        if (code.Equals("in")) { SaleDM = Math.Max(SaleDM, 2); }
                        if (code.Equals("po")) { SaleDM = Math.Max(SaleDM, 1); }
                        if (code.Equals("ri")) { SaleDM = Math.Max(SaleDM, 1); }
                    }
                    break;
                case 41:
                    Type = "Petrochemicals";
                    Tons = Roll(1, popMod) * 10;
                    BasePrice = 10000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("de")) { PurchaseDM = 2; }
                        if (code.Equals("in")) { SaleDM = Math.Max(SaleDM, 2); }
                        if (code.Equals("ag")) { SaleDM = Math.Max(SaleDM, 1); }
                        if (code.Equals("lt")) { SaleDM = Math.Max(SaleDM, 2); }
                    }
                    break;
                case 42:
                    Type = "Pharmaceuticals";
                    Tons = Roll(1, popMod);
                    BasePrice = 100000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("as")) { PurchaseDM = Math.Max(PurchaseDM, 2); }
                        if (code.Equals("hi")) { PurchaseDM = Math.Max(PurchaseDM, 1); }
                        if (code.Equals("ri")) { SaleDM = Math.Max(SaleDM, 2); }
                        if (code.Equals("lt")) { SaleDM = Math.Max(SaleDM, 1); }
                    }
                    break;
                case 43:
                    Type = "Polymers";
                    Tons = Roll(1, popMod) * 10;
                    BasePrice = 7000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("in")) { PurchaseDM = 1; }
                        if (code.Equals("ri")) { SaleDM = Math.Max(SaleDM, 2); }
                        if (code.Equals("ni")) { SaleDM = Math.Max(SaleDM, 1); }
                    }
                    break;
                case 44:
                    Type = "Precious Metals";
                    Tons = Roll(1, popMod);
                    BasePrice = 50000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("as")) { PurchaseDM = Math.Max(PurchaseDM, 3); }
                        if (code.Equals("de")) { PurchaseDM = Math.Max(PurchaseDM, 1); }
                        if (code.Equals("ic")) { PurchaseDM = Math.Max(PurchaseDM, 2); }
                        if (code.Equals("ri")) { SaleDM = Math.Max(SaleDM, 3); }
                        if (code.Equals("in")) { SaleDM = Math.Max(SaleDM, 2); }
                        if (code.Equals("ht")) { SaleDM = Math.Max(SaleDM, 1); }
                    }
                    break;
                case 45:
                    Type = "Radioactives";
                    Tons = Roll(1, popMod);
                    BasePrice = 1000000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("as")) { PurchaseDM = 2; }
                        if (code.Equals("lo")) { PurchaseDM = 2; }
                        if (code.Equals("in")) { SaleDM = Math.Max(SaleDM, 3); }
                        if (code.Equals("ht")) { SaleDM = Math.Max(SaleDM, 1); }
                        if (code.Equals("ni") && SaleDM == 0) { SaleDM = -2; }
                        if (code.Equals("ag") && SaleDM == 0) { SaleDM = -3; }
                    }
                    break;
                case 46:
                    Type = "Robots";
                    Tons = Roll(1, popMod) * 5;
                    BasePrice = 400000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("in")) { PurchaseDM = 1; }
                        if (code.Equals("ag")) { SaleDM = Math.Min(SaleDM, 2); }
                        if (code.Equals("ht")) { SaleDM = Math.Min(SaleDM, 1); }
                    }
                    break;
                case 51:
                    Type = "Spices";
                    Tons = Roll(1, popMod) * 10;
                    BasePrice = 6000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("de")) { PurchaseDM = 2; }
                        if (code.Equals("hi")) { SaleDM = Math.Max(SaleDM, 2); }
                        if (code.Equals("ri")) { SaleDM = Math.Max(SaleDM, 3); }
                        if (code.Equals("po")) { SaleDM = Math.Max(SaleDM, 3); }
                    }
                    break;
                case 52:
                    Type = "Textiles";
                    Tons = Roll(1, popMod) * 20;
                    BasePrice = 3000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("ag")) { PurchaseDM = 7; }
                        if (code.Equals("hi")) { SaleDM = Math.Max(SaleDM, 3); }
                        if (code.Equals("na")) { SaleDM = Math.Max(SaleDM, 2); }
                    }
                    break;
                case 53:
                    Type = "Uncommon Ore";
                    Tons = Roll(1, popMod) * 20;
                    BasePrice = 5000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("as")) { PurchaseDM = 4; }
                        if (code.Equals("in")) { SaleDM = Math.Max(SaleDM, 3); }
                        if (code.Equals("ni")) { SaleDM = Math.Max(SaleDM, 1); }
                    }
                    break;
                case 54:
                    Type = "Uncommon Raw Materials";
                    Tons = Roll(1, popMod) * 10;
                    BasePrice = 20000;
                    foreach (string code in availCodes)
                    {
                        if (code.Equals("ag")) { PurchaseDM = Math.Max(PurchaseDM, 2); }
                        if (code.Equals("wa")) { PurchaseDM = Math.Max(PurchaseDM, 1); }
                        if (code.Equals("in")) { SaleDM = Math.Max(SaleDM, 2); }
                        if (code.Equals("ht")) { SaleDM = Math.Max(SaleDM, 1); }
                    }
                    break;
                case 55:
                    Type = "Wood";
                    Tons = Roll(1, popMod) * 20;
                    BasePrice = 1000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("ag")) { PurchaseDM = 6; }
                        if (code.Equals("ri")) { SaleDM = Math.Max(SaleDM, 2); }
                        if (code.Equals("in")) { SaleDM = Math.Max(SaleDM, 1); }
                    }
                    break;
                case 56:
                    Type = "Vehicles";
                    Tons = Roll(1, popMod) * 10;
                    BasePrice = 15000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("in")) { PurchaseDM = Math.Max(PurchaseDM, 2); }
                        if (code.Equals("ht")) { PurchaseDM = Math.Max(PurchaseDM, 1); }
                        if (code.Equals("ni")) { SaleDM = Math.Max(SaleDM, 2); }
                        if (code.Equals("hi")) { SaleDM = Math.Max(SaleDM, 1); }
                    }
                    break;
                case 61:
                    Type = "Illegal Biochemicals";
                    Tons = Roll(1, popMod) * 5;
                    BasePrice = 50000;
                    foreach (string code in availCodes)
                    {
                        if (code.Equals("wa")) { PurchaseDM = 2; }
                        if (code.Equals("in")) { SaleDM = 6; }
                    }
                    break;
                case 62:
                    Type = "Cybernetic, Illegal";
                    Tons = Roll(1, popMod);
                    BasePrice = 250000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("ht")) { PurchaseDM = 1; }
                        if (code.Equals("as")) { SaleDM = Math.Max(SaleDM, 4); }
                        if (code.Equals("ic")) { SaleDM = Math.Max(SaleDM, 4); }
                        if (code.Equals("ri")) { SaleDM = Math.Max(SaleDM, 8); }
                        if (code.Equals("amb")) { SaleDM = Math.Max(SaleDM, 6); }
                        if (code.Equals("red")) { SaleDM = Math.Max(SaleDM, 6); }
                    }
                    break;
                case 63:
                    Type = "Drugs, Illegal";
                    Tons = Roll(1, popMod);
                    BasePrice = 100000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("as")) { PurchaseDM = 1; }
                        if (code.Equals("de")) { PurchaseDM = 1; }
                        if (code.Equals("ga")) { PurchaseDM = 1; }
                        if (code.Equals("wa")) { PurchaseDM = 1; }
                        if (code.Equals("ri")) { SaleDM = 6; }
                        if (code.Equals("hi")) { SaleDM = 6; }
                    }
                    break;
                case 64:
                    Type = "Luxuries, Illegal";
                    Tons = Roll(1, popMod);
                    BasePrice = 50000;
                    foreach(string code in availCodes)
                    {
                        if (code.Equals("ag")) { PurchaseDM = Math.Max(PurchaseDM, 2); }
                        if (code.Equals("wa")) { PurchaseDM = Math.Max(PurchaseDM, 1); }
                        if (code.Equals("ri")) { SaleDM = Math.Max(SaleDM, 6); }
                        if (code.Equals("hi")) { SaleDM = Math.Max(SaleDM, 4); }
                    }
                    break;
                case 65:
                    Type = "Weapons, Illegal";
                    Tons = Roll(1, popMod) * 5;
                    BasePrice = 150000;
                    foreach(string code in availCodes )
                    {
                        if (code.Equals("ht")) { PurchaseDM = 2; }
                        if (code.Equals("po")) { SaleDM = Math.Max(SaleDM, 6); }
                        if (code.Equals("amb")) { SaleDM = Math.Max(SaleDM, 8); }
                        if (code.Equals("red")) { SaleDM = Math.Max(SaleDM, 10); }
                    }
                    break;
                case 66:
                    Type = "Exotics - Special";
                    Tons = 0;
                    BasePrice = 0;
                    break;
            }

        }

        private static int Roll(int numRolls = 1,int popMod=0)
        {
            int roll = 0;
            Random rand = new Random();
            for (int i = 0; i < numRolls; i++)
            {
                roll += (rand.Next(1, 7));
            }
            roll += popMod; 
            return Math.Max(roll,0);
        }

        public string[] GridFormat()
        {
            return [
                this.Key.ToString(), 
                this.Type, 
                this.Tons.ToString(),
                this.BasePrice.ToString("N"), 
                this.PurchaseDM.ToString(), 
                this.SaleDM.ToString()
                ];
        }

    }


}
