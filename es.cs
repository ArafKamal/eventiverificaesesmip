namespace VerificaPreparazione2
{
    internal class Program
    {
        internal class PagamentoEventArgs : EventArgs
        {
            public decimal Importo { get; }
            public bool Riuscito { get; }
            public string Dettaglio { get; }

            public PagamentoEventArgs(decimal importo, bool riuscito, string dettaglio)
            {
                Importo = importo;
                Riuscito = riuscito;
                Dettaglio = dettaglio;
            }
        }

        internal abstract class MetodoPagamento
        {
            private string _intestato;
            public string Intestato
            {
                get { return _intestato; }
                set
                {
                    if (value.Length < 1) throw new ArgumentException("Errore");
                    _intestato = value;
                }
            }
            public MetodoPagamento(string intestatario)
            {
                Intestato = intestatario;
            }
            public abstract void Paga(decimal importo);

            public event EventHandler<PagamentoEventArgs>? PagamentoElaborato;

            public void OnPagamentoElaborato(decimal importo, bool riuscito, string dettaglio)
            {
                PagamentoElaborato?.Invoke(this, new PagamentoEventArgs(importo, riuscito, dettaglio));
            }
        }

        internal class CartaDiCredito : MetodoPagamento, IRimborsabile
        {
            private decimal _plafond;
            public decimal Plafond
            {
                get { return _plafond; }
                set
                {
                    if (value < 0) throw new ArgumentException("Errore");
                    _plafond = value;
                }
            }
            public CartaDiCredito(string intestatario, decimal plafond) : base(intestatario)
            {
                Plafond = plafond;
            }

            public override void Paga(decimal importo)
            {
                if (Plafond - importo < 0) { OnPagamentoElaborato(importo, false, "Importo troppo elevato"); return; }
                OnPagamentoElaborato(importo, true, "Importo correttamente pagato"); Plafond -= importo;
            }
            public void Rimborsa(decimal importo)
            {
                if (importo < 0) { OnPagamentoElaborato(importo, false, "Valore del rimborso negativo"); return; }
                OnPagamentoElaborato(importo, true, "Rimborso riuscito"); Plafond += importo;
            }
        }

        internal class BuonoRegalo : MetodoPagamento
        {
            private decimal _saldo;
            public decimal Saldo
            {
                get { return _saldo; }
                set
                {
                    if (value < 0) throw new ArgumentException("Errore");
                    _saldo = value;
                }
            }

            public BuonoRegalo(string intestatario, decimal saldo) : base(intestatario)
            {
                Saldo = saldo;
            }
            public override void Paga(decimal importo)
            {
                if (Saldo - importo < 0) { OnPagamentoElaborato(importo, false, "Importo troppo elevato"); return; }
                OnPagamentoElaborato(importo, true, "Importo correttamente pagato"); Saldo -= importo;
            }
        }

        internal interface IRimborsabile
        {
            public void Rimborsa(decimal importo);
        }


        static void Osservatore(object? sender, PagamentoEventArgs e)
        {
            Console.WriteLine(e.Dettaglio);
        }

        static void Main(string[] args)
        {
            CartaDiCredito carta = new CartaDiCredito("kaf", 100);
            carta.PagamentoElaborato += Osservatore;

            carta.Paga(4000);
            carta.Paga(60);
            carta.Rimborsa(-400);
            carta.Rimborsa(260);
            carta.Paga(300);
        }

    }
}
