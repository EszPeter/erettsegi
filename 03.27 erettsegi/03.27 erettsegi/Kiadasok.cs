using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03._27_erettsegi
{
    internal class Kiadasok
    {
        int kiadasEv;
        int kiadasNegyedEv;
        string eredete, leiras;
        int peldanySzam;

        public Kiadasok(int kiadasEv, int kiadasNegyedEv, string eredete, string leiras, int peldanySzam)
        {
            this.kiadasEv = kiadasEv;
            this.kiadasNegyedEv = kiadasNegyedEv;
            this.eredete = eredete;
            this.leiras = leiras;
            this.peldanySzam = peldanySzam;
        }

        public int KiadasEv { get => this.kiadasEv;}
        public int KiadasNegyedEv { get => this.kiadasNegyedEv; }
        public string Eredete { get => this.eredete; }
        public string Leiras { get => this.leiras; }
        public int PeldanySzam { get => this.peldanySzam; }

        public override string? ToString()
        {
            return $"{this.kiadasEv} {this.kiadasNegyedEv} {this.eredete} {this.leiras} {this.peldanySzam}";
        }
    }
}
