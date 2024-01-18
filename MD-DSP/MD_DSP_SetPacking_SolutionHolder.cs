using MD_DSP;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MD_DSP

{

    
    internal class MD_DSP_SetPacking_SolutionHolder
    {
        DominatingSetHolder   mDominatingSets;
        Graph                 mGraph;  
        List<MD_DSP_SetPacking_Solution> mSolutions;
        int[]              mUsedCounter;
        int[]              mNotUsedCounter;
        int[,]             mPairTracking; 
        int                mMaxSolutions;


        public int NumberOfSolutions
        {
            get { return mSolutions.Count; }
        }

        public MD_DSP_SetPacking_Solution GetBestFit(List<int> Using) {
            bool Fit;

            for (int i = 0; i < mSolutions.Count; i++) {

                Fit = true;
                foreach (int iDom in Using) {

                    if (!mSolutions[i].ContainsDomIndex(iDom))
                    {
                        Fit = false;
                        break;
                    }
                }

                if(Fit)
                    return mSolutions[i];
            }

            return null;
        }


        public MD_DSP_SetPacking_SolutionHolder(int iMaxSolutions, DominatingSetHolder iDominatingSetHolder, Graph iGraph) { 
        
            mDominatingSets = iDominatingSetHolder;
            mSolutions = new List<MD_DSP_SetPacking_Solution>();
            mMaxSolutions = iMaxSolutions;
            Allocate();

        }
        public void CorrectAllocation() {

            for (int i = 0; i < mSolutions.Count; i++) {

                mSolutions[i].CorrectAllocation(); 
                
                
            }
        }

        public int GetNumSolutions() { 
            return mSolutions.Count;
        }
        /*
        public void SaveAllSolutions(string Folder) {

            for (int i = 0; i < mSolutions.Count; i++) {

                mSolutions[i].SaveSolution(Folder + "Sol_" + i + ".txt");
            }
        }
        */
        public MD_DSP_SetPacking_Solution GetSolution(int Index) { 
        
            return mSolutions[Index];
        }

     
     

        public MD_DSP_DomStatus[] GetFix(int BaseIndex, List<int> TestIndexes, int Size, Random iGenerator) {


            MD_DSP_DomStatus[]  cDomStatus = new MD_DSP_DomStatus[mDominatingSets.DominatingSets.Count];
            MD_DSP_SetPacking_Solution Base = mSolutions[BaseIndex];
            List<int> Fix = new List<int>();
            List<int[]>      Tracker = new List<int[]>();
            int[] temp;
            
            for (int i = 0; i < mDominatingSets.DominatingSets.Count; i++) {

                temp = new int[2];
                temp[0] = i;
                temp[1] = 0;
                Tracker.Add(temp);
            }


            Array.Fill<MD_DSP_DomStatus>(cDomStatus,MD_DSP_DomStatus.Unknown);


            foreach (int t in TestIndexes) {

                for (int i = 0; i < mDominatingSets.DominatingSets.Count; i++) {

                    if (mSolutions[t].DominatingSetIndexes[i] == Base.DominatingSetIndexes[i])
                        Tracker[i][1]++;
                }    
            }

            Tracker = Tracker.OrderByDescending(o => o[1]).ToList();
            List<int> RandTracker = new List<int>();

            int cFreq = TestIndexes.Count;
            int NumFree = mDominatingSets.DominatingSets.Count;
            int[] iFree = new int[mDominatingSets.DominatingSets.Count];

            Array.Fill<int>(iFree, 1);

          while (NumFree > Size) {

                for (int i = 0; i < Tracker.Count; i++) {
                    if (Tracker[i][1] == cFreq)
                        RandTracker.Add(Tracker[i][0]);

                }
                
                MD_DSP_Problem.shuffle<int>(RandTracker, iGenerator);

                foreach (int iDom in RandTracker) {

                    mDominatingSets.UpdateNumberOfFree(iDom, Base.DominatingSetIndexes[iDom],  iFree, ref NumFree);
                    if (Base.DominatingSetIndexes[iDom] == 0)
                        cDomStatus[iDom] = MD_DSP_DomStatus.NotUsing;
                    else
                        cDomStatus[iDom] = MD_DSP_DomStatus.Using;

                    if (NumFree < Size)
                        break;
                }
                cFreq--;
                if (cFreq < 0)
                    break;
            }

            return cDomStatus;

        }



      

        public void RemoveSolution(int Index) {

            if (Index < mSolutions.Count)
            {
                mSolutions.RemoveAt(Index);
            }
        }

        public int AddSolution(MD_DSP_SetPacking_Solution iSolution) {

            int tObjective = iSolution.CalculateObjective();


            for (int i = 0; i < mSolutions.Count; i++)
            {
                if (mSolutions[i].IsSame(iSolution))
                {
                    return -1;
                }
            }

            for (int i = 0; i < mSolutions.Count; i++)
            {
                        if (mSolutions[i].IsSame(iSolution))
                        {
                            return -1;
                        }

                        if (mSolutions[i].CalculateObjective() <= tObjective) {

                            mSolutions.Insert(i, iSolution);
                            if (mSolutions.Count > mMaxSolutions) {
                                mSolutions.RemoveAt(mSolutions.Count - 1);
                            }
                            return i;
                        }
            }

            if (mSolutions.Count < mMaxSolutions)
            {
                mSolutions.Add(iSolution);
                return mSolutions.Count-1;
            }
            

            return -1;
        }

        public void Allocate() {

        }

    }
}
