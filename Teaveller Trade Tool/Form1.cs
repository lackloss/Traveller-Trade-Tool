namespace Teaveller_Trade_Tool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            output.Rows.Clear();
            List<TradeGood> goods = new List<TradeGood>();
            List<string> codes = getAvailCodes();
            int popMod = 0;
            switch (population.Value)
            {
                case 0:
                    popMod = -6;
                    break;
                case 1:
                    popMod = -5;
                    break;
                case 2:
                    popMod = -4;
                    break;
                case 3:
                    popMod = -3;
                    break;
                case 9:
                case 10:
                case 11:
                case 12:
                case 13:
                case 14:
                case 15:
                    popMod = 3;
                    break;
            }

            if (SaleMode.Checked)
            {
                for (int i = 1; i < 7; i++)
                {
                    for (int j = 1; j < 7; j++)
                    {
                        int num = i * 10 + j;
                        goods.Add(new TradeGood(num, codes, popMod));
                    }
                }
            } else
            {
                goods.Add(new TradeGood(11, codes, popMod));
                goods.Add(new TradeGood(12, codes, popMod));
                goods.Add(new TradeGood(13, codes, popMod));
                goods.Add(new TradeGood(14, codes, popMod));
                goods.Add(new TradeGood(15, codes, popMod));
                goods.Add(new TradeGood(16, codes, popMod));
                if (In.Checked || Ht.Checked)
                {
                    goods.Add(new TradeGood(21, codes, popMod));
                    goods.Add(new TradeGood(22, codes, popMod));
                    goods.Add(new TradeGood(23, codes, popMod));
                    goods.Add(new TradeGood(24, codes, popMod));
                    goods.Add(new TradeGood(25, codes, popMod));
                }
                if (Ag.Checked || Wa.Checked)
                {
                    goods.Add(new TradeGood(26, codes, popMod));
                }
                if (As.Checked || De.Checked || Ic.Checked)
                {
                    goods.Add(new TradeGood(31, codes, popMod));
                }
                if (Ht.Checked)
                {
                    goods.Add(new TradeGood(32, codes, popMod));
                }
                if (Ag.Checked || Ga.Checked)
                {
                    goods.Add(new TradeGood(33, codes, popMod));
                }
                if (Ag.Checked || Ga.Checked || Wa.Checked)
                {
                    goods.Add(new TradeGood(34, codes, popMod));
                }
                if (Hi.Checked)
                {
                    goods.Add(new TradeGood(35, codes, popMod));
                }
                if (Hi.Checked || Ht.Checked)
                {
                    goods.Add(new TradeGood(36, codes, popMod));
                }
                if (De.Checked || Fl.Checked || Ic.Checked || Wa.Checked)
                {
                    goods.Add(new TradeGood(41, codes, popMod));
                }
                if (As.Checked || De.Checked || Hi.Checked || Wa.Checked)
                {
                    goods.Add(new TradeGood(42, codes, popMod));
                }
                if (In.Checked)
                {
                    goods.Add(new TradeGood(43, codes, popMod));
                }
                if (As.Checked || De.Checked || Ic.Checked || Fl.Checked)
                {
                    goods.Add(new TradeGood(44, codes, popMod));
                }
                if (As.Checked || De.Checked || Lo.Checked)
                {
                    goods.Add(new TradeGood(45, codes, popMod));
                }
                if (In.Checked) { goods.Add(new TradeGood(46, codes, popMod)); }
                if (Ga.Checked || De.Checked || Wa.Checked)
                {
                    goods.Add(new TradeGood(51, codes, popMod));
                }
                if (Ag.Checked || Ni.Checked)
                {
                    goods.Add(new TradeGood(52, codes, popMod));
                }
                if (As.Checked || Ic.Checked)
                {
                    goods.Add(new TradeGood(53, codes, popMod));
                }
                if (Ag.Checked || De.Checked || Wa.Checked)
                {
                    goods.Add(new TradeGood(54, codes, popMod));
                }
                if (Ag.Checked || Ga.Checked)
                {
                    goods.Add(new TradeGood(55, codes, popMod));
                }
                if (In.Checked || Ht.Checked)
                {
                    goods.Add(new TradeGood(56, codes, popMod));
                }
                if (blackMarketCheck.Checked)
                {
                    if (Ag.Checked || Wa.Checked)
                    {
                        goods.Add(new TradeGood(61, codes, popMod));
                    }
                    if (Ht.Checked)
                    {
                        goods.Add(new TradeGood(62, codes, popMod));
                    }
                    if (As.Checked || De.Checked || Hi.Checked || Wa.Checked)
                    {
                        goods.Add(new TradeGood(63, codes, popMod));
                    }
                    if (Ag.Checked || Ga.Checked || Wa.Checked)
                    {
                        goods.Add(new TradeGood(64, codes, popMod));
                    }
                    if (In.Checked || Ht.Checked)
                    {
                        goods.Add(new TradeGood(65, codes, popMod));
                    }
                }
            }

            int numExtra = Die(true);
            for (int i = 0; i < numExtra; i++)
            {
                TradeGood good = new TradeGood(Roll(), codes, popMod);
                bool found = false;
                foreach(TradeGood other in goods)
                {
                    if (other.Key == good.Key)
                    {
                        other.Tons += good.Tons;
                        found = true;
                    }
                }
                if (!found)
                {
                    goods.Add(good);
                }
            }
            goods.Sort((a, b) => a.Key - b.Key);

            foreach (TradeGood good in goods)
            {
                output.Rows.Add(good.GridFormat());
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Ag.Checked = false;
            As.Checked = false;
            Ba.Checked = false;
            De.Checked = false;
            Fl.Checked = false;
            Ga.Checked = false;
            Hi.Checked = false;
            Ht.Checked = false;
            Ic.Checked = false;
            In.Checked = false;
            Lo.Checked = false;
            Lt.Checked = false;
            Na.Checked = false;
            Ni.Checked = false;
            Po.Checked = false;
            Ri.Checked = false;
            Va.Checked = false;
            Wa.Checked = false;
            Amb.Checked = false;
            Red.Checked = false;
            blackMarketCheck.Checked = false;
            population.Value = 0;
            output.Rows.Clear();
        }

        private int Roll()
        {
            bool blackMarket = blackMarketCheck.Checked;
            return (Die(blackMarket) * 10 + Die());
        }
        private int Die(bool blackMarket = false)
        {
            if (blackMarket) { return new Random().Next(1, 7); }
            return new Random().Next(1, 6);
        }

        private List<string> getAvailCodes()
        {
            List<string> codes = new List<string>();
            if (Ag.Checked) { codes.Add("ag"); }
            if (As.Checked) { codes.Add("as"); }
            if (Ba.Checked) { codes.Add("ba"); }
            if (De.Checked) { codes.Add("de"); }
            if (Fl.Checked) { codes.Add("fl"); }
            if (Ga.Checked) { codes.Add("ga"); }
            if (Hi.Checked) { codes.Add("hi"); }
            if (Ht.Checked) { codes.Add("ht"); }
            if (Ic.Checked) { codes.Add("ic"); }
            if (In.Checked) { codes.Add("in"); }
            if (Lo.Checked) { codes.Add("lo"); }
            if (Lt.Checked) { codes.Add("lt"); }
            if (Na.Checked) { codes.Add("na"); }
            if (Ni.Checked) { codes.Add("ni"); }
            if (Po.Checked) { codes.Add("po"); }
            if (Ri.Checked) { codes.Add("ri"); }
            if (Va.Checked) { codes.Add("va"); }
            if (Wa.Checked) { codes.Add("wa"); }
            if (Amb.Checked) { codes.Add("amb"); }
            if (Red.Checked) { codes.Add("red"); }
            return codes;
        }
    }
}
