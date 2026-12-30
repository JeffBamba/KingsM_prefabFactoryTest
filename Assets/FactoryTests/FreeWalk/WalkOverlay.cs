using UnityEngine;

namespace Kings.Factory.FreeWalk
{
    // Test UI stays outside the ambient artwork. Drawing and picking share the 1280x720 gate.
    internal sealed class WalkOverlay : System.IDisposable
    {
        public static readonly Rect Help=new Rect(1111,19,147,36);
        public static readonly Rect Stand=new Rect(492,610,296,62);
        public static readonly Rect Panel=new Rect(304,438,672,239);
        public static readonly Rect Choice=new Rect(340,600,378,48);
        public static readonly Rect Close=new Rect(735,600,206,48);
        // A persistent conversation panel, never a movement target. Same hit rects as painting.
        static readonly Rect HallPanel=new Rect(932,93,328,545);
        static readonly HallCommand[] HallChoices={HallCommand.Host,HallCommand.Letter,HallCommand.Eavesdrop,
            HallCommand.Guests,HallCommand.Musician,HallCommand.BackRoom,HallCommand.Exit};
        static Rect HallButton(int index)=>new Rect(946,279+index*48,300,42);
        public static HallCommand HallHit(Vector2 pointer)
        {
            for(int i=0;i<HallChoices.Length;i++)
                if(HallButton(i).Contains(pointer))return HallChoices[i];
            return HallCommand.None;
        }
        static readonly Color Ink=new Color(.028f,.068f,.085f,.97f);
        static readonly Color Gold=new Color(.95f,.77f,.41f);
        static readonly Color Brass=new Color(.54f,.34f,.13f);
        static readonly Color Ivory=new Color(1,.943f,.806f);
        static readonly Color Green=new Color(.06f,.24f,.16f,.99f);
        static readonly Color Wine=new Color(.33f,.068f,.04f,.99f);
        static readonly Color Dim=new Color(.01f,.018f,.018f,.44f);
        Font face;
        GUIStyle title,line,small,caption;
        static readonly string[] Names={"Georgia","Cambria","Liberation Serif","DejaVu Serif","Times New Roman"};
        public static Rect Prompt(Place p)
        {
            float x=Mathf.Clamp(p.MarkX/3,170,1110);
            float y=p.Id==ActionId.Street ? 584 : p.Id==ActionId.Table ? 227 : Mathf.Clamp(p.MarkY/3-152,84,504);
            return new Rect(x-157,y,314,63);
        }
        public static Rect Badge(Place p)
        {
            float y=p.Id==ActionId.Street ? 625 : p.MarkY/3-87;
            return new Rect(p.MarkX/3-20,y-20,40,40);
        }
        GUIStyle Style(int size,Color color,bool bold)
        {
            var s=new GUIStyle(GUI.skin.label)
            {
                alignment=TextAnchor.MiddleCenter,fontSize=size,
                fontStyle=bold ? FontStyle.Bold : FontStyle.Normal,wordWrap=true,
                padding=new RectOffset(0,0,0,0)
            };
            if (face) s.font=face;
            s.normal.textColor=color;
            return s;
        }
        void Styles()
        {
            if (title!=null) return;
            face=Font.CreateDynamicFontFromOSFont(Names,26);
            title=Style(25,Gold,true);line=Style(19,Ivory,false);
            small=Style(17,Ivory,true);caption=Style(15,Gold,true);
        }
        public void Dispose()
        {
            if (face) Object.Destroy(face);
        }
        static void Fill(Rect area,Color color)
        {
            var prior=GUI.color;
            GUI.color=color;
            GUI.DrawTexture(area,Texture2D.whiteTexture);
            GUI.color=prior;
        }
        static Rect Inset(Rect r,int n) => new Rect(r.x+n,r.y+n,r.width-2*n,r.height-2*n);
        static void Diamond(float x,float y,float edge,Color c)
        {
            var m=GUI.matrix;
            GUIUtility.RotateAroundPivot(45,new Vector2(x,y));
            Fill(new Rect(x-edge*.5f,y-edge*.5f,edge,edge),c);
            GUI.matrix=m;
        }
        static void Plaque(Rect r,Color color)
        {
            Fill(new Rect(r.x+1,r.y+4,r.width,r.height),Dim);
            Fill(r,Ink);Fill(Inset(r,1),Brass);Fill(Inset(r,2),Gold);Fill(Inset(r,3),color);
            Diamond(r.x+3,r.center.y,7,Gold);Diamond(r.xMax-3,r.center.y,7,Gold);
        }
        void Button(Rect r,string text,Vector2 pointer,bool primary=false)
        {
            Plaque(r,r.Contains(pointer) ? Wine : primary ? Green : Ink);
            GUI.Label(r,text,small);
        }
        void PromptFor(Rect r,string name,Vector2 pointer)
        {
            Plaque(r,r.Contains(pointer) ? Green : Ink);
            GUI.Label(new Rect(r.x+6,r.y+5,r.width-12,27),name,small);
            GUI.Label(new Rect(r.x+6,r.y+30,r.width-12,24),"Premi E per interagire",caption);
        }
        void Marks(WalkTrial trial,Vector2 pointer,float time)
        {
            var near=trial.Nearby;
            var over=trial.Map.Hit(pointer.x*3,pointer.y*3);
            foreach (var p in trial.Map.Places)
            {
                var rect=Badge(p);
                if (p.Id==near.Id) continue;
                bool focus=rect.Contains(pointer)||over.Id==p.Id;
                var c=rect.center;
                Diamond(c.x,c.y,focus ? 21 : 14,Ink);
                Diamond(c.x,c.y,focus ? 17 : 11,Gold);
                Diamond(c.x,c.y,focus ? 12 : 7,focus ? Green : Ink);
                if (focus)
                {
                    float x=Mathf.Clamp(c.x,145,1135);
                    float y=c.y+(p.Id==ActionId.Street ? 23 : -59);
                    Rect r=new Rect(x-133,y,266,34);
                    Plaque(r,Ink);GUI.Label(r,p.Name,caption);
                }
            }
            if (trial.WalkingTo && !trial.Entering)
            {
                float x=trial.DestinationX/3,y=trial.DestinationY/3;
                float side=11+2*Mathf.Sin(7*time);
                Diamond(x,y,side+3,Ink);Diamond(x,y,side,Gold);Diamond(x,y,side-4,Green);
            }
            if (near.Id!=ActionId.None) PromptFor(Prompt(near),near.Name,pointer);
        }
        void Dialogue(WalkTrial trial,Vector2 pointer)
        {
            bool tessa=trial.Selected.Id==ActionId.Tessa;
            string heading="",message="";
            switch (trial.Selected.Id)
            {
                case ActionId.Tessa:
                    heading="Tessa  ·  Ostessa";
                    message=trial.Received ?
                        "«Conserva il foglio. Riconoscerai il sigillo anche al buio.»" :
                        "«Cerchi notizie del carro? Ho tenuto da parte una pergamena per te.»";
                    break;
                case ActionId.Paper:
                    heading="Il Gazzettino";
                    message="Giovedì, terza settimana\nUna botte si è rovesciata nella piazza del Pozzo. Tessa ne sa di più.";
                    break;
                case ActionId.Musician:
                    heading="Il menestrello";
                    message="Il menestrello accenna un sorriso e riprende a suonare davanti al fuoco.";
                    break;
                case ActionId.Rear:
                case ActionId.BackRoom:
                    heading="Retrobottega";message="Sotterfugio  ·  In sviluppo";break;
            }
            Plaque(Panel,Ink);
            GUI.Label(new Rect(324,459,632,39),heading,title);
            Fill(new Rect(438,505,404,1),Brass);
            GUI.Label(new Rect(342,512,596,79),message,line);
            if (tessa) Button(Choice,trial.Received ? "Rivedi lo scambio   ·   E" : "Chiedi la pergamena   ·   E",pointer,true);
            Button(Close,"Chiudi   ·   Esc",pointer);
        }
        void HallDialogue(WalkTrial trial,Vector2 pointer)
        {
            string heading="Tessa · Ostessa",message="«Benvenuto, mercante! Accomodati. Che cosa posso offrirti?»";
            string status="";
            switch(trial.HallSelection)
            {
                case HallCommand.Letter:
                    message=trial.Received ? "«Conserva il foglio. Riconoscerai il sigillo anche al buio.»" :
                        "«Ho tenuto da parte una pergamena per te.»";
                    break;
                case HallCommand.Eavesdrop:
                    heading="Il tavolo · In ascolto";
                    message="Il Mercante si accomoda al tavolo per ascoltare gli avventori.";
                    break;
                case HallCommand.Guests:
                    heading="Gli avventori";
                    message="Il Mercante si unisce agli avventori per conversare.";
                    break;
                case HallCommand.Musician:
                    heading="Il menestrello";
                    message="«Accomodati accanto al fuoco, amico.»";
                    break;
                case HallCommand.BackRoom:
                    heading="Retrobottega";message="Sotterfugio · In sviluppo";break;
                case HallCommand.Exit:
                    message="«Buona fortuna, mercante. A presto!»";break;
            }
            if(trial.HallQueued)status="Il Mercante conclude il gesto in corso.";
            else if(trial.Mode==Phase.Letter)status=trial.Time>=WalkTrial.ExchangeAt ?
                "Pergamena ricevuta" : "Tessa apre la pergamena";
            else if(trial.WalkingTo)status=trial.Entering && trial.HallSelection==HallCommand.Host ?
                "Il Mercante entra nella sala." : "Il Mercante si avvicina.";
            else if(trial.Mode==Phase.Sit || trial.Mode==Phase.Rise)status="Il Mercante cambia posizione.";
            else if(trial.Mode==Phase.Seated)status="Seduto al tavolo.";
            Plaque(HallPanel,Ink);
            GUI.Label(new Rect(944,104,304,38),heading,title);
            Fill(new Rect(958,148,276,1),Brass);
            GUI.Label(new Rect(953,153,286,80),message,line);
            GUI.Label(new Rect(948,235,296,37),status,caption);
            for(int i=0;i<HallChoices.Length;i++)
            {
                var choice=HallChoices[i];
                string label;
                switch(choice)
                {
                    case HallCommand.Host: label="Parla con Tessa";break;
                    case HallCommand.Letter: label=trial.Received ? "Rivedi la pergamena" : "Chiedi la pergamena";break;
                    case HallCommand.Eavesdrop: label="Siediti da solo · Origlia";break;
                    case HallCommand.Guests: label="Siediti con gli avventori";break;
                    case HallCommand.Musician: label="Ascolta il menestrello";break;
                    case HallCommand.BackRoom: label="Retrobottega";break;
                    default: label="Torna alla facciata";break;
                }
                Button(HallButton(i),label,pointer,choice==trial.HallSelection);
            }
        }
        void HelpPage(bool revised,bool hall)
        {
            Fill(new Rect(0,0,1280,720),Dim);
            Plaque(new Rect(305,144,670,414),Ink);
            GUI.Label(new Rect(323,174,634,43),hall ? "Taverna · Regia delle azioni" : "Muoversi nella Cittadella",title);
            GUI.Label(new Rect(345,225,590,225),
                hall ? "Tessa ti accoglie mentre il Mercante entra. Scegli subito un'azione nel dialogo.\n\nIl Mercante raggiunge automaticamente il punto scelto; nuove scelte aggiornano il percorso.\n\nPer uscire scegli Torna alla facciata." :
                "WASD o frecce per le otto direzioni. Clic per camminare.\n"+
                "Clicca un rombo lontano per avvicinarti.\n\n"+
                "Quando compare il nome, premi E oppure clicca il suggerimento per interagire.\n\n"+
                "Per uscire dalla sala raggiungi il rombo in basso al centro.",line);
            GUI.Label(new Rect(312,451,656,30),"H   Indicatori     ·     L   Luci     ·     Spazio   Pausa     ·     R   Ricomincia",caption);
            if(revised)GUI.Label(new Rect(317,478,646,25),"F2   Confronta il Mercante 3D e la versione dipinta",small);
            GUI.Label(new Rect(317,502,646,27),revised && !hall ? "Da fermo     1   Sguardo     2   Documento     3   Pipa     ·     F1   Riprendi" : "F1, Esc o clic per riprendere",small);
        }

        public void Paint(WalkTrial trial,Vector2 offset,float scale,Vector2 pointer,
                          bool guide,bool hud,bool hint,float time,string version=null)
        {
            Styles();
            var old=GUI.matrix;
            if (offset.x>.01f)
            {
                Fill(new Rect(0,0,offset.x,Screen.height),Color.black);
                Fill(new Rect(Screen.width-offset.x,0,offset.x,Screen.height),Color.black);
            }
            if (offset.y>.01f)
            {
                Fill(new Rect(0,0,Screen.width,offset.y),Color.black);
                Fill(new Rect(0,Screen.height-offset.y,Screen.width,offset.y),Color.black);
            }
            GUI.matrix=Matrix4x4.TRS(offset,Quaternion.identity,new Vector3(scale,scale,1));
            if (hud)
            {
                Rect location=new Rect(22,19,251,36);
                Plaque(location,Ink);GUI.Label(location,trial.Map.Name,small);
                if(version!=null)
                {
                    var badge=new Rect(282,19,164,36);
                    Plaque(badge,Ink);GUI.Label(badge,version,small);
                }
                Button(Help,"Comandi   ·   F1",pointer);
                if (trial.Mode==Phase.Free && !trial.DirectedHall)
                {
                    Marks(trial,pointer,time);
                    if (hint)
                    {
                        Rect r=new Rect(346,666,588,36);
                        Plaque(r,Ink);GUI.Label(r,"WASD, frecce o clic per muoverti     ·     E per interagire da vicino",caption);
                    }
                }
                if (trial.Mode==Phase.Letter && !trial.DirectedHall)
                {
                    Rect r=new Rect(481,636,318,40);
                    Plaque(r,Ink);GUI.Label(r,trial.Time>=WalkTrial.ExchangeAt ? "Pergamena ricevuta" : "Tessa apre la pergamena",small);
                }
            }
            if (!trial.DirectedHall)
            {
                if (trial.Mode==Phase.Seated) PromptFor(Stand,"Alzati dal tavolo",pointer);
                if (trial.Mode==Phase.Panel) Dialogue(trial,pointer);
            }
            if (trial.Fade>0) Fill(new Rect(0,0,1280,720),new Color(0,0,0,trial.Fade));
            // No arrival gate or cutscene: the whole dialogue is visible before the first step.
            if(trial.DirectedHall)HallDialogue(trial,pointer);
            if (guide) HelpPage(trial.Profile!=null,trial.DirectedHall);
            else if (trial.Paused)
            {
                Fill(new Rect(0,0,1280,720),Dim);
                Rect r=new Rect(430,331,420,58);
                Plaque(r,Ink);GUI.Label(r,"Pausa   ·   Spazio o clic per riprendere",small);
            }
            GUI.matrix=old;
        }
    }
}
