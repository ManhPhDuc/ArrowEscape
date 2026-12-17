using System;
using System.Linq;

namespace ArrowEscape.Cli
{
    public static class Statistics
    {
        public static double Median(double[] values)
        {
            double[] sorted = values.OrderBy(v => v).ToArray();
            int middle = sorted.Length / 2;
            return sorted.Length % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2;
        }

        /// <summary>Rank correlation. Tied values share their average rank.</summary>
        public static double Spearman(double[] a, double[] b) => Pearson(Ranks(a), Ranks(b));

        /// <summary>Correlation of x and y after removing what z explains of both.</summary>
        public static double Partial(double xy, double xz, double yz) =>
            (xy - xz * yz) / Math.Sqrt((1 - xz * xz) * (1 - yz * yz));

        private static double[] Ranks(double[] values)
        {
            int[] order = Enumerable.Range(0, values.Length).OrderBy(i => values[i]).ToArray();
            var ranks = new double[values.Length];
            for (int start = 0; start < order.Length;)
            {
                int end = start;
                while (end + 1 < order.Length && values[order[end + 1]] == values[order[start]])
                {
                    end++;
                }
                for (int i = start; i <= end; i++)
                {
                    ranks[order[i]] = (start + end) / 2.0;
                }
                start = end + 1;
            }
            return ranks;
        }

        private static double Pearson(double[] a, double[] b)
        {
            double meanA = a.Average();
            double meanB = b.Average();
            double covariance = 0, varianceA = 0, varianceB = 0;
            for (int i = 0; i < a.Length; i++)
            {
                covariance += (a[i] - meanA) * (b[i] - meanB);
                varianceA += (a[i] - meanA) * (a[i] - meanA);
                varianceB += (b[i] - meanB) * (b[i] - meanB);
            }
            return covariance / Math.Sqrt(varianceA * varianceB);
        }
    }
}
