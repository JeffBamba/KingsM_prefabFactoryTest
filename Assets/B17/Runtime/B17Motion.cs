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

        public B17Motion(TextAsset file, Texture2D atlas)
        {
            data = Read(file);
            if (data.Length < 6 || data[0] != 0xB170 || data[1] != 1)
                throw new InvalidDataException("B17 · formato animazioni non riconosciuto.");
            frequency = (int)data[2];
            samples = (int)data[3];
            Count = (int)data[4];
            int regions = (int)data[5];
            first = 6 + regions*5;
            if (Count != 97 || frequency <= 0 || samples != frequency*10 + 1 ||
                data.Length != first + samples*Count*Stride)
                throw new InvalidDataException("B17 · durata o tracce non coerenti.");
            Regions = new Rect[regions];
            for (int i=0, p=6; i<regions; ++i, p+=5)
            {
                if (data[p]!=0 || data[p+1]+data[p+3]>atlas.width || data[p+2]+data[p+4]>atlas.height)
                    throw new InvalidDataException("B17 · controlla la dimensione massima dell’atlante (4096).");
                Regions[i] = new Rect(data[p+1]/atlas.width, 1-(data[p+2]+data[p+4])/atlas.height,
                    data[p+3]/atlas.width, data[p+4]/atlas.height);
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
