using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Utilities
{
    public class SimilarString
    {
        string str1;
        string str2;

        ///<summary>
        ///This method searches the largest substring common to both strings represented by beginning index and length.
        ///In return:
        ///pos1, pos2: beginning index of the common string in each input string
        ///len: length of the common string
        ///</summary>
        void SimilarStr(int begin1, int len1, int begin2, int len2, out int pos1, out int pos2, out int len)
        {
            pos1 = begin1;
            pos2 = begin2;
            len = 0;
            int end1 = begin1 + len1;
            int end2 = begin2 + len2;
            for (int p = begin1; p < end1; p++)
            {
                for (int q = begin2; q < end2; q++)
                {
                    int r = 0;
                    int pr = p;
                    int qr = q;
                    bool isEqual = true;
                    while (pr < end1 && qr < end2 && isEqual)
                    {
                        if (str1[pr] == str2[qr])
                        {
                            r++;
                        }
                        else
                        {
                            isEqual = false;
                        }
                        pr++;
                        qr++;
                    }
                    if (r > len)
                    {
                        len = r;
                        pos1 = p;
                        pos2 = q;
                    }
                }
            }
        }


        ///<summary>
        ///This method recursively computes the sum of the lengths of the common strings.
        ///</summary>
        int SimilarSum(int begin1, int len1, int begin2, int len2)
        {
            int sum, len;
            int pos1, pos2;
            SimilarStr(begin1, len1, begin2, len2, out pos1, out pos2, out len);
            sum = len;
            if (sum != 0)
            {
                if ((pos1 > begin1) && (pos2 > begin2))
                {
                    sum += SimilarSum(begin1, pos1 - begin1, begin2, pos2 - begin2);
                }
                int e1 = pos1 + len;
                int e2 = pos2 + len;
                //e1 end of the common string in str1
                //e2 end of the common string in str2
                if ((e1 < begin1 + len1) && (e2 < begin2 + len2))
                {
                    sum += SimilarSum(e1, len1 + begin1 - e1, e2, len2 + begin2 - e2);
                }
            }
            return sum;
        }
        public double SimilarText(string s1, string s2, out double cos)
        {
            //str1 = s1;
            //str2 = s2;
            //int len1 = str1.Length;
            //int len2 = str2.Length;
            //int similar = SimilarSum(0, len1, 0, len2);
            //percent = 0.0;
            //if (len1 + len2 > 0)
            //{
            //    percent = similar * 200.0 / (len1 + len2);
            //}
            //return similar;
            string X = s1;
            string Y = s2;

            string[] X_list = X.Split(' ');
            string[] Y_list = Y.Split(' ');

            List<int> l1 = new List<int>();
            List<int> l2 = new List<int>();

            var rvector = X_list.Union(Y_list);

            foreach (string str in rvector)
            {
                if (X_list.Contains(str))
                {
                    l1.Add(1);
                }
                else
                {
                    l1.Add(0);
                }
                if (Y_list.Contains(str))
                {
                    l2.Add(1);
                }
                else
                {
                    l2.Add(0);
                }
            }

            int c = 0;

            cos = 0.0;
            for (int i = 0; i < rvector.Count(); i++)
            {
                c += l1[i] * l2[i];
                int total1 = l1.Sum(x => Convert.ToInt32(x));
                int total2 = l2.Sum(x => Convert.ToInt32(x));
                //double cosine =( c / (Convert.ToInt16(total1 * total2) ^ 0.5));
                cos = c / Math.Pow(total1 * total2, 0.5);

            }
            cos = cos * 100;
            return cos;
        }


        /// <summary>
        /// Returns the number of steps required to transform the source string
        /// into the target string.
        /// </summary>
        int ComputeLevenshteinDistance(string source, string target)
        {
            if ((source == null) || (target == null)) return 0;
            if ((source.Length == 0) || (target.Length == 0)) return 0;
            if (source == target) return source.Length;

            int sourceWordCount = source.Length;
            int targetWordCount = target.Length;

            // Step 1
            if (sourceWordCount == 0)
                return targetWordCount;

            if (targetWordCount == 0)
                return sourceWordCount;

            int[,] distance = new int[sourceWordCount + 1, targetWordCount + 1];

            // Step 2
            for (int i = 0; i <= sourceWordCount; distance[i, 0] = i++) ;
            for (int j = 0; j <= targetWordCount; distance[0, j] = j++) ;

            for (int i = 1; i <= sourceWordCount; i++)
            {
                for (int j = 1; j <= targetWordCount; j++)
                {
                    // Step 3
                    int cost = (target[j - 1] == source[i - 1]) ? 0 : 1;

                    // Step 4
                    distance[i, j] = Math.Min(Math.Min(distance[i - 1, j] + 1, distance[i, j - 1] + 1), distance[i - 1, j - 1] + cost);
                }
            }

            return distance[sourceWordCount, targetWordCount];
        }
        public double CalculateSimilarity(string source, string target)
        {
            if ((source == null) || (target == null)) return 0.0;
            if ((source.Length == 0) || (target.Length == 0)) return 0.0;
            if (source == target) return 1.0 * 100;

            int stepsToSame = ComputeLevenshteinDistance(source, target);
            return (1.0 - ((double)stepsToSame / (double)Math.Max(source.Length, target.Length))) * 100;
        }
    }
}
