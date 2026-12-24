using System;

namespace Kings.B17
{
    // Deliberately local. None of the pilot's choices touch a King's Merchant save.
    public sealed class TavernSession
    {
        public enum Sheet { None, Gazette, Map, BackRoom, Minstrel, Ledger, Help }
        public readonly string[] Names = { "Tessa", "Alda", "Bortolo", "Nerio" };
        public readonly string[] Roles = { "Ostessa", "Garzona", "Carrettiere", "Servitore di corte" };
        public readonly int[] Trust = { 42, 35, 28, 24 };
        public readonly string[] Greetings = {
            "Appoggia pure il mantello. Il tavolo è asciutto, l’ho pulito adesso.",
            "Hai visto chi ha portato le ultime botti? Non era il solito carretto.",
            "Il ponte è chiuso. Stasera i carri entrano dalla porta a nord.",
            "Alla corte manca vino. Ma chi te l’ha detto, io o il Gazzettino?"
        };
        static readonly string[] Topics = {
            "Hai letto «Il vino nella fontana»?", "Chi guidava il carro?", "Quanto dura la deviazione?", "Cosa ordinano a corte?"
        };
        static readonly string[] Answers = {
            "Leggi qui. La prima botte è arrivata dalla porta a nord, prima dell’alba.",
            "Una ragazza col mantello rosso. Ha lasciato questa nota al banco.",
            "Una campana, forse due. Prima di partire chiedi a Tessa il suo foglio.",
            "Vino speziato per il banchetto. Tessa conserva una copia dell’ordine."
        };
        static readonly string[] Chatter = {
            "Bortolo sa quali strade sono aperte. Lo trovi al tavolo vicino alla finestra.",
            "Il gatto non si sposta dal fuoco. Tranne quando arriva il pesce.",
            "Se aspetti la fine della canzone, ti offro un giro.",
            "A corte ascoltano il menestrello più volentieri dei consiglieri."
        };

        readonly bool[] heard = new bool[4];
        public int Person { get; private set; }
        public bool Seated { get; private set; }
        public int Minutes { get; private set; } = 19*60 + 20;
        public int DaysPassed { get; private set; }
        public string Weekday => new[]{"Giovedì","Venerdì","Sabato","Domenica","Lunedì","Martedì","Mercoledì"}[DaysPassed%7];
        public bool NewGazette { get; private set; } = true;
        public Sheet Panel { get; private set; }
        public string Line { get; private set; }
        public bool InDialogue => Person >= 0;
        public bool HasLetter => heard[0];
        public string Topic => heard[Person] ? "Ripeti la voce" : Topics[Person];
        public string TimeLabel => string.Format("{0:00}:{1:00}", Minutes/60, Minutes%60);
        public string Notice { get; private set; } = "";
        public int Revision { get; private set; }

        public event Action<bool> PoseRequested;

        public TavernSession() { Talk(0, false); }

        public void Talk(int person, bool sit = true)
        {
            if (person < 0 || person >= Names.Length) throw new ArgumentOutOfRangeException(nameof(person));
            Panel = Sheet.None;
            Person = person;
            Seated = sit;
            Line = Greetings[person];
            Notice = "";
            Revision++;
            PoseRequested?.Invoke(sit);
        }

        public void Stand()
        {
            Person = -1;
            Seated = false;
            Panel = Sheet.None;
            Notice = "";
            Revision++;
            PoseRequested?.Invoke(false);
        }

        // A true result cues the transfer shot. The favour can be earned once per person.
        public bool Choose(int option)
        {
            if (!InDialogue || Panel != Sheet.None) return false;
            if (option == 2) { Stand(); return false; }
            if (option != 0 && option != 1) return false;
            bool letter = option == 0 && Person == 0;
            Line = option == 0 ? Answers[Person] : Chatter[Person];
            Notice = "";
            if (option == 0 && !heard[Person])
            {
                heard[Person] = true;
                Trust[Person] = Math.Min(100, Trust[Person] + 2);
                Notice = letter ? "Pergamena ricevuta   ·   Fiducia +2" : "Voce raccolta   ·   Fiducia +2";
            }
            if (letter) Seated = false;
            Revision++;
            return letter;
        }

        public void Open(Sheet panel)
        {
            Panel = panel;
            if (panel == Sheet.Gazette) NewGazette = false;
            Revision++;
        }

        public void Back()
        {
            if (Panel != Sheet.None) Open(Sheet.None);
            else Stand();
        }

        public void Advance()
        {
            Stand();
            Minutes += 20;
            if (Minutes >= 24*60)
            {
                Minutes = 6*60;
                DaysPassed++;
                NewGazette = true;
                Notice = "La sala riapre alle sei.";
            }
            else Notice = "Sono passati venti minuti.";
        }
    }
}
