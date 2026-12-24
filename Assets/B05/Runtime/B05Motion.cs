using System;
using System.IO;

namespace Kings.B05
{
    // Little-endian B050/V3. Each bit selects a full column instead of a single float.
    internal sealed class B05Motion
    {
        internal const int Tracks = 12;
        readonly float[][] columns = new float[Tracks*5][];
        internal B05Motion(byte[] data)
        {
            using var reader = new BinaryReader(new MemoryStream(data, false));
            foreach (int expected in new[] {0xb050,3,30,301,Tracks,5})
                if (reader.ReadInt32()!=expected) throw new InvalidDataException("B05 header");
            for (int i=0;i<Tracks;i++)
            {
                int mask=reader.ReadByte();
                if (mask>31) throw new InvalidDataException("B05 mask");
                for (int k=0;k<5;k++)
                {
                    var values=columns[i*5+k]=new float[(mask&(1<<k))!=0 ? 301 : 1];
                    for (int n=0;n<values.Length;n++)
                    {
                        float f=reader.ReadSingle();
                        if (float.IsNaN(f)||float.IsInfinity(f)) throw new InvalidDataException("B05 value");
                        values[n]=f;
                    }
                }
            }
            if (reader.BaseStream.Position!=data.Length) throw new InvalidDataException("B05 length");
        }

        internal float Sample(int track,int field,double time)
        {
            var a=columns[track*5+field];
            if (a.Length==1) return a[0];
            double frame=time*30;
            int lo=Math.Min(299,(int)frame);
            return a[lo]+(a[lo+1]-a[lo])*(float)(frame-lo);
        }
    }
}
