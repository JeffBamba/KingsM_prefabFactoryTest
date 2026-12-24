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
            if (raw.Length % 4 != 0 || !BitConverter.IsLittleEndian) throw new InvalidDataException(file.name);
            var result = new float[raw.Length/4];
            Buffer.BlockCopy(raw, 0, result, 0, raw.Length);
            return result;
        }

        public B17Motion(TextAsset file, Texture2D atlas, Texture2D foreground, bool fullHD)
        {
            data = Read(file);
            if (data.Length < 6 || data[0] != 0xB170 || data[1] != (fullHD ? 2 : 1))
                throw new InvalidDataException("B17 · formato animazioni non riconosciuto.");
            if (fullHD ? (!foreground || foreground.width!=1920 || foreground.height!=369 ||
                          atlas.width!=1920 || atlas.height!=960) :
                         (foreground || atlas.width!=4088 || atlas.height!=2980))
                throw new InvalidDataException("B17 · atlante o quinta non coerenti con il fondale.");
            frequency = (int)data[2];
            samples = (int)data[3];
            Count = (int)data[4];
            int regions = (int)data[5];
            first = 6 + regions*5;
            if (Count != 97 || regions != 168 || frequency <= 0 || samples != frequency*10 + 1 ||
                data.Length != first + samples*Count*Stride)
                throw new InvalidDataException("B17 · durata o tracce non coerenti.");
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

        public bool IsLight(int i) => data[first+i*Stride+1] == 1;

        float Mix(int a, int b, int k, float t) => data[a+k]+(data[b+k]-data[a+k])*t;

        public Pose At(int i, float seconds)
        {
            float frame = Mathf.Clamp(seconds*frequency, 0, samples-1);
            int j = Math.Min((int)frame, samples-2);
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
