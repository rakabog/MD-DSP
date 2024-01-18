using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace MD_DSP
{
    internal class DominatingSetHolder
    {
        List<DominatingSet>   mDominatingSets;
        Graph       mInstance;  
        List<int>[] mDominatingSetsContainingNode;


        public List<DominatingSet> DominatingSets { 
        
            get { return mDominatingSets; }
            set { mDominatingSets = value; }
        }
        public List<int>[] DominatingSetsContainingNode { 
            get { return mDominatingSetsContainingNode; }
            set {  mDominatingSetsContainingNode = value;}
        }
        public DominatingSetHolder(Graph iInstance) { 
        
            mInstance = iInstance;
            mDominatingSetsContainingNode = new List<int>[mInstance.NumberOfNodes];
            mDominatingSets = new List<DominatingSet>();

            for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {
                mDominatingSetsContainingNode[i] = new List<int>();
            }
        }

        public bool AddDominatingSet(DominatingSet iDominatingSet) {

            int AddIndex;
            int TestIndex = FindIndex(iDominatingSet);

            if (FindIndex(iDominatingSet) != -1)  
                return false;

            mDominatingSets.Add(iDominatingSet);
            AddIndex = mDominatingSets.Count - 1;

            foreach (int n in iDominatingSet.Nodes)
                mDominatingSetsContainingNode[n].Add(AddIndex);

            return true;
        
        }
        public int GetNumberOfFree(List<int> iDomIndexes) {

            int[] iFree = new int[mDominatingSets.Count];
            int   NumFree = DominatingSets.Count;

            Array.Fill<int>(iFree, 1);

            foreach (int iDom in iDomIndexes) {

                foreach (int n in mDominatingSets[iDom].Nodes) {
                    foreach (int iiDom in DominatingSetsContainingNode[n]) {

                        if (iFree[iDom] == 1) {

                            NumFree--;
                            iFree[iDom] = 0;
                        }
                    }
                
                }
            }
        
            return NumFree;
        }
        public int UpdateNumberOfFree(int iDom, int value, int[] iFree, ref  int iNumFree)
        {

            if (iFree[iDom] == 1)
            {
                iNumFree--;
                iFree[iDom] = 0;

            }


            if (value == 0)
                return iNumFree;
            

            foreach (int n in mDominatingSets[iDom].Nodes)
            {

                foreach (int iiDom in DominatingSetsContainingNode[n])
                {

                    if (iFree[iiDom] == 1)
                    {

                        iNumFree--;
                        iFree[iiDom] = 0;
                    }
                }
            }
            
            

            return iNumFree;
        }



        public bool AddDominatingSet(List<int> iDominatingSetNodes)
        {
            DominatingSet iDominatingSet = new DominatingSet(iDominatingSetNodes, mInstance);
            return AddDominatingSet(iDominatingSet);
        }



        public int FindIndex(DominatingSet iDominatingSet) {

            int StartNode;
            if (iDominatingSet.Nodes.Count == 0)
                return int.MaxValue;
            StartNode = iDominatingSet.Nodes[0];

            

            foreach (int DomIndex in mDominatingSetsContainingNode[StartNode]) {
                if (mDominatingSets[DomIndex].IsSame(iDominatingSet)) {
                    return DomIndex;
                }
                
            }

            return -1;
        }
        public int FindIndex(List<int> iDominatingSetNodes)
        {

            int StartNode;
            if (iDominatingSetNodes.Count == 0)
                return int.MaxValue;
            StartNode = iDominatingSetNodes[0];



            foreach (int DomIndex in mDominatingSetsContainingNode[StartNode])
            {
                if (mDominatingSets[DomIndex].IsSame(iDominatingSetNodes))
                {
                    return DomIndex;
                }

            }

            return -1;
        }


    }
}
