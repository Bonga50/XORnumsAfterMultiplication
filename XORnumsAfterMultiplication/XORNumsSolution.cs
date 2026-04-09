using System;
using System.Collections.Generic;
using System.Text;

namespace XORnumsAfterMultiplication
{
    internal class XORNumsSolution
    {
        public int XorAfterQueries(int[] nums, int[][] queries)
        {
            int mod = 1000000007;
            
            for (int i = 0; i < queries.Length; i++)
            {
                int index = queries[i][0];

                while (index <= queries[i][1])
                {
                    nums[index] = (int)((1L* nums[index] * queries[i][3])%mod);
                    index += queries[i][2];
                    if (index>=nums.Length)
                    {
                        break;
                    }
                }
            }

            int xor = nums[0];

            for (int i = 1; i < nums.Length; i++)
            {
                xor = xor ^ nums[i];
            }
            return xor;
        }
    }
}
