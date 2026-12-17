using System;

namespace ArrowEscape.Core
{
    /// <summary>
    /// PCG32 (XSH-RR), from M. E. O'Neill's published algorithm and constants. Unsigned integer maths only, so every
    /// runtime produces the same numbers. System.Random is avoided because its algorithm is not part of its contract.
    /// </summary>
    public sealed class Prng
    {
        private const ulong Multiplier = 6364136223846793005UL;

        private readonly ulong _increment;
        private ulong _state;

        /// <summary>Generators with the same seed and different streams give unrelated sequences.</summary>
        public Prng(ulong seed, ulong stream)
        {
            unchecked
            {
                _increment = (stream << 1) | 1UL;
                NextUInt();
                _state += seed;
                NextUInt();
            }
        }

        public uint NextUInt()
        {
            unchecked
            {
                ulong old = _state;
                _state = old * Multiplier + _increment;
                uint mixed = (uint)(((old >> 18) ^ old) >> 27);
                int rotation = (int)(old >> 59);
                return (mixed >> rotation) | (mixed << ((32 - rotation) & 31));
            }
        }

        /// <summary>Uniform integer in [0, bound). Rejects the uneven low end, so there is no modulo bias.</summary>
        public int Below(int bound)
        {
            if (bound <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bound));
            }
            unchecked
            {
                uint range = (uint)bound;
                uint threshold = (0u - range) % range;
                uint value;
                do
                {
                    value = NextUInt();
                }
                while (value < threshold);
                return (int)(value % range);
            }
        }

        public bool Percent(int chance) => Below(100) < chance;
    }
}
