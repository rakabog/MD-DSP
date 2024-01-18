using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MD_DSP
{


    public enum MD_DSP_DomStatus { Using = 1, NotUsing = 0, Unknown = -1 };




    internal class MD_DSP_SetPacking_Solution
    {

        Graph mInstance;
        DominatingSetHolder mDominatingSetHolder;
        List<int> mDominatingSets;
        int[]     mDominatingSetIndexes;
        int       mObjective;

        public void CorrectAllocation() {
            int oldLength = mDominatingSetIndexes.Length;

            if (mDominatingSetIndexes.Length != mDominatingSetHolder.DominatingSets.Count)
                Array.Resize<int>(ref mDominatingSetIndexes, mDominatingSetHolder.DominatingSets.Count);


            for (int i = oldLength - 1; i < mDominatingSetIndexes.Length; i++) {
                mDominatingSetIndexes[i] = 0;
            }
        }

        public int[] DominatingSetIndexes
        {
            get { return mDominatingSetIndexes; }
          
        }

        public bool IsValid()
        {

            int[] Covered = new int[mInstance.NumberOfNodes];
            int[] Appears = new int[mInstance.NumberOfNodes];

            for (int i = 0; i < mDominatingSets.Count; i++)
            {

                Array.Fill<int>(Covered, 0);
                Array.Fill<int>(Appears, 0);

                foreach (int n in mDominatingSetHolder.DominatingSets[i].Nodes)
                {

                    Covered[n]++;
                    Appears[n]++;
                    foreach (int cn in mInstance.GetEdgesForNode(n))
                        Covered[cn]++;


                }

                for (int cn = 0; cn < mInstance.NumberOfNodes; cn++)
                {

                    if (Covered[cn] == 0)
                        return false;
                    if (Appears[cn] >1)
                        return false;

                }

            }



            return true;
        }

        public int CalculateObjective() {

            int Result = 10000*mDominatingSets.Count;

            mObjective = Result + GetResidue();
            return mObjective;
        }

        public int Objective
        {
            get { return mObjective; }
        }

        public List<int> DominatingSets
        {
            get { return mDominatingSets; }
        }
        public MD_DSP_SetPacking_Solution(MD_DSP_SetPacking_Solution iSolution)
        {
            mInstance = iSolution.mInstance;
            mDominatingSetHolder = iSolution.mDominatingSetHolder;
            mDominatingSets = iSolution.mDominatingSets;
            mDominatingSetIndexes = iSolution.mDominatingSetIndexes;
            mObjective= iSolution.mObjective;
        }


        public MD_DSP_SetPacking_Solution(Graph iInstance, DominatingSetHolder iDominatingSetHolder)
        {
            mInstance = iInstance;
            mDominatingSetHolder = iDominatingSetHolder;
            mDominatingSets = new List<int>();
            mDominatingSetIndexes = new int[mDominatingSetHolder.DominatingSets.Count];
            Array.Fill<int>(mDominatingSetIndexes, 0);
        }

        public MD_DSP_SetPacking_Solution(List<int> iDominatingSets, Graph iInstance, DominatingSetHolder iDominatingSetHolder)
        {
            mInstance = iInstance;
            mDominatingSetHolder = iDominatingSetHolder;
            mDominatingSets = iDominatingSets;
            mDominatingSetIndexes = new int[mDominatingSetHolder.DominatingSets.Count];
            Array.Fill<int>(mDominatingSetIndexes, 0);


        }
        public void AddDominatingSet(int index)
        {

            mDominatingSets.Add(index);
        }

        public  List<int>    GetNotUsedNodes()
        {
            List<int> Result = new List<int>();


            bool[] cUsed = new bool[mInstance.NumberOfNodes];
            Array.Fill<bool>(cUsed, false);
            
            foreach (int iDom in DominatingSets)
            {

                foreach (int n in mDominatingSetHolder.DominatingSets[iDom].Nodes)
                {
                    cUsed[n] = true;


                }
            }

            for (int i = 0; i < mInstance.NumberOfNodes; i++) {

                if (!cUsed[i])
                    Result.Add(i);
            }
            return Result;


        }
        public int GetResidue()
        {
            List<int> NotUsed = GetNotUsedNodes();
            bool[] cCovered = new bool[mInstance.NumberOfNodes];
            int Residue;
            Array.Fill<bool>(cCovered, false);

            foreach (int n in NotUsed)
            {
                cCovered[n] = true;
                foreach (int cn in mInstance.GetEdgesForNode(n))
                    {
                        cCovered[cn] = true;
                    }
                
                
            }

            Residue = 0;

            for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {

                if (cCovered[i]) {

                    Residue++;
                }
                    
            }

            return Residue;
        }


        public void GenerateDominatingSetIndexes() {

            mDominatingSetIndexes = new int[mDominatingSetHolder.DominatingSets.Count];
            Array.Fill<int>(mDominatingSetIndexes, 0);

            foreach (int iDom in DominatingSets) {
                mDominatingSetIndexes[iDom] = 1;
            }


        }

        public bool ContainsDomIndex(int index) { 
        
            return mDominatingSetIndexes[index] == 1;
        }
        public bool IsSame(MD_DSP_SetPacking_Solution A) {

            if (mDominatingSetIndexes.Length < mDominatingSetHolder.DominatingSets.Count)
            {
                int[] cDomSetIndexes = new int[mDominatingSetHolder.DominatingSets.Count];
                Array.Fill<int>(cDomSetIndexes, 0);
                Array.Copy(mDominatingSetIndexes, cDomSetIndexes, mDominatingSetIndexes.Length);
                mDominatingSetIndexes = cDomSetIndexes;

            }

            if (A.mDominatingSets.Count != mDominatingSets.Count)
                return false;

            foreach (int n in A.DominatingSets) {

                if (mDominatingSetIndexes[n] != 1)
                    return false;
            }

            return true;
        }

    }
}
