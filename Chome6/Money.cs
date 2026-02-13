using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chome6
{
    class Money
    {
        public long Hryvnia { get; private set; }
        public int Kopiyka { get; private set; }

        public Money(long hryvnia, int kopiyka)
        {
            Hryvnia = hryvnia;
            Kopiyka = kopiyka;
            Normalize();
        }

        private void Normalize()
        {
            if (Kopiyka >= 100)
            {
                Hryvnia += Kopiyka / 100;
                Kopiyka %= 100;
            }
            else if (Kopiyka < 0)
            {
                long need = (Math.Abs(Kopiyka) + 99) / 100;
                Hryvnia -= need;
                Kopiyka += (int)(need * 100);
            }

            if (Hryvnia < 0 || (Hryvnia == 0 && Kopiyka < 0))
            {
                throw new BankruptException("Банкрут! Від'ємна сума грошей.");
            }
        }

        public static Money operator +(Money a, Money b)
        {
            return new Money(a.Hryvnia + b.Hryvnia, a.Kopiyka + b.Kopiyka);
        }

        public static Money operator -(Money a, Money b)
        {
            return new Money(a.Hryvnia - b.Hryvnia, a.Kopiyka - b.Kopiyka);
        }

        public static Money operator /(Money m, int n)
        {
            if (n == 0) throw new BankruptException("Ділення на нуль!");

            long total = m.Hryvnia * 100 + m.Kopiyka;
            long result = total / n;

            return new Money(result / 100, (int)(result % 100));
        }

        public static Money operator *(Money m, int n)
        {
            long total = m.Hryvnia * 100 + m.Kopiyka;
            long result = total * n;

            return new Money(result / 100, (int)(result % 100));
        }
        public static Money operator ++(Money m)
        {
            return new Money(m.Hryvnia, m.Kopiyka + 1);
        }

        public static Money operator --(Money m)
        {
            return new Money(m.Hryvnia, m.Kopiyka - 1);
        }

        public static bool operator <(Money a, Money b)
        {
            if (a.Hryvnia != b.Hryvnia) return a.Hryvnia < b.Hryvnia;
            return a.Kopiyka < b.Kopiyka;
        }

        public static bool operator >(Money a, Money b)
        {
            return b < a;
        }

        public static bool operator ==(Money a, Money b)
        {
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
            return a.Hryvnia == b.Hryvnia && a.Kopiyka == b.Kopiyka;
        }

        public static bool operator !=(Money a, Money b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Money)) return false;
            Money m = (Money)obj;
            return this == m;
        }

        public override int GetHashCode()
        {
            return (Hryvnia + " " + Kopiyka).GetHashCode();
        }

        public override string ToString()
        {
            return $"{Hryvnia},{Kopiyka:D2} грн";
        }
    }
}
