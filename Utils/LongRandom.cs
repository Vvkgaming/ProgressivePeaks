using System;

/*
 * Vivek Sharma
 * March 2023
 * Version 1
 */
namespace MathSim23
{
    public class LongRandom
    {
        //from:  http://stackoverflow.com/questions/6651554/random-number-in-long-range-is-this-the-way
        //returns a uniformly random ulong between ulong.Min inclusive and ulong.Max inclusive
        public ulong NextULong(Random Rng)
        {
            byte[] buf = new byte[8];
            Rng.NextBytes(buf);
            return BitConverter.ToUInt64(buf, 0);
        }

        //returns a uniformly random ulong between ulong.Min and Max without modulo bias
        public ulong NextULong(Random Rng, ulong Max, bool inclusiveUpperBound = false)
        {
            return this.NextULong(Rng,ulong.MinValue, Max, inclusiveUpperBound);
        }

        //returns a uniformly random ulong between Min and Max without modulo bias
        public ulong NextULong(Random Rng, ulong Min, ulong Max, bool inclusiveUpperBound = false)
        {
            ulong range = Max - Min;

            if (inclusiveUpperBound)
            {
                if (range == ulong.MaxValue)
                {
                    return this.NextULong(Rng);
                }

                range++;
            }

            if (range <= 0)
            {
                throw new ArgumentOutOfRangeException("Max must be greater than Min when inclusiveUpperBound is false, and greater than or equal to when true", "Max");
            }

            ulong limit = ulong.MaxValue - ulong.MaxValue % range;
            ulong r;
            do
            {
                r = this.NextULong(Rng);
            } while (r > limit);

            return r % range + Min;
        }

        //returns a uniformly random long between long.Min inclusive and long.Max inclusive
        public long NextLong(Random Rng)
        {
            byte[] buf = new byte[8];
            Rng.NextBytes(buf);
            return BitConverter.ToInt64(buf, 0);
        }

        //returns a uniformly random long between long.Min and Max without modulo bias
        public long NextLong(Random Rng, long Max, bool inclusiveUpperBound = false)
        {
            return this.NextLong(Rng,long.MinValue, Max, inclusiveUpperBound);
        }

        //returns a uniformly random long between Min and Max without modulo bias
        public long NextLong(Random Rng, long Min, long Max, bool inclusiveUpperBound = false)
        {
            ulong range = (ulong)(Max - Min);

            if (inclusiveUpperBound)
            {
                if (range == ulong.MaxValue)
                {
                    return this.NextLong(Rng);
                }

                range++;
            }

            if (range <= 0)
            {
                throw new ArgumentOutOfRangeException("Max must be greater than Min when inclusiveUpperBound is false, and greater than or equal to when true", "Max");
            }

            ulong limit = ulong.MaxValue - ulong.MaxValue % range;
            ulong r;
            do
            {
                r = this.NextULong(Rng);
            } while (r > limit);
            return (long)(r % range + (ulong)Min);
        }
    }
}
