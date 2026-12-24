using System;
using System.IO;
using UnityEngine;

namespace Kings.B17
{
    // Little-endian floats. Coordinates in the motion file are 3840 x 2160 pixels, origin top left.
    internal sealed class B17Motion
    {
        public const int Stride = 11;
        public readonly int Count;
        public readonly Rect[] Regions;
        readonly int frequency, samples, first;
        readonly float[] data;
        // A non-negative index addresses a column of samples. A complemented
        // index addresses a single constant. No frame-by-frame expansion in B.
        readonly int[] columns;
        readonly Pose[] fixedPoses;
        readonly bool[] constant;
        public bool Compact => columns!=null;
        public int ValueBytes => data.Length*sizeof(float);

        public struct Pose
        {
            public int tile;
            public float alpha, left, right;
            public Vector2 origin, across, down;
        }

        public static float[] Read(TextAsset file)
        {
            if (!file) throw new InvalidDataException("B17 · asset di movimento o proiezione assente.");
            byte[] raw = file.bytes;
            return Floats(raw);
        }

        static float[] Floats(byte[] raw)
        {
            if (raw.Length % 4 != 0 || !BitConverter.IsLittleEndian) throw new InvalidDataException("B17 · struttura dei dati errata.");
            var result = new float[raw.Length/4];
            Buffer.BlockCopy(raw, 0, result, 0, raw.Length);
            return result;
        }

        const int Header = 6+168*5, Tracks = 97, Samples = 301;
        const int MaskOffset = Header*4, Payload = MaskOffset+2*Tracks;

        static float[] ReadColumns(byte[] source, out int[] starts)
        {
            if (source.Length<Payload || (source.Length-Payload)%4!=0 ||
                source.Length>Payload+4*Tracks*Stride*Samples)
                throw new InvalidDataException("B17 · lunghezza tabella V3 errata.");
            starts=new int[Tracks*Stride];
            int p=Header;
            for (int i=0; i<Tracks; ++i)
            {
                int mask=BitConverter.ToUInt16(source,MaskOffset+2*i);
                if (mask >= 1<<Stride || (mask & 2)==0)
                    throw new InvalidDataException("B17 · maschera dei canali errata.");
                for (int k=0;k<Stride;k++)
                {
                    bool single=(mask & (1<<k))!=0;
                    starts[i*Stride+k]=single ? ~p : p;
                    p+=single ? 1 : Samples;
                }
            }
            if (Payload+(p-Header)*4!=source.Length)
                throw new InvalidDataException("B17 · colonne mancanti o in eccesso.");
            var values=new float[p];
            Buffer.BlockCopy(source,0,values,0,MaskOffset);
            Buffer.BlockCopy(source,Payload,values,MaskOffset,source.Length-Payload);
            return values;
        }

        // Recreate the 1.464 layout on demand for the diagnostic baseline only.
        static float[] Expand(float[] values,int[] offsets)
        {
            var raw=new float[Header+Samples*Tracks*Stride];
            Array.Copy(values,raw,Header);
            raw[1]=2;
            for(int j=0,p=Header;j<Samples;j++)
                for(int k=0;k<offsets.Length;k++)
                {
                    int start=offsets[k];
                    raw[p++]=values[start<0 ? ~start : start+j];
                }
            return raw;
        }

        public B17Motion(TextAsset file, Texture2D atlas, Texture2D foreground, bool fullHD, bool baseline=false)
        {
            if (!file || !BitConverter.IsLittleEndian)
                throw new InvalidDataException("B17 · dati di movimento assenti o incompatibili.");
            var bytes=file.bytes;
            if (bytes.Length<MaskOffset || BitConverter.ToSingle(bytes,0)!=0xB170)
                throw new InvalidDataException("B17 · intestazione dei movimenti errata.");
            float version=BitConverter.ToSingle(bytes,4);
            if (fullHD ? (version!=2 && version!=3) : version!=1)
                throw new InvalidDataException("B17 · formato animazioni non riconosciuto.");
            if (fullHD ? (!foreground || foreground.width!=1920 || foreground.height!=369 ||
                          atlas.width!=1920 || atlas.height!=960) :
                         (foreground || atlas.width!=4088 || atlas.height!=2980))
                throw new InvalidDataException("B17 · atlante o quinta non coerenti con il fondale.");
            if (version==3)
            {
                var values=ReadColumns(bytes,out var offsets);
                if (baseline) data=Expand(values,offsets);
                else { data=values; columns=offsets; }
            }
            else data=Floats(bytes);
            frequency=30;
            samples=Samples;
            Count=Tracks;
            int regions=168;
            first=Header;
            if (data[2]!=frequency || data[3]!=samples || data[4]!=Count || data[5]!=regions ||
                (!Compact && data.Length != first + samples*Count*Stride))
                throw new InvalidDataException("B17 · durata o tracce non coerenti.");
            if (!baseline)
            {
                constant=new bool[Count];
                fixedPoses=new Pose[Count];
                for(int i=0;i<Count;i++)
                {
                    bool same=true;
                    if (Compact) same=BitConverter.ToUInt16(bytes,MaskOffset+2*i)==(1<<Stride)-1;
                    else
                    {
                        int start=first+i*Stride;
                        for(int j=1;j<samples && same;j++)
                            for(int k=0;k<Stride;k++)
                                if(data[start+k]!=data[start+k+j*Stride*Count]) {same=false;break;}
                    }
                    if (!same) continue;
                    fixedPoses[i]=At(i,0);
                    constant[i]=true;
                }
            }
            Regions = new Rect[regions];
            for (int i=0, p=6; i<regions; ++i, p+=5)
            {
                // Only atlas coordinates change. World geometry, cut lines, timing and
                // the 3840 × 2160 coordinate system of the rig are shared by both exports.
                bool front = fullHD && i==70;
                Texture2D sheet = front ? foreground : atlas;
                int width = sheet.width, height = sheet.height;
                float x=data[p+1], y=data[p+2], w=data[p+3], h=data[p+4];
                if (data[p]!=(front ? 1 : 0) || !(x>=0 && y>=0 && w>0 && h>0 &&
                    x+w<=width && y+h<=height))
                    throw new InvalidDataException("B17 · regione fuori dalla tavola di destinazione.");
                Regions[i] = new Rect(x/width, 1-(y+h)/height, w/width, h/height);
            }
        }

        public bool IsLight(int i) => (Compact ? data[~columns[i*Stride+1]] : data[first+i*Stride+1])==1;
        public bool Constant(int i) => constant!=null && constant[i];

        float Sample(int column,int frame,float t)
        {
            int p=columns[column];
            if(p<0) return data[~p];
            p+=frame;
            return data[p]+(data[p+1]-data[p])*t;
        }

        Pose FromColumns(int i,int frame,float t)
        {
            int c=i*Stride, tile=columns[c], y=columns[c+4];
            bool change=tile>=0 && data[tile+frame]!=data[tile+frame+1];
            if(change || (i>=41 && i<=57 && y>=0 && Math.Abs(data[y+frame+1]-data[y+frame])>70))
                t=t<.5f ? 0 : 1;
            return new Pose {
                tile=(int)data[tile<0 ? ~tile : tile+frame+(t<.5f ? 0 : 1)],
                alpha=Sample(c+2,frame,t),
                origin=new Vector2(Sample(c+3,frame,t),Sample(c+4,frame,t)),
                across=new Vector2(Sample(c+5,frame,t),Sample(c+6,frame,t)),
                down=new Vector2(Sample(c+7,frame,t),Sample(c+8,frame,t)),
                left=Sample(c+9,frame,t), right=Sample(c+10,frame,t)
            };
        }

        float Mix(int a, int b, int k, float t) => data[a+k]+(data[b+k]-data[a+k])*t;

        public Pose At(int i, float seconds)
        {
            if (Constant(i)) return fixedPoses[i];
            float frame = Mathf.Clamp(seconds*frequency, 0, samples-1);
            int j = Math.Min((int)frame, samples-2);
            if (Compact) return FromColumns(i,j,frame-j);
            int a = first + (Count*j+i)*Stride, b = a + Count*Stride;
            float t = frame-j;
            // Do not interpolate a spark back down the chimney or morph two atlas rectangles.
            if (data[a] != data[b] || ((i>=41 && i<=57) && Math.Abs(data[b+4]-data[a+4])>70))
                t = t < .5f ? 0 : 1;
            return new Pose {
                tile = (int)data[t < .5f ? a : b],
                alpha = Mix(a,b,2,t),
                origin = new Vector2(Mix(a,b,3,t), Mix(a,b,4,t)),
                across = new Vector2(Mix(a,b,5,t), Mix(a,b,6,t)),
                down = new Vector2(Mix(a,b,7,t), Mix(a,b,8,t)),
                left = Mix(a,b,9,t), right = Mix(a,b,10,t)
            };
        }
    }
}
