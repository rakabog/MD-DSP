using MD_DSP;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Reflection.Metadata.Ecma335;
using System.Xml.Linq;

namespace MD_DSP
{
    class MD_DSP_SolutionHolder
    {
        List<MD_DSP_Solution> mSolutions;
        Random                mGenerator;
        Graph mInstance;  
        int mMaxSize;
        int mMinObjective;


        public Graph Instance
        {
            get { return mInstance; }
            set { mInstance = value; }
        }
        public Random Generator
        {

            get { return mGenerator; }
            set { mGenerator = value; }
        }
        public MD_DSP_SolutionHolder()
        {
            mSolutions = new List<MD_DSP_Solution>();
            mMaxSize = 100;
        }
        public MD_DSP_SolutionHolder(int iMaxSize)
        {
            mSolutions = new List<MD_DSP_Solution>();
            mMaxSize = iMaxSize;
        }
        public int GetNumSolutions() { 
        
        
        return mSolutions.Count; 
        }

        public void GetDominigSets(out  DominatingSetHolder OutDomSets, out MD_DSP_SetPacking_SolutionHolder OutSolutions) {



            OutDomSets = new DominatingSetHolder(mInstance);
            OutSolutions = new MD_DSP_SetPacking_SolutionHolder(mMaxSize, OutDomSets, mInstance);
            List<int> CurrentDom;
            int NewDom;
            foreach (MD_DSP_Solution S in mSolutions) {
                CurrentDom = new List<int>();
                foreach (DominatingSet D in S.DominatingSets) {
                     OutDomSets.AddDominatingSet(D);
                    CurrentDom.Add(OutDomSets.FindIndex(D));
                }
                OutSolutions.AddSolution(new MD_DSP_SetPacking_Solution(CurrentDom, mInstance, OutDomSets));
            }
        }
        public List<MD_DSP_Solution> Solutions
        {
            get { return mSolutions; }
        }

        public void Clear()
        {

            mSolutions.Clear();
        }
        public MD_DSP_Solution GetSolution(int Index) { 
        
            return mSolutions[Index];
        }

        public int Add(MD_DSP_Solution iSolution)
        {
            MD_DSP_Solution nSol;
            int AddIndex=-1;
            /*
            if (!iSolution.IsValid())
            {
                nSol = null;
                return -1;
            }
            */
            if (mSolutions.Count == 0)
            {

                nSol = new MD_DSP_Solution(iSolution);
                nSol.Objective = iSolution.CalculateObjective();
                mSolutions.Add(nSol);
                mMinObjective = nSol.Objective;
                return 0;
            }
            if (!((mSolutions.Count < mMaxSize) || (iSolution.Objective > mMinObjective)))
            {

                return -1;
            }

            int iObjective = iSolution.Objective;
            foreach (MD_DSP_Solution l in mSolutions)
            {
                if (l.IsSame(iSolution))
                    return -1;
            }
            for (int i = 0; i < mSolutions.Count; i++)
            {
                if (mSolutions[i].Objective <= iObjective)
                {

                    nSol = new MD_DSP_Solution(iSolution);
                    nSol.Objective = iSolution.CalculateObjective();
                    mSolutions.Insert(i, nSol);

                    AddIndex =  i;
                    break;
                }
            }
            if (mSolutions.Count > mMaxSize)
            {
                mSolutions.RemoveAt(mMaxSize);
                mMinObjective = mSolutions[mMaxSize - 1].Objective;
            }

            return AddIndex;

        }

        public int GetBestFit(int BaseIndex, List<List<int>> PartialDominatingSets) {

            int Result = BaseIndex;
            int[] pUsedNodes = new int[mInstance.NumberOfNodes];
            int[] isUsed = new int[mInstance.NumberOfNodes];
            int cDomIndex;
            bool Fits = true;
            Array.Fill(pUsedNodes, -1);

            for (int i = 0; i < PartialDominatingSets.Count; i++) {

                foreach (int cn in PartialDominatingSets[i]) {

                    pUsedNodes[cn] = i;
                }
            }
            for (int i = 0; i < BaseIndex; i++) {
                Array.Fill(pUsedNodes, 0);
                Fits = true;
                foreach (List<int> pDom in PartialDominatingSets) {

                    cDomIndex = -1;
                    if (pDom.Count > 0)
                    {
                        cDomIndex = mSolutions[i].UsedNodes[pDom[0]];
                    }
                    else {
                        continue;
                    }
                    if (cDomIndex == -1) {
                        Fits = false;
                        break;
                    }

                    foreach (int cn in pDom) {

                        if (mSolutions[i].UsedNodes[cn] != cDomIndex) {
                            Fits = false;
                            break;
                        }
                    }
                    if (pUsedNodes[pDom[0]] != 0)
                    {
                        Fits = false;
                        break;
                    }
                    pUsedNodes[pDom[0]]++;
                }
                if (!Fits)
                    continue;
                else
                {
                    Result = i;
                    break;
                }
            }
            // correct Index  order

            List<List<int>> CorrectedPartialDominatingSets = new List<List<int>>();
            if (Result < BaseIndex) {
                for (int i = 0; i < mSolutions[Result].DominatingSets.Count; i++) {

                    CorrectedPartialDominatingSets.Add(new List<int>());
                }

                foreach (List<int> pDom in PartialDominatingSets) {

                    if (pDom.Count > 0) {
                        CorrectedPartialDominatingSets[mSolutions[Result].UsedNodes[pDom[0]]].AddRange(pDom);
                    }
                }

                PartialDominatingSets.Clear();

                for (int i = 0; i < CorrectedPartialDominatingSets.Count; i++) {

                    PartialDominatingSets.Add(CorrectedPartialDominatingSets[i]);
                }
            }
            



            return Result;
        }

        public double[] GetFrequency(int BaseSolutionIndex, List<int> SelectedSolutionIndexes)
        {

            double[] frequency = new double[mInstance.NumberOfNodes];
            MD_DSP_Solution Base = Solutions[BaseSolutionIndex];

            for (int i = 0; i < mInstance.NumberOfNodes; i++)
                frequency[i] = 0;
            foreach (int sel in SelectedSolutionIndexes)
            {
                UpdateFrequency(Base, Solutions[sel], frequency);
            }

            for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {
                if (Base.UsedNodes[i] != -1)
                {
                    frequency[i] /= Base.DominatingSets[Base.UsedNodes[i]].Nodes.Count * SelectedSolutionIndexes.Count;
                }
                else {

                    frequency[i] /= SelectedSolutionIndexes.Count;
                }
            }

            return frequency;
        }

        public void UpdateFrequency(MD_DSP_Solution Base, MD_DSP_Solution Test, double[] frequency)
        {

            List<int> CurrentCliqueBase;
            int CurrentNodeClique;

            for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {

                if ((Base.UsedNodes[i] != -1) && (Test.UsedNodes[i] != -1))
                {
                    CurrentCliqueBase = Base.DominatingSets[Base.UsedNodes[i]].Nodes;
                    CurrentNodeClique = Test.UsedNodes[i];

                    foreach (int n in CurrentCliqueBase)
                    {
                        if (CurrentNodeClique == Test.UsedNodes[n])
                        {
                            frequency[i]++;
                        }
                    }
                }
                else{

              //      if ((Base.UsedNodes[i] == -1) && (Test.UsedNodes[i] == -1))
              //          frequency[i]++;


                }

            }
        }


        public List<List<int>> GetFixMH(int BaseIndex, List<int> SelectSet, int FixSize, int MaxElementsInDoms =-1) {

            List<List<int>> resultCliques;
            double[] Freq;
            List<double[]> Elem = new List<double[]>();
            double[] TElem;
            int cNode;
            Freq = GetFrequency(BaseIndex, SelectSet);
            bool[] NotUseDom = new bool[mSolutions[BaseIndex].DominatingSets.Count];
            List<int>  sDomIndex = new List<int>();
            int TotDomNodes = 0;
            int counter = 0;

            if (MaxElementsInDoms != -1)
            {
                Array.Fill<bool>(NotUseDom, true);
                for (int i = 0; i < mSolutions[BaseIndex].DominatingSets.Count; i++)
                    sDomIndex.Add(i);

                MD_DSP_Problem.shuffle<int>(sDomIndex, mGenerator);

                
                for (int i = 0; i < sDomIndex.Count; i++)
                {
                    counter++;
                    NotUseDom[sDomIndex[i]] = false;
                    TotDomNodes+= mSolutions[BaseIndex].DominatingSets[sDomIndex[i]].Nodes.Count;
                    if (TotDomNodes > MaxElementsInDoms)
                        break;
                }


            }
            else
                Array.Fill<bool>(NotUseDom, false);




                for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {
                TElem = new double[2];
                TElem[0] = i;
                TElem[1] = Freq[i];
                if (mSolutions[BaseIndex].UsedNodes[i] != -1) {

                    if (NotUseDom[mSolutions[BaseIndex].UsedNodes[i]])
                        TElem[1] = SelectSet.Count + 1;
                }
                Elem.Add(TElem);
            }
            Elem = Elem.OrderBy(o => o[1]).ToList();
            Elem.Reverse();

            /*
                        for (int i = 0; i < FixSize * mInstance.NumberOfNodes; i++)
                        {
                            Result.Add((int)Elem[i][0]);
                        }
            */
            resultCliques = new List<List<int>>();

            for (int i = 0; i < Solutions[BaseIndex].DominatingSets.Count; i++)
            {
                resultCliques.Add(new List<int>());
            }


            List<int> T = new List<int>();

            for (int i = 0; i < FixSize; i++)
            {
                cNode = (int)Elem[i][0];
                if(Solutions[BaseIndex].UsedNodes[cNode]!= -1)
                    resultCliques[Solutions[BaseIndex].UsedNodes[cNode]].Add(cNode);
                T.Add(cNode);
            }
            List<List<int>> cResultCliques = new List<List<int>>();

            foreach (List<int> l in resultCliques)
            {

//                if (l.Count > 0)
//                {
                    cResultCliques.Add(l);
//                }
            }


            return cResultCliques;
        }

        public List<List<int>> GetFix(int BaseIndex, List<int> SelectSet, int FixSize, int MaxElementsInDoms = -1)
        {

            List<List<int>> resultCliques;
            double[] Freq;
            List<double[]> Elem = new List<double[]>();
            double[] TElem;
            int cNode;
            Freq = GetFrequency(BaseIndex, SelectSet);
            bool[] NotUseDom = new bool[mSolutions[BaseIndex].DominatingSets.Count];
            List<int> sDomIndex = new List<int>();
            int TotDomNodes = 0;
            int counter = 0;
            /*
            if (MaxElementsInDoms != -1)
            {
                Array.Fill<bool>(NotUseDom, true);
                for (int i = 0; i < mSolutions[BaseIndex].DominatingSets.Count; i++)
                    sDomIndex.Add(i);

                MD_DSP_Problem.shuffle<int>(sDomIndex, mGenerator);


                for (int i = 0; i < sDomIndex.Count; i++)
                {
                    counter++;
                    NotUseDom[sDomIndex[i]] = false;
                    TotDomNodes += mSolutions[BaseIndex].DominatingSets[sDomIndex[i]].Nodes.Count;
                    if (TotDomNodes > MaxElementsInDoms)
                        break;
                }


            }
            else
                */
            Array.Fill<bool>(NotUseDom, false);




            for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {
                TElem = new double[2];
                TElem[0] = i;
                TElem[1] = Freq[i];
                if (mSolutions[BaseIndex].UsedNodes[i] != -1)
                {

                    if (NotUseDom[mSolutions[BaseIndex].UsedNodes[i]])
                        TElem[1] = SelectSet.Count + 1;
                }
                Elem.Add(TElem);
            }
            Elem = Elem.OrderBy(o => o[1]).ToList();
            Elem.Reverse();

            /*
                        for (int i = 0; i < FixSize * mInstance.NumberOfNodes; i++)
                        {
                            Result.Add((int)Elem[i][0]);
                        }
            */
            resultCliques = new List<List<int>>();

            for (int i = 0; i < Solutions[BaseIndex].DominatingSets.Count; i++)
            {
                resultCliques.Add(new List<int>());
            }


            List<int> T = new List<int>();

            for (int i = 0; i < FixSize; i++)
            {
                cNode = (int)Elem[i][0];
                if (Solutions[BaseIndex].UsedNodes[cNode] != -1)
                    resultCliques[Solutions[BaseIndex].UsedNodes[cNode]].Add(cNode);
                T.Add(cNode);
            }
            List<List<int>> cResultCliques = new List<List<int>>();

            foreach (List<int> l in resultCliques)
            {

          //      if (l.Count > 0)
//                {
                    cResultCliques.Add(l);
//                }
            }

            

            return cResultCliques;
        }

        public List<List<int>> GetFix(int N, int K, int FixSize)
        {
            List<List<int>> resultCliques;
            double[] Freq;
            int cNode;

            double[] w = new double[N];
            int tN = Math.Min(Solutions.Count, N);
            int tK = Math.Min(Solutions.Count, K);



            List<double[]> Elem = new List<double[]>();
            double[] TElem;


            for (int i = 0; i < tN; i++)
            {
                w[i] = ((double)1) / tN;
            }


            List<int> SelectSet = WeightedRadnomSampling.GetWeightedRadnomSampling(tN, tK, w, mGenerator);
            int tB = tN;
            int BaseIndex = mGenerator.Next() % tB;


            return GetFix(BaseIndex, SelectSet, FixSize);



        }


    }
}
