using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Sheet = Kings.B17.TavernSession.Sheet;
using Object = UnityEngine.Object;

namespace Kings.B17
{
    // One screen-space Canvas. The UI and the hit areas share the same 16:9 fit, including black bars.
    internal sealed class B17Hud : IDisposable
    {
        const float W=1340, H=W*9/16;
        static readonly Color Ink=RGB(59,31,16), Cream=RGB(255,235,187), Gold=RGB(228,179,93);
        static readonly Color Night=RGB(15,32,42), Edge=RGB(88,52,22), Wine=RGB(112,29,25);
        static readonly Color Muted=RGB(223,210,177);
        static Color RGB(byte r, byte g, byte b, byte a=255) => new Color32(r,g,b,a);

        readonly B17Director director;
        readonly Canvas canvas;
        readonly RectTransform root;
        readonly Material cutout;
        readonly Font font;
        readonly bool ownsFont;
        readonly List<Hit> hits = new List<Hit>();
        readonly RawImage[] bars = new RawImage[4];
        readonly RawImage backdrop, comparison;
        RectTransform dynamicRoot, hover, tip;
        Text tipText;
        TavernSession painted;
        int revision=-1;
        float scale=1;
        bool shown, compare, dialogue;

        struct Hit
        {
            public Rect area;
            public Action press;
            public string hint;
        }

        public B17Hud(B17Director d)
        {
            director=d;
            string[] installed=Font.GetOSInstalledFontNames();
            foreach (string name in new[]{"Georgia","Palatino Linotype","Liberation Serif","Times New Roman","DejaVu Serif"})
            {
                if (Array.IndexOf(installed,name)<0) continue;
                font=Font.CreateDynamicFontFromOSFont(name,30);
                if (font) { ownsFont=true; break; }
            }
            if (!font) font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var go=new GameObject("B17 · HUD",typeof(RectTransform),typeof(Canvas));
            go.hideFlags=HideFlags.DontSave;
            if (go.scene!=d.gameObject.scene) SceneManager.MoveGameObjectToScene(go,d.gameObject.scene);
            canvas=go.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=100;
            for (int i=0;i<bars.Length;++i) bars[i]=Fill(go.transform,"Banda",new Rect(),Color.black);
            root=Node(canvas.transform,"Taverna",new Rect(0,0,W,H));
            root.pivot=root.anchorMin=root.anchorMax=new Vector2(.5f,.5f);
            root.anchoredPosition=Vector2.zero;
            cutout=new Material(d.hudShader) { hideFlags=HideFlags.DontSave };
            cutout.SetTexture("_Cutout",d.hudMask);
            backdrop=Fill(root,"HUD · sagome originali",new Rect(0,0,W,H),Color.white,d.master);
            backdrop.material=cutout;
            comparison=Fill(root,"Master 4K",new Rect(0,0,W,H),Color.white,d.master);
            comparison.gameObject.SetActive(false);
            Resize();
        }

        public void Resize()
        {
            scale=Mathf.Max(.001f,Mathf.Min(Screen.width/W,Screen.height/H));
            canvas.scaleFactor=scale;
            float w=Screen.width/scale,h=Screen.height/scale;
            float dx=Mathf.Max(0,(w-W)/2),dy=Mathf.Max(0,(h-H)/2);
            Place(bars[0].rectTransform,new Rect(0,0,w,dy));
            Place(bars[1].rectTransform,new Rect(0,h-dy,w,dy));
            Place(bars[2].rectTransform,new Rect(0,0,dx,h));
            Place(bars[3].rectTransform,new Rect(w-dx,0,dx,h));
        }

        public Vector2 ToLayout(Vector2 pointer)
        {
            return new Vector2((pointer.x-Screen.width*.5f)/scale+W*.5f,
                (Screen.height*.5f-pointer.y)/scale+H*.5f);
        }

        static void Place(RectTransform r, Rect a)
        {
            r.pivot=r.anchorMin=r.anchorMax=new Vector2(0,1);
            r.anchoredPosition=new Vector2(a.x,-a.y);
            r.sizeDelta=a.size;
        }

        static RectTransform Node(Transform parent,string name,Rect a)
        {
            var n=new GameObject(name,typeof(RectTransform));
            var r=(RectTransform)n.transform;
            r.SetParent(parent,false);
            Place(r,a);
            return r;
        }

        static RawImage Fill(Transform parent,string name,Rect a,Color color,Texture texture=null)
        {
            var image=Node(parent,name,a).gameObject.AddComponent<RawImage>();
            image.raycastTarget=false;
            image.color=color;
            image.texture=texture ? texture : Texture2D.whiteTexture;
            return image;
        }

        Text Label(Transform parent,string message,Rect rect,int size,Color color,
            TextAnchor align=TextAnchor.MiddleCenter,bool bold=false)
        {
            var text=Node(parent,"Testo",rect).gameObject.AddComponent<Text>();
            text.font=font;
            text.raycastTarget=false;
            text.supportRichText=false;
            text.color=color;
            text.fontStyle=bold ? FontStyle.Bold : FontStyle.Normal;
            text.fontSize=size;
            text.resizeTextForBestFit=true;
            text.resizeTextMinSize=Math.Max(11,size-6);
            text.resizeTextMaxSize=size;
            text.alignment=align;
            text.text=message;
            return text;
        }

        void Piece(Rect target,Rect source)
        {
            var p=Fill(dynamicRoot,"Dettaglio",target,Color.white,director.master);
            p.uvRect=new Rect(source.x/W,1-source.yMax/H,source.width/W,source.height/H);
        }

        static Rect Inset(Rect r,float n) => new Rect(r.x+n,r.y+n,r.width-2*n,r.height-2*n);

        RectTransform Frame(Rect a, Color colour)
        {
            Fill(dynamicRoot,"Ombra",new Rect(a.x+2,a.y+4,a.width,a.height),RGB(12,5,0,160));
            Fill(dynamicRoot,"Ottone",a,Edge);
            Fill(dynamicRoot,"Filetto",Inset(a,1),Gold);
            Fill(dynamicRoot,"Bordo",Inset(a,3),Edge);
            return Fill(dynamicRoot,"Pannello",Inset(a,4),colour).rectTransform;
        }

        void Hot(Rect area, string hint, Action act) => hits.Add(new Hit{area=area,hint=hint,press=act});

        void Button(Rect a,string text,Action act,bool main=false)
        {
            Frame(a,main?Wine:RGB(19,47,63));
            Label(dynamicRoot,text,Inset(a,4),18,Cream,TextAnchor.MiddleCenter,true);
            Hot(a,null,act);
        }

        void Room(TavernSession s)
        {
            var ledger=Sheet.Ledger;
            Hot(new Rect(0,0,443,55),"Orario e risorse",()=>s.Open(ledger));
            Hot(new Rect(892,0,448,55),"Registro del mercante",()=>s.Open(ledger));
            Hot(new Rect(457,0,413,55),"Leggi il Gazzettino",()=>s.Open(Sheet.Gazette));
            Hot(new Rect(6,683,305,65),"Luoghi della Taverna",()=>s.Open(Sheet.Map));
            Hot(new Rect(508,685,313,62),"Avanza di 20 minuti",s.Advance);
            Hot(new Rect(955,686,376,61),"Apri il Gazzettino",()=>s.Open(Sheet.Gazette));
            Hot(new Rect(1183,202,154,80),"Entra nel retrobottega",()=>s.Open(Sheet.BackRoom));
            Hot(new Rect(385,274,58,66),"Ascolta il menestrello",()=>s.Open(Sheet.Minstrel));
            Hot(new Rect(202,366,80,95),"Ascolta il menestrello",()=>s.Open(Sheet.Minstrel));
            Hot(new Rect(973,250,86,80),"Siedi e parla con Tessa   ·   E",()=>s.Talk(0));
            Hot(new Rect(971,339,79,85),"Parla con Tessa",()=>s.Talk(0));
            if (!s.Seated)
            {
                Hot(new Rect(138,459,283,48),"Siedi al tavolo",()=>s.Talk(0));
                Hot(new Rect(777,442,61,64),"Siedi al tavolo",()=>s.Talk(0));
            }
            for (int i=1;i<=3;i++)
            {
                int person=i;
                int y=127+(i-1)*30;
                Hot(new Rect(38,y,341,29),"Siedi con "+s.Names[i],()=>s.Talk(person));
                if (s.Trust[i]!=new[]{42,35,28,24}[i])
                {
                    Fill(dynamicRoot,"Fiducia",new Rect(243,y+2,130,25),Night);
                    Label(dynamicRoot,"Fiducia "+s.Trust[i]+" · Siedi",new Rect(243,y+2,130,24),15,Gold,TextAnchor.MiddleRight,true);
                }
            }
            if (s.DaysPassed>0)
            {
                Fill(dynamicRoot,"Giorno",new Rect(224,6,73,37),Night);
                Label(dynamicRoot,"Sett. "+(3+(s.DaysPassed+3)/7)+"\n"+s.Weekday,new Rect(224,6,73,37),14,Cream,TextAnchor.MiddleCenter,true);
            }
            if (s.Minutes!=1160 || s.DaysPassed>0)
            {
                Fill(dynamicRoot,"Ora",new Rect(358,9,65,33),Night);
                Label(dynamicRoot,s.TimeLabel,new Rect(358,9,65,33),21,Cream,TextAnchor.MiddleCenter,true);
                Piece(new Rect(494,11,343,32),new Rect(1102,534,20,43));
                string news=s.Minutes>=1200 ? "Si accendono i lumi della Taverna." :
                    s.Minutes<720 ? "La sala apre le imposte." : "Dalla piazza arriva il suono delle campane.";
                Label(dynamicRoot,news,new Rect(495,10,341,32),16,Ink,TextAnchor.MiddleCenter,true);
            }
            if (!s.NewGazette)
            {
                Fill(dynamicRoot,"Notizie lette",new Rect(968,697,313,40),Night);
                Label(dynamicRoot,"Gazzettino   ·   Letto",new Rect(969,697,310,40),18,Cream);
            }
            if ((!s.InDialogue || dialogue) && !string.IsNullOrEmpty(s.Notice))
            {
                Frame(new Rect(460,74,420,39),Night);
                Label(dynamicRoot,s.Notice,new Rect(467,76,406,34),17,Cream);
            }
            if (!dialogue) return;
            Rect block=new Rect(181,482,981,186);
            Hot(block,null,()=>{});
            if (s.Person==0)
            {
                if (s.Line!=s.Greetings[0])
                {
                    Piece(new Rect(375,535,762,45),new Rect(1102,535,21,45));
                    Label(dynamicRoot,s.Line,new Rect(383,533,745,49),22,Ink,TextAnchor.MiddleLeft,true);
                }
                if (s.HasLetter)
                {
                    Piece(new Rect(981,497,136,24),new Rect(1101,538,20,26));
                    Label(dynamicRoot,"Fiducia "+s.Trust[0]+"/100",new Rect(977,495,145,27),20,Ink,TextAnchor.MiddleCenter,true);
                    Fill(dynamicRoot,"Scelta",new Rect(394,605,275,26),Wine);
                    Label(dynamicRoot,"Rileggi la pergamena",new Rect(393,601,278,33),18,Cream,TextAnchor.MiddleCenter,true);
                }
                Hot(new Rect(377,595,312,47),"La pergamena   ·   1",()=>director.Reply(0));
                Hot(new Rect(691,595,263,47),"Cambia argomento   ·   2",()=>director.Reply(1));
                if (s.Seated) Hot(new Rect(956,595,158,47),"Alzati   ·   3",()=>director.Reply(2));
                else Button(new Rect(956,595,158,47),"Chiudi",()=>director.Reply(2));
            }
            else
            {
                int j=s.Person;
                Frame(new Rect(200,490,940,171),Night);
                Label(dynamicRoot,s.Names[j]+"  ·  "+s.Roles[j],new Rect(225,499,559,32),22,Gold,TextAnchor.MiddleLeft,true);
                Label(dynamicRoot,"Fiducia "+s.Trust[j]+"/100",new Rect(857,499,250,32),19,Cream,TextAnchor.MiddleRight,true);
                Fill(dynamicRoot,"Divisore",new Rect(226,535,884,1),Gold);
                Label(dynamicRoot,s.Line,new Rect(227,540,886,49),21,Cream,TextAnchor.MiddleLeft);
                Button(new Rect(226,597,374,45),s.Topic,()=>director.Reply(0),true);
                Button(new Rect(610,597,302,45),"Parliamo anche d’altro.",()=>director.Reply(1));
                Button(new Rect(922,597,191,45),"Alzati",()=>director.Reply(2));
            }
        }

        void Modal(TavernSession s)
        {
            hits.Clear();
            Fill(dynamicRoot,"Velo",new Rect(0,0,W,H),RGB(9,6,5,145));
            Hot(new Rect(0,0,W,H),null,s.Back);
            Rect panel=new Rect(350,204,640,349);
            Hot(panel,null,()=>{});
            Frame(panel,Night);
            string title="",body="",action="Torna in sala";
            Action confirm=s.Back;
            switch (s.Panel)
            {
                case Sheet.Gazette:
                    title="Il Gazzettino";
                    body="IL VINO NELLA FONTANA\n\nUna botte s’è rovesciata nella piazza del Pozzo. I carrettieri giurano di non saperne nulla.\n\nTessa conserva il foglio di consegna.";
                    action="Chiedi a Tessa"; confirm=()=>s.Talk(0); break;
                case Sheet.Map:
                    title="Taverna   ·   Sala comune";
                    body="Il focolare è a sinistra. Davanti al banco, Tessa custodisce le notizie arrivate dalla piazza.\n\nDove vuoi andare?";
                    Button(new Rect(399,414,260,43),"Al focolare",()=>s.Open(Sheet.Minstrel));
                    Button(new Rect(680,414,260,43),"Al banco",s.Stand);
                    break;
                case Sheet.BackRoom:
                    title="Retrobottega";
                    body=s.HasLetter ? "Tessa riconosce il sigillo e apre la porta.\n\nSul registro c’è un solo ingresso prima dell’alba. Il carretto di Bortolo." :
                        "La porta è chiusa.\n\n«Prima fammi vedere il foglio con il sigillo rosso», dice l’ostessa.";
                    action=s.HasLetter ? "Parla con Bortolo":"Parla con Tessa";
                    confirm=()=>s.Talk(s.HasLetter?2:0); break;
                case Sheet.Minstrel:
                    title="Il menestrello";
                    body="«Quando il sole tramonta, il vino corre più veloce dell’acqua.»\n\nFra una strofa e l’altra indica il foglio appeso al banco.";
                    action="Leggi il Gazzettino"; confirm=()=>s.Open(Sheet.Gazette); break;
                case Sheet.Ledger:
                    title="Registro del mercante";
                    body="Estate   ·   Settimana "+(3+(s.DaysPassed+3)/7)+"   ·   "+s.Weekday+"   "+s.TimeLabel+
                        "\n\n196 oro    ·    32 reputazione\n2 prestigio    ·    0 sospetto\n\n"+(s.HasLetter?"Hai la pergamena di Tessa.":"Nessuna pergamena.");
                    break;
                case Sheet.Help:
                    title="Comandi della Taverna";
                    body="I   Solo ambiente      T   Pergamena una volta\nE   Siedi con Tessa      1 / 2   Rispondi      3   Alzati\nMouse o tocco   Seleziona      Camera fissa\nH   HUD      M   Master 4K      Spazio   Pausa\nG   Scambio a 5,3 s      L   Luci      F   Fumo\nR   Ricomincia      Esc   Indietro";
                    break;
            }
            Label(dynamicRoot,title,new Rect(395,226,550,44),28,Gold,TextAnchor.MiddleCenter,true);
            Fill(dynamicRoot,"Divisore",new Rect(408,277,524,1),Gold);
            Label(dynamicRoot,body,new Rect(393,286,554,s.Panel==Sheet.Map?118:177),20,Muted);
            Button(new Rect(503,476,334,50),action,confirm,true);
            Button(new Rect(935,218,40,38),"×",s.Back);
        }

        void Redraw(TavernSession s)
        {
            painted=s; revision=s.Revision; shown=director.ShowHud; compare=director.ShowMaster;
            dialogue=director.DialogueVisible;
            if (dynamicRoot)
            {
                dynamicRoot.gameObject.SetActive(false);
                Object.Destroy(dynamicRoot.gameObject);
            }
            hits.Clear();
            bool visible=shown && !compare;
            comparison.gameObject.SetActive(compare);
            backdrop.gameObject.SetActive(visible);
            if (!visible) return;
            dynamicRoot=Node(root,"Comandi",new Rect(0,0,W,H));
            cutout.SetFloat("_Dialogue",dialogue && s.Person==0 ? 1 : 0);
            Room(s);
            if (s.Panel!=Sheet.None) Modal(s);
            hover=Fill(dynamicRoot,"Selezione",new Rect(),RGB(255,202,92,32)).rectTransform;
            tip=Fill(dynamicRoot,"Suggerimento",new Rect(),RGB(12,28,37,248)).rectTransform;
            tipText=Label(tip,"",new Rect(5,2,271,28),16,Cream);
            tip.gameObject.SetActive(false);
        }

        public void Tick(Vector2 pointer,bool click)
        {
            var state=director.Session;
            if (painted!=state || revision!=state.Revision || shown!=director.ShowHud || compare!=director.ShowMaster ||
                dialogue!=director.DialogueVisible)
                Redraw(state);
            if (!shown || compare) return;
            bool highlight=false, hint=false;
            for (int i=hits.Count-1;i>=0;--i)
            {
                var hit=hits[i];
                if (!hit.area.Contains(pointer)) continue;
                if (click) { hit.press(); Redraw(state); return; }
                if (hit.area.width<500)
                {
                    Place(hover,hit.area); highlight=true;
                    if (hit.hint!=null)
                    {
                        float y=hit.area.y>56 ? hit.area.y-37 : hit.area.yMax+5;
                        Place(tip,new Rect(Mathf.Clamp(hit.area.center.x-141,5,W-286),y,281,32));
                        tipText.text=hit.hint;
                        tip.gameObject.SetActive(true);
                    }
                }
                break;
            }
            if (hover.gameObject.activeSelf!=highlight) hover.gameObject.SetActive(highlight);
            if (tip.gameObject.activeSelf!=hint) tip.gameObject.SetActive(hint);
        }

        static void Release(Object item)
        {
            if (!item) return;
            if (Application.isPlaying) Object.Destroy(item);
            else Object.DestroyImmediate(item);
        }

        public void Dispose()
        {
            if (canvas) { canvas.gameObject.SetActive(false); Release(canvas.gameObject); }
            Release(cutout);
            if (ownsFont) Release(font);
        }
    }
}
