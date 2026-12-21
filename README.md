        // classe evento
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

        // classe padre
        public event EventHandler<PagamentoEventArgs>? PagamentoElaborato;
        protected virtual void OnPagamentoElaborato(decimal importo, bool riuscito, string dettaglio)
        {
            PagamentoElaborato?.Invoke(this, new PagamentoEventArgs(importo, riuscito, dettaglio));
        }

        // classe figlio negli errori, oppure andato bene, dipende es
        OnPagamentoElaborato(importo, true, "Importo correttamente pagato");


        // nel program.cs
        static void Osservatore(object? sender, PagamentoEventArgs e)
        {
            Console.WriteLine(e.Dettaglio);
        }

        // nell' oggetto del main
        carta.PagamentoElaborato += Osservatore; // aggiungere
        carta.PagamentoElaborato -= Osservatore; // togliere
