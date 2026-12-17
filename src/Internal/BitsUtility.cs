using System;

namespace DCFApixels.DataMath
{
    public unsafe static class BitsUtility
    {
        private const char DEFAULT_SEPARATOR = '_';
        private const int BYTE_BITS = 8;

        public static string ToBitsString<T>(T value, bool withSeparator) where T : unmanaged
        {
            return ToBitsStringInternal(value, withSeparator ? BYTE_BITS : 0, DEFAULT_SEPARATOR);
        }
        public static string ToBitsString<T>(T value, int separateRange) where T : unmanaged
        {
            return ToBitsStringInternal(value, separateRange, DEFAULT_SEPARATOR);
        }
        public static string ToBitsString<T>(T value, char separator = DEFAULT_SEPARATOR, int separateRange = BYTE_BITS) where T : unmanaged
        {
            return ToBitsStringInternal(value, separateRange, separator);
        }

        private static string ToBitsStringInternal<T>(T value, int separateRange, char separator) where T : unmanaged
        {
            int length = checked(sizeof(T) * BYTE_BITS);
            int groups = separateRange > 0 ? (length - 1) / separateRange : 0;
            int count = checked(length + groups);
            Span<char> result = count <= 512 ? stackalloc char[count] : new char[count];
            byte* bytes = (byte*)&value;
            int pos = count;
            for (int i = 0; i < length; i++)
            {
                if (groups != 0 && i != 0 && i % separateRange == 0)
                    result[--pos] = separator;

                int index = i / BYTE_BITS;
                if (!BitConverter.IsLittleEndian) index = sizeof(T) - 1 - index;
                result[--pos] = (bytes[index] & (1 << (i % BYTE_BITS))) != 0 ? '1' : '0';
            }
            return new string(result);
        }

        // Read the first 'width' binary digits, ignoring separators. Short strings are right-aligned.
        private static ulong ParseBits(string bitsString, int width)
        {
            if (bitsString == null) throw new ArgumentNullException(nameof(bitsString));

            ulong value = 0;
            int start = bitsString.Length >= 2 && bitsString[0] == '0' &&
                (bitsString[1] == 'b' || bitsString[1] == 'B') ? 2 : 0;
            for (int i = start; i < bitsString.Length && width > 0; i++)
            {
                char c = bitsString[i];
                if (c != '0' && c != '1') continue;
                value = (value << 1) | (uint)(c - '0');
                width--;
            }
            return value;
        }

        public static ulong ToULong(string bitsString) => ParseBits(bitsString, 64);
        public static uint ToUInt(string bitsString) => (uint)ParseBits(bitsString, 32);
        public static ushort ToUShort(string bitsString) => (ushort)ParseBits(bitsString, 16);
        public static byte ToByte(string bitsString) => (byte)ParseBits(bitsString, 8);
        public static bool ToBool(string bitsString) => ToByte(bitsString) != 0;
        public static short ToShort(string bitsString) => unchecked((short)ToUShort(bitsString));
        public static int ToInt(string bitsString) => unchecked((int)ToUInt(bitsString));
        public static long ToLong(string bitsString) => unchecked((long)ToULong(bitsString));
    }
}
