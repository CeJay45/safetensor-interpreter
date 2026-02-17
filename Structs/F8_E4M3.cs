using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace oxyplot.Structs
{
    public class F8_E4M3(byte value)
    {
        byte _value = value;

        public float AsFloat
        {
            get => ConvertF8E4M3ToFloat(_value);
            set
            {
                _value = ConvertFloatToF8E4M3(value);
            }
        }
        public static IEnumerable<byte> ConvertFloatToF8E4M3(float[] values) => values.Select(x => ConvertFloatToF8E4M3(x));

        public static byte ConvertFloatToF8E4M3(float value)
        {
            if (value == 0.0f)
                return 0;

            bool isNegative = value < 0;
            float absValue = Math.Abs(value);

            int exponent = 0;
            float normalized = absValue;

            while (normalized < 1.0f && exponent > -7)
            {
                normalized *= 2.0f;
                exponent--;
            }
            while (normalized >= 2.0f && exponent < 7)
            {
                normalized /= 2.0f;
                exponent++;
            }

            exponent = Math.Max(-7, Math.Min(7, exponent));

            byte mantissa = 0;
            normalized -= 1.0f; 

            for (int i = 0; i < 3; i++)
            {
                normalized *= 2.0f;
                if (normalized >= 1.0f)
                {
                    mantissa |= (byte)(1 << i);
                    normalized -= 1.0f;
                }
            }

            return (byte)(
                ((isNegative ? 1 : 0) << 7) |
                (((exponent + 7) & 0xF) << 3) |
                (mantissa & 0x7));
        }

        public static IEnumerable<float> ConvertF8E4M3ToFloat(byte[] values) => values.Select(x => ConvertF8E4M3ToFloat(x));

        public static float ConvertF8E4M3ToFloat(byte value)
        {
            bool sign = (value & 0x80) != 0;
            int exp = ((value >> 4) & 0x07);
            int mantissa = value & 0x07;

            if (exp == 7 && mantissa != 0)
                return float.PositiveInfinity;

            float result = mantissa;
            result /= 8.0f; 

            exp -= 3;

            float finalResult = sign ? -result : result;
            finalResult *= Pow(2, exp);

            return finalResult;
        }

        private static float Pow(float x, int power)
        {
            float result = 1.0f;
            for (int i = 0; i < power; i++)
                result *= x;
            return result;
        }

    }

}
