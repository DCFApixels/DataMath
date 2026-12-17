using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace DCFApixels.DataMath
{

    public enum AAAngle : byte
    {
        _0 = 0,
        _90 = 1,
        _180 = 2,
        _270 = 3,
    }
    public static class GridRotationAngleBitsExt
    {
        public static float ToAngle(this AAAngle angle) => angle <= AAAngle._270 ? (byte)angle * 90f : 0f;
        public static float ToAgnle(this AAAngle angle) => angle.ToAngle();
    }
    public enum AAEulerEnum : uint
    {
        _00_00_00 = AAAngle._0 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._0,
        _00_00_90 = AAAngle._0 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._90,
        _00_00_180 = AAAngle._0 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._180,
        _00_00_270 = AAAngle._0 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._270,

        _00_90_00 = AAAngle._0 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._0,
        _00_90_90 = AAAngle._0 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._90,
        _00_90_180 = AAAngle._0 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._180,
        _00_90_270 = AAAngle._0 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._270,

        _00_180_00 = AAAngle._0 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._0,
        _00_180_90 = AAAngle._0 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._90,
        _00_180_180 = AAAngle._0 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._180,
        _00_180_270 = AAAngle._0 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._270,

        _00_270_00 = AAAngle._0 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._0,
        _00_270_90 = AAAngle._0 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._90,
        _00_270_180 = AAAngle._0 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._180,
        _00_270_270 = AAAngle._0 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._270,

        _90_00_00 = AAAngle._90 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._0,
        _90_00_90 = AAAngle._90 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._90,
        _90_00_180 = AAAngle._90 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._180,
        _90_00_270 = AAAngle._90 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._270,

        _90_90_00 = AAAngle._90 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._0,
        _90_90_90 = AAAngle._90 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._90,
        _90_90_180 = AAAngle._90 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._180,
        _90_90_270 = AAAngle._90 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._270,

        _90_180_00 = AAAngle._90 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._0,
        _90_180_90 = AAAngle._90 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._90,
        _90_180_180 = AAAngle._90 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._180,
        _90_180_270 = AAAngle._90 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._270,

        _90_270_00 = AAAngle._90 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._0,
        _90_270_90 = AAAngle._90 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._90,
        _90_270_180 = AAAngle._90 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._180,
        _90_270_270 = AAAngle._90 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._270,

        _180_00_00 = AAAngle._180 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._0,
        _180_00_90 = AAAngle._180 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._90,
        _180_00_180 = AAAngle._180 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._180,
        _180_00_270 = AAAngle._180 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._270,

        _180_90_00 = AAAngle._180 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._0,
        _180_90_90 = AAAngle._180 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._90,
        _180_90_180 = AAAngle._180 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._180,
        _180_90_270 = AAAngle._180 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._270,

        _180_180_00 = AAAngle._180 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._0,
        _180_180_90 = AAAngle._180 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._90,
        _180_180_180 = AAAngle._180 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._180,
        _180_180_270 = AAAngle._180 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._270,

        _180_270_00 = AAAngle._180 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._0,
        _180_270_90 = AAAngle._180 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._90,
        _180_270_180 = AAAngle._180 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._180,
        _180_270_270 = AAAngle._180 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._270,

        _270_00_00 = AAAngle._270 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._0,
        _270_00_90 = AAAngle._270 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._90,
        _270_00_180 = AAAngle._270 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._180,
        _270_00_270 = AAAngle._270 << sizeof(short) * 8 | AAAngle._0 << sizeof(byte) * 8 | AAAngle._270,

        _270_90_00 = AAAngle._270 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._0,
        _270_90_90 = AAAngle._270 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._90,
        _270_90_180 = AAAngle._270 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._180,
        _270_90_270 = AAAngle._270 << sizeof(short) * 8 | AAAngle._90 << sizeof(byte) * 8 | AAAngle._270,

        _270_180_00 = AAAngle._270 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._0,
        _270_180_90 = AAAngle._270 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._90,
        _270_180_180 = AAAngle._270 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._180,
        _270_180_270 = AAAngle._270 << sizeof(short) * 8 | AAAngle._180 << sizeof(byte) * 8 | AAAngle._270,

        _270_270_00 = AAAngle._270 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._0,
        _270_270_90 = AAAngle._270 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._90,
        _270_270_180 = AAAngle._270 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._180,
        _270_270_270 = AAAngle._270 << sizeof(short) * 8 | AAAngle._270 << sizeof(byte) * 8 | AAAngle._270,
    }
    [Serializable]
    [StructLayout(LayoutKind.Explicit, Size = sizeof(uint))]
    [DebuggerDisplay("{Bits}")]
    public unsafe struct AAEuler : IEquatable<AAEuler>
    {
        [NonSerialized]
        [FieldOffset(sizeof(short))]
        public byte XRaw;
        [NonSerialized]
        [FieldOffset(sizeof(byte))]
        public byte YRaw;
        [NonSerialized]
        [FieldOffset(0)]
        public byte ZRaw;

        [FieldOffset(sizeof(short))]
        public AAAngle X;
        [FieldOffset(sizeof(byte))]
        public AAAngle Y;
        [FieldOffset(0)]
        public AAAngle Z;

        [NonSerialized]
        [FieldOffset(0)]
        public AAEulerEnum Bits;

        public AAEuler(AAEulerEnum bits) : this()
        {
            Bits = bits;
        }
        public AAEuler(float3 euler) : this()
        {
            XRaw = RoundToNearest90Index(euler.x);
            YRaw = RoundToNearest90Index(euler.y);
            ZRaw = RoundToNearest90Index(euler.z);
        }
        public AAEuler(AAAngle x, AAAngle y, AAAngle z) : this()
        {
            X = x;
            Y = y;
            Z = z;
        }


        private static byte RoundToNearest90Index(float angle)
        {
            // Include the wrap-around sector [315, 360) in the nearest zero turn.
            return (byte)((int)MathF.Floor((angle % 360f) / 90f + 0.5f) & 3);
        }

        // Arithmetic is component-wise, modulo four quarter turns.
        public static AAEuler operator +(AAEuler l, AAEuler r)
        {
            return new AAEuler((AAAngle)((l.XRaw + r.XRaw) & 3),
                (AAAngle)((l.YRaw + r.YRaw) & 3), (AAAngle)((l.ZRaw + r.ZRaw) & 3));
        }
        public static AAEuler operator -(AAEuler l, AAEuler r)
        {
            return new AAEuler((AAAngle)((l.XRaw - r.XRaw) & 3),
                (AAAngle)((l.YRaw - r.YRaw) & 3), (AAAngle)((l.ZRaw - r.ZRaw) & 3));
        }
        public static AAEuler operator !(AAEuler a) => default(AAEuler) - a;
        public static bool operator ==(AAEuler l, AAEuler r)
        {
            return l.Bits == r.Bits;
        }
        public static bool operator !=(AAEuler l, AAEuler r)
        {
            return l.Bits != r.Bits;
        }


        public static implicit operator AAEuler(AAEulerEnum a) { return new AAEuler(a); }
        public static implicit operator AAEulerEnum(AAEuler a) { return a.Bits; }

        /// <summary>Grid dimensions after applying quarter turns in Z, Y, X order.</summary>
        public int3 RotateSize(int3 size)
        {
            if ((ZRaw & 1) != 0) (size.x, size.y) = (size.y, size.x);
            if ((YRaw & 1) != 0) (size.x, size.z) = (size.z, size.x);
            if ((XRaw & 1) != 0) (size.y, size.z) = (size.z, size.y);
            return size;
        }

        public float3 ToEuler() => new float3(X.ToAngle(), Y.ToAngle(), Z.ToAngle());

        /// <summary>Maps an XYZ index into the rotated grid, using its new strides.</summary>
        public int RemapI(int i, int3 size)
        {
            var position = RotatePoint(DMGrid.FromIndex(i, size), size);
            return DMGrid.ToIndex(position, RotateSize(size));
        }

        public int3 RotatePoint(int3 gridPosition, int3 arraySize)
        {
            var p = RotateZ(gridPosition, arraySize, ZRaw & 3);
            if ((ZRaw & 1) != 0) (arraySize.x, arraySize.y) = (arraySize.y, arraySize.x);
            p = RotateY(p, arraySize, YRaw & 3);
            if ((YRaw & 1) != 0) (arraySize.x, arraySize.z) = (arraySize.z, arraySize.x);
            return RotateX(p, arraySize, XRaw & 3);
        }

        /// <summary>Maps a rotated cell back to its original grid. Pass the original grid dimensions.</summary>
        public int3 InverseRotatePoint(int3 rotatedPosition, int3 originalSize)
        {
            int3 size = RotateSize(originalSize);
            var p = RotateX(rotatedPosition, size, -XRaw & 3);
            if ((XRaw & 1) != 0) (size.y, size.z) = (size.z, size.y);
            p = RotateY(p, size, -YRaw & 3);
            if ((YRaw & 1) != 0) (size.x, size.z) = (size.z, size.x);
            return RotateZ(p, size, -ZRaw & 3);
        }

        private static int3 RotateX(int3 pos, int3 size, int rotation)
        {
            int y = pos.y;
            int z = pos.z;

            switch (rotation)
            {
                case 1: // 90°
                    pos.y = size.z - 1 - z;
                    pos.z = y;
                    break;
                case 2: // 180°
                    pos.y = size.y - 1 - y;
                    pos.z = size.z - 1 - z;
                    break;
                case 3: // 270°
                    pos.y = z;
                    pos.z = size.y - 1 - y;
                    break;
            }

            return pos;
        }

        private static int3 RotateY(int3 pos, int3 size, int rotation)
        {
            int x = pos.x;
            int z = pos.z;

            switch (rotation)
            {
                case 1: // 90°
                    pos.x = z;
                    pos.z = size.x - 1 - x;
                    break;
                case 2: // 180°
                    pos.x = size.x - 1 - x;
                    pos.z = size.z - 1 - z;
                    break;
                case 3: // 270°
                    pos.x = size.z - 1 - z;
                    pos.z = x;
                    break;
            }

            return pos;
        }

        private static int3 RotateZ(int3 pos, int3 size, int rotation)
        {
            int x = pos.x;
            int y = pos.y;

            switch (rotation)
            {
                case 1: // 90°
                    pos.x = size.y - 1 - y;
                    pos.y = x;
                    break;
                case 2: // 180°
                    pos.x = size.x - 1 - x;
                    pos.y = size.y - 1 - y;
                    break;
                case 3: // 270°
                    pos.x = y;
                    pos.y = size.x - 1 - x;
                    break;
            }

            return pos;
        }

        public override string ToString()
        {
            return Bits.ToString();
        }
        public override bool Equals(object obj)
        {
            return obj is AAEuler rotation && Bits == rotation.Bits;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(XRaw, YRaw, ZRaw);
        }
        public bool Equals(AAEuler other)
        {
            return Bits == other.Bits;
        }
    }
}