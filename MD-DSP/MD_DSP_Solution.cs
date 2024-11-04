using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static MD_DSP.MD_DSP_Problem;

namespace MD_DSP
{
    internal class MD_DSP_Solution
    {
        Graph mInstance;
//        List<List<int>> mDominatingSets;
        List<DominatingSet> mDominatingSets;
        List<int> mAvailableNodes;
        DominatingSet mDominatingSetAvaillable;
        

        List<int[]> mNumberOfCovereingNodes;
        
        int[] mUsedNodes;
       
        int[] mCurrentNumberOfNewNodeCovers;
        int[] mCurrentNumCovering;
        bool[] mCurrentCovered;


        List<int> mCurrentDominating;
        int mNumNotCovered;
        Random mGenerator;
        int mObjective;
        public int TotalNodes() {

            return mInstance.NumberOfNodes - mDominatingSetAvaillable.Nodes.Count;
        }


        public int Objective
        {
            get { return mObjective; }
            set { mObjective = value; }
        }
        public int[] UsedNodes
        {
            get { return mUsedNodes; }
        }
        public bool ImproveSwap() {

            bool Result = false;
            while (CheckAllSwaps())
            {
                Result = true;
                GenerateNewDominating();
            }

            while(GenerateNewDominating());
            return Result;
        }

        public List<int> AvailableNodes { 
            get { return mAvailableNodes; }
            set { mAvailableNodes = value; }


        }

        public DominatingSet DominatingSetAvailable {

            get { return mDominatingSetAvaillable; }
        }

        public bool ImprovePush()
        {

            bool Result = false;
            int tResidue;
            while (CheckAllPushes())
            {
                Result = true;
                GenerateNewDominating();
                //tResidue = mDominatingSetAvaillable.NumCovered;
            }

            while (GenerateNewDominating()) ;
            return Result;
        }


        public void InitGreedy() {
            MD_DSP_Problem.shuffle<int>(mAvailableNodes, mGenerator);

            mDominatingSetAvaillable = new DominatingSet(mAvailableNodes, mInstance);        
        }


        public void InitGreedyExpanded()
        {
            MD_DSP_Problem.shuffle<int>(mAvailableNodes, mGenerator);

            mDominatingSetAvaillable = new DominatingSet(mAvailableNodes, mInstance);
            
            List<int> MinNodes = mInstance.GetNodesWithMinEdges();
            int selected = MinNodes[mGenerator.Next() % MinNodes.Count];
            List<int> selNeighbor = mInstance.GetEdgesForNode(selected);


            InitNewDominating();
            AddNodeToDominating(selected);
            AddDominating();
            


            for (int i = 0; i < selNeighbor.Count; i++) {


                
                InitNewDominating();
                AddNodeToDominating(selNeighbor[i]);
                AddDominating();

            }
/*            */

        }



        public void RemoveFixFromAvaillable(List<List<int>> Fix) {

            foreach (List<int> l in Fix)
            {
                foreach (int n in l)
                {
                    mDominatingSetAvaillable.RemoveNodeFromDominating(n);
                }
            }
        }

        public bool CompleteDominating() {

            List<int> RemovedNodes;
            List<int> AddedNodes = new List<int>(mDominatingSets[mDominatingSets.Count-1].Nodes);
            int AddNode = -1;

            while (!IsDominating())
            {

                AddNode = GetRandomizedMaxCover();
                if (AddNode == -1)
                    break;
                AddNodeToDominating(AddNode);
                AddedNodes.Add(AddNode);
                //AddNodeToDominating(mDominatingSetAvaillable.Nodes[mGenerator.Next() % mDominatingSetAvaillable.Nodes.Count]);
            }

            if (!IsDominating())
            {


                foreach (int n in AddedNodes)
                {
                    mDominatingSetAvaillable.AddNodeToDominating(n);
                    mUsedNodes[n] = -1;
                }
                mDominatingSets.RemoveAt(mDominatingSets.Count - 1);
                return false;
            }

            RemovedNodes = mDominatingSets[mDominatingSets.Count - 1].RemoveUnnecessaryNodes(mGenerator);

            foreach (int n in RemovedNodes)
            {
                mDominatingSetAvaillable.AddNodeToDominating(n);
            }
            /*
            if (!IsValid())
            {
                Console.WriteLine("Error after remove unneccessary");
            }
            */
            AddDominating();

            return true;

        }

        public List<int> GetZeroCover() {
        
            List<int> result = new List<int>();
            bool Covering = false;

            for (int n = 0; n < mInstance.NumberOfNodes; n++)
            {
                Covering = false;

                for (int d = 0; d < mDominatingSets.Count; d++)
                {
                    if (!mDominatingSets[d].Complete)
                    {

                        if ((mDominatingSets[d].NumberOfNewCoveredNodes[n] > 0) ||  (mDominatingSets[d].UsedNodes[n] == 1))
                        {
                            Covering = true;
                            break;
                        }
                    }
                    if (Covering)
                        break;

                }

                if (!Covering)
                    result.Add(n);
            }
                return result;
        }

        public bool GenerateNewDominating() {
            List<int> RemovedNodes;
            if (mDominatingSetAvaillable.NumCovered < mInstance.NumberOfNodes)
                return false;

            InitNewDominating();
            while (!IsDominating()) {
                AddNodeToDominating(GetRandomizedMaxCover());
                //AddNodeToDominating(mDominatingSetAvaillable.Nodes[mGenerator.Next() % mDominatingSetAvaillable.Nodes.Count]);
            }
            RemovedNodes = mDominatingSets[mDominatingSets.Count-1].RemoveUnnecessaryNodes(mGenerator) ;

            foreach (int n in RemovedNodes) {

                mDominatingSetAvaillable.AddNodeToDominating(n);
            }
            /*
            if (!IsValid()) {
                Console.WriteLine("Error after remove unneccessary");
            }
            */
            AddDominating();
            
            return true;
        }
        public bool GenerateNewDominatingFix(List<int> Fix)
        {

            List<int> RemovedNodes;
            List<int> AddedNodes = new List<int>();
            int AddNode=-1; 
            InitNewDominating();

            foreach (int n in Fix) {
//                AddNodeToDominating(n,false);
                AddedNodes.Add(n);
            }
            mDominatingSets[mDominatingSets.Count - 1].Init(Fix);

            return CompleteDominating();

            while (!IsDominating() )
            {

                AddNode = GetRandomizedMaxCover();
                if (AddNode == -1)
                    break;
                AddNodeToDominating(AddNode);
                AddedNodes.Add(AddNode);
                //AddNodeToDominating(mDominatingSetAvaillable.Nodes[mGenerator.Next() % mDominatingSetAvaillable.Nodes.Count]);
            }

            if (!IsDominating()) {


                foreach (int n in AddedNodes)
                {
                    mDominatingSetAvaillable.AddNodeToDominating(n);
                }
                mDominatingSets.RemoveAt(mDominatingSets.Count - 1);
                return false;
            }
            
            RemovedNodes = mDominatingSets[mDominatingSets.Count - 1].RemoveUnnecessaryNodes(mGenerator);

            foreach (int n in RemovedNodes)
            {
                mDominatingSetAvaillable.AddNodeToDominating(n);
            }
            /*
            if (!IsValid())
            {
                Console.WriteLine("Error after remove unneccessary");
            }
            */
            AddDominating();

            return true;
        }


        public void CreateSolutionBasedOnUsedNodes(int[] iUsedNodes) {

            List<int> cDom;
            List<List<int>> cDomSets = new List<List<int>>();
            int cMaxDom = mInstance.GetMinEdges() + 1;

            for (int s = 0; s < cMaxDom; s++) {
                cDom = new List<int>();
                cDomSets.Add(cDom);
            }
            mAvailableNodes = new List<int>();
            for (int i = 0; i < mInstance.NumberOfNodes; i++) {

                if (iUsedNodes[i] == -1)
                {
                    mAvailableNodes.Add(i);
                    continue;
                }
                cDomSets[iUsedNodes[i]].Add(i);
            }
            mDominatingSets = new List<DominatingSet>();
            foreach (List<int> cD in cDomSets) {

                if (cD.Count > 0)
                {
                    mDominatingSets.Add(new DominatingSet(cD, mInstance));
                }
            }
            CalculateUsedNodesBasedOnDominatingSets();

        }

        public void CalculateUsedNodesBasedOnDominatingSets()
        {

            Array.Fill<int>(mUsedNodes, -1);

            for (int i = 0; i < mDominatingSets.Count; i++)
            {
                foreach (int nc in mDominatingSets[i].Nodes)
                {
                    mUsedNodes[nc] = i;

                }
            }
        }
        public List<DominatingSet> DominatingSets
        {
            get { return mDominatingSets; }
        }


        public bool IsSame(MD_DSP_Solution iSolution) {

            int iDomIndex;
            if (mObjective != iSolution.Objective)
                return false;

            if (mAvailableNodes.Count != iSolution.mAvailableNodes.Count)
                return false;

            foreach (DominatingSet cDom in mDominatingSets)
            {
                iDomIndex = iSolution.mUsedNodes[cDom.Nodes[0]];

                if (iDomIndex == -1)
                    return false;
                if (cDom.Nodes.Count != iSolution.mDominatingSets[iDomIndex].Nodes.Count)
                    return false;

                foreach (int cn in cDom.Nodes) {
                    if (iSolution.mUsedNodes[cn] != iDomIndex)
                        return false;
                }


            }


            return true;
        }
        /*
        public bool CanRemoveNodeFromDoms() {

            bool Result = false;
            List<int> RemovedNodes;
            foreach (DominatingSet cDom in mDominatingSets) {
                Result |= RemoveUnnecessaryNodes(cDom.Nodes, out RemovedNodes);
            }


            return Result;
        }
        */
        /*
        public bool RemoveUnnecessaryNodes(List<int> iDom, out List<int> RemovedNodes) {

            RemovedNodes = new List<int>();

            int RemoveNodeIndex = -1;
            bool CantRemove = false;
            int[] cNumCovering = new int[mInstance.NumberOfNodes];
            Array.Fill<int>(cNumCovering, 0);

            foreach (int cn in iDom)
            {
                cNumCovering[cn]++;

                foreach (int nn in mInstance.GetEdgesForNode(cn))
                {
                    cNumCovering[nn]++;

                }
            }


            foreach (int cn in iDom)
            {

                if (cNumCovering[cn] <= 1)
                    continue;
                CantRemove = false;
                foreach (int nn in mInstance.GetEdgesForNode(cn))
                {

                    if (cNumCovering[nn] <= 1)
                    {
                        CantRemove = true;
                        break;
                    }
                }
                if (CantRemove)
                    continue;
                RemoveNodeIndex = cn;
                break;
            }

            if (RemoveNodeIndex == -1)
                return false;
            iDom.Remove(RemoveNodeIndex);
            cNumCovering[RemoveNodeIndex]--;
            mAvailableNodes.Add(RemoveNodeIndex);
            foreach (int nn in mInstance.GetEdgesForNode(RemoveNodeIndex))
                cNumCovering[nn]--;
            mUsedNodes[RemoveNodeIndex] = -1;
//            RemovedNodes.Add(RemoveNodeIndex);
            return true;
        }
        */
        /*
        public bool RemoveUnnecessaryNodes() {

            DominatingSet cDom = mDominatingSets[mDominatingSets.Count-1]

            foreach (int cn in cDom.Nodes) {

                if (mCurrentNumCovering[cn] <= 1)
                    continue;
                CantRemove = false;
                foreach (int nn in mInstance.GetEdgesForNode(cn)) {

                    if (mCurrentNumCovering[nn] <= 1)
                    {
                        CantRemove = true;
                        break;
                    }
                }
                if (CantRemove)
                    continue;
                RemoveNodeIndex = cn;
                break;
            }

            if (RemoveNodeIndex == -1)
                return false;
            mCurrentDominating.Remove(RemoveNodeIndex);
            mCurrentNumCovering[RemoveNodeIndex]--;
            foreach (int nn in mInstance.GetEdgesForNode(RemoveNodeIndex))
                mCurrentNumCovering[nn]--;
            mUsedNodes[RemoveNodeIndex] = -1;
            

            mAvailableNodes.Add(RemoveNodeIndex);


            return true;
        }
        */
        public bool CheckDominatingAfterSwap(int NodeInside, int NodeOutside, List<int> iInsideUniqueCover = null) {


            int insideDom = mUsedNodes[NodeInside];

            List<int> NotCoveredNodesInside;

            if (iInsideUniqueCover == null)
                NotCoveredNodesInside = mDominatingSets[insideDom].GetUniqueCoverForNode(NodeInside);
            else
                NotCoveredNodesInside = iInsideUniqueCover;

            return mInstance.NodeCoversAllNodes(NodeOutside, NotCoveredNodesInside);
                
        }
        

        public bool CheckSwap(int NodeInside, int NodeOutside, List<int> iInsideUniqueCover=null) {

            int insideDom = mUsedNodes[NodeInside];

            List<int> NotCoveredNodesInside;

            if (iInsideUniqueCover == null)
                NotCoveredNodesInside = mDominatingSets[insideDom].GetUniqueCoverForNode(NodeInside);
            else
                NotCoveredNodesInside = iInsideUniqueCover;

//            if(!mDominatingSets[insideDom].NodeCoversAllNodes(NodeOutside, NotCoveredNodesInside))
             if (!mInstance.NodeCoversAllNodes(NodeOutside, NotCoveredNodesInside))
                    return false;
            List<int> NotCoveredNodesOutside = mDominatingSetAvaillable.GetUniqueCoverForNode(NodeOutside);
            int Added = mDominatingSetAvaillable.NumberOfNewCoveredNodes[NodeInside];
            int Removed = NotCoveredNodesOutside.Count;


            foreach (int n in NotCoveredNodesOutside) {
                if ((n == NodeInside) || (mInstance.IsAdjacent(n, NodeInside)))
                    Removed--;
            }
            if (Added - Removed > 0)
                return true;


            /*if ((NewNumDomCover == mInstance.NumberOfNodes) && (AvaillableCover < NewAvaillableCover))
                return true;
            */
            return false;
        }

        public bool CheckAll2Out1In() {

            int CheckRes;
            int nn1, nn2;

            int counter = 0;
            int mnDom;
            List<int> UniqueCover;
            DominatingSet cDom;
            List<int> MaxTwoCoverForN1;
            List<int>[] AllOneCover;
            List<int>[] AllTwoCover;

            List<int>[] Potential;
            int outn1;



            for (int d = 0; d < mDominatingSets.Count; d++)
                {
                    cDom = mDominatingSets[d];

                    AllOneCover = new List<int>[cDom.Nodes.Count];
                    AllTwoCover = new List<int>[cDom.Nodes.Count];

                    for (int n = 0; n < mDominatingSets[d].Nodes.Count; n++) {
                        AllOneCover[n] = new List<int>();
                        AllTwoCover[n] = new List<int>();
                        cDom.GetOneAndTwoCoverForNode(cDom.Nodes[n],  out AllOneCover[n],  out AllTwoCover[n]);
                    }

                    Potential = new List<int>[mDominatingSetAvaillable.Nodes.Count];
                    for (int io = 0; io < mDominatingSetAvaillable.Nodes.Count; io++)
                    {
                        outn1 = mDominatingSetAvaillable.Nodes[io];
                        Potential[io] = new List<int>();
                        for (int n = 0; n < cDom.Nodes.Count; n++)
                        {

                            if (cDom.NodeCoversAllNodes(outn1, AllOneCover[n]))
                            {
                                Potential[io].Add(n);
                                if (Potential[io].Count > 1)
                                    io = io;
                            }
                        }
                    }



                for (int n1 = 0; n1 < mDominatingSets[d].Nodes.Count; n1++)
                    {

                        nn1 = cDom.Nodes[n1];

//                        MaxTwoCoverForN1 = mDominatingSets[d].GetMaxTwoCoverForNode(nn1);

                      //  MaxTwoCoverForN1 = null;

                        for (int n2 = n1 + 1; n2 < mDominatingSets[d].Nodes.Count; n2++)
                        {

                            nn2 = cDom.Nodes[n2];

                            UniqueCover = cDom.GetUniqueCoverForNodes(nn1, nn2, AllOneCover[n1], AllTwoCover[n1], AllOneCover[n2]);

                            foreach (int outn in mDominatingSetAvaillable.Nodes)
                            {
                                if (Check2Out1In(nn1, nn2, outn, UniqueCover))
                                {


                                    mDominatingSets[d].RemoveNodeFromDominating(nn1);
                                    mDominatingSets[d].RemoveNodeFromDominating(nn2);
                                    mDominatingSets[d].AddNodeToDominating(outn);





                                    mDominatingSetAvaillable.RemoveNodeFromDominating(outn);
                                    mDominatingSetAvaillable.AddNodeToDominating(nn1);
                                    mDominatingSetAvaillable.AddNodeToDominating(nn2);


                                    mUsedNodes[outn] = d;
                                    mUsedNodes[nn1] = -1;
                                    mUsedNodes[nn2] = -1;

                                return true;

                                }
                            }
                        }
                    }
                }
                
            return false;
        
        }

        public bool CheckAll2Out1InFast() {

            int CheckRes;
            int nn1, nn2;

            int counter = 0;
            int mnDom;
            List<int> DualCover;
            DominatingSet cDom;
            List<int> MaxTwoCoverForN1;
            List<int>[] AllOneCover;
            List<int>[] AllTwoCover;

            List<int> Potential;
            int outn1;
            List<int>[] CalculatedDualCover = new List<int>[mInstance.NumberOfNodes* mInstance.NumberOfNodes];

            //Array.Fill<List<int>>(CalculatedDualCover, null);


            for (int d = 0; d < mDominatingSets.Count; d++)
                {
                    cDom = mDominatingSets[d];

                    AllOneCover = new List<int>[cDom.Nodes.Count];
                    AllTwoCover = new List<int>[cDom.Nodes.Count];

                    for (int n = 0; n < mDominatingSets[d].Nodes.Count; n++) {
                        AllOneCover[n] = new List<int>();
                        AllTwoCover[n] = new List<int>();
                        cDom.GetOneAndTwoCoverForNode(cDom.Nodes[n],  out AllOneCover[n],  out AllTwoCover[n]);
                    }


                    for (int io = 0; io < mDominatingSetAvaillable.Nodes.Count; io++)
                    {
                        outn1 = mDominatingSetAvaillable.Nodes[io];
                        Potential = new List<int>();

                        for (int n = 0; n < cDom.Nodes.Count; n++)
                        {
                            if (cDom.NodeCoversAllNodes(outn1, AllOneCover[n]))
                            {
                                Potential.Add(n);
                            }
                        }

                        if (Potential.Count < 2)
                            continue;

                        for (int n1 = 0; n1 < Potential.Count; n1++)
                        {
                            for (int n2 = n1 + 1; n2 < Potential.Count; n2++)
                            {
                                nn1 = cDom.Nodes[Potential[n1]];
                                nn2 = cDom.Nodes[Potential[n2]];

                            if (CalculatedDualCover[nn1*mInstance.NumberOfNodes + nn2] == null)
                                CalculatedDualCover[nn1 * mInstance.NumberOfNodes + nn2] = cDom.GetDualCoverForNodes(nn1, nn2, AllTwoCover[Potential[n1]]);
                            
                                DualCover = CalculatedDualCover[nn1 * mInstance.NumberOfNodes + nn2];
                                if (cDom.NodeCoversAllNodes(outn1, DualCover))
                                {


            //                    Console.WriteLine("remove");
                                    mDominatingSets[d].RemoveNodeFromDominating(nn1);
                                    mDominatingSets[d].RemoveNodeFromDominating(nn2);
                                    mDominatingSets[d].AddNodeToDominating(outn1);


                                    mDominatingSetAvaillable.RemoveNodeFromDominating(outn1);
                                    mDominatingSetAvaillable.AddNodeToDominating(nn1);
                                    mDominatingSetAvaillable.AddNodeToDominating(nn2);


                                    mUsedNodes[outn1] = d;
                                    mUsedNodes[nn1] = -1;
                                    mUsedNodes[nn2] = -1;

                                    return true;

                                }

                            }
                        }

                    }
                
            }
                
            return false;
        
        }


        public bool Check2Out1In(int DomNode1, int DomNode2, int OutNode ,List<int> iUniqueCoveredDom)
        {

            if (mUsedNodes[DomNode1] == -1)
                return false;
            if (mUsedNodes[DomNode2] == -1)
                return false;

            if (mUsedNodes[DomNode1] != mUsedNodes[DomNode2])
                return false;
            if (mUsedNodes[OutNode] != -1)
                return false;


            DominatingSet cDom = mDominatingSets[mUsedNodes[DomNode1]];


            List<int> UniqueCoveredDom;

                UniqueCoveredDom = iUniqueCoveredDom;


            if (!mInstance.NodeCoversAllNodes(OutNode, UniqueCoveredDom))
                return false;
            else
                return true;

        }


        public bool CheckAllSwaps() {

            List<int> insideUniqueCover;
            List<int> cAllNodes = new List<int> ();
            List<int> Unnec;
            int i;

            for (int ii = 0; ii < mInstance.NumberOfNodes; ii++)
                cAllNodes.Add(ii);

            MD_DSP_Problem.shuffle<int>(cAllNodes, mGenerator);
            for (int ii = 0; ii < mInstance.NumberOfNodes; ii++) {

                i = cAllNodes[ii];
                if (mUsedNodes[i] != -1) {

                    insideUniqueCover = mDominatingSets[mUsedNodes[i]].GetUniqueCoverForNode(i);
                    //                    if ((mDominatingSetAvaillable.Nodes.Count != mAvailableNodes.Count) ||
                    //                       (mDominatingSetAvaillable.Nodes.Except(mAvailableNodes).ToList().Count != 0))
                    //                        i = i;


                    foreach (int n in mDominatingSetAvaillable.Nodes)
                    {
                        //                        foreach (int n in mAvailableNodes){
                        if (CheckSwap(i, n, insideUniqueCover))
                        {
                            
                            mDominatingSets[mUsedNodes[i]].RemoveNodeFromDominating(i);
                            mDominatingSets[mUsedNodes[i]].AddNodeToDominating(n);
            /*                
                            Unnec = mDominatingSets[mUsedNodes[i]].RemoveUnnecessaryNodes(mGenerator);
                            
                            if (Unnec.Count > 0)
                            {

                    //            Console.WriteLine("Removed Unnec");
                                foreach (int ni in Unnec)
                                {
                                    mUsedNodes[ni] = -1; 
                                    mDominatingSetAvaillable.AddNodeToDominating(ni);
                                }



                            }       
                           /* */
                            mDominatingSetAvaillable.RemoveNodeFromDominating(n);
                            mDominatingSetAvaillable.AddNodeToDominating(i);

                            mUsedNodes[n] = mUsedNodes[i];
                            mUsedNodes[i] = -1;
                            return true;
                        }
                    }
                
                }
            }

            return false;
        }

        public bool CheckAllPushes()
        {

            List<int> insideNode1UniqueCover;
            List<int> insideNode2UniqueCover;
            List<int> NotCoveredNodesOutside;

            List<int> cAllNodes = new List<int>();
            int i,j;
            int Added;
            int Removed;

            for (int ii = 0; ii < mInstance.NumberOfNodes; ii++)
                cAllNodes.Add(ii);

            MD_DSP_Problem.shuffle<int>(cAllNodes, mGenerator);
            for (int ii = 0; ii < mInstance.NumberOfNodes; ii++)
            {

                i = cAllNodes[ii];
                if (mUsedNodes[i] != -1)
                {
                    insideNode1UniqueCover = mDominatingSets[mUsedNodes[i]].GetUniqueCoverForNode(i);

                    foreach (int n in mDominatingSetAvaillable.Nodes)
                    {
                        if (!CheckDominatingAfterSwap(i, n, insideNode1UniqueCover))
                            continue;

                        for (int jj = 0; jj < mInstance.NumberOfNodes; jj++)
                        {
                            if (jj == ii)
                                continue;
                            j = cAllNodes[jj];
                            if (mUsedNodes[j] == -1)
                                continue;
                            if (mUsedNodes[j] == mUsedNodes[i])
                                continue;
                            insideNode2UniqueCover = mDominatingSets[mUsedNodes[j]].GetUniqueCoverForNode(j);

                            if (!mDominatingSets[mUsedNodes[j]].NodeCoversAllNodes(i, insideNode2UniqueCover))
                                continue;

                            NotCoveredNodesOutside = mDominatingSetAvaillable.GetUniqueCoverForNode(n);
                            Added = mDominatingSetAvaillable.NumberOfNewCoveredNodes[j];
                            Removed = NotCoveredNodesOutside.Count;


                            foreach (int rn in NotCoveredNodesOutside)
                            {
                                if ((rn == j) || (mInstance.IsAdjacent(rn, j)))
                                    Removed--;
                            }
                            if (Added - Removed <= 0)
                                continue;

                            mDominatingSets[mUsedNodes[i]].RemoveNodeFromDominating(i);
                            mDominatingSets[mUsedNodes[j]].RemoveNodeFromDominating(j);
                            mDominatingSetAvaillable.RemoveNodeFromDominating(n);


                            mDominatingSets[mUsedNodes[i]].AddNodeToDominating(n);
                            mDominatingSets[mUsedNodes[j]].AddNodeToDominating(i);
                            mDominatingSetAvaillable.AddNodeToDominating(j);

                            int temp = mUsedNodes[n];

                            mUsedNodes[n] = mUsedNodes[i];
                            mUsedNodes[i] = mUsedNodes[j];
                            mUsedNodes[j] = -1;

                            if (!IsValid()) {
                                i = i;
                            }

                            return true;
                        }



                    }
                } 
            }

            return false;
        }



        public MD_DSP_Solution(MD_DSP_Solution iSolution) {

            mInstance = iSolution.mInstance;
            mAvailableNodes = new List<int>(iSolution.mAvailableNodes);
            mUsedNodes = new int[mInstance.NumberOfNodes];
            Array.Copy(iSolution.mUsedNodes, mUsedNodes, mUsedNodes.Length);
            mGenerator = iSolution.mGenerator;
            mObjective = iSolution.mObjective;
            mCurrentCovered = new bool[mInstance.NumberOfNodes];
            mCurrentNumberOfNewNodeCovers = new int[mInstance.NumberOfNodes];
            mDominatingSets = new List<DominatingSet>();

            mDominatingSetAvaillable = new DominatingSet(iSolution.mDominatingSetAvaillable);
            foreach (DominatingSet cDom in iSolution.mDominatingSets) {

                mDominatingSets.Add(new DominatingSet(cDom));
            }
//            mNumNotCovered = iSolution.mNumNotCovered;

        
        }

        public int CalculateObjective() {

            mObjective = mDominatingSets.Count * 10000 + GetResidue();
            return mObjective;
        }

        public void SetGenerator(Random iGenerator)
        {

            mGenerator = iGenerator;
        }

        public bool IsValid() {

            int[] Appears = new int[mInstance.NumberOfNodes];


            for (int i = 0; i < mDominatingSets.Count; i++) {

                if (!mDominatingSets[i].IsValid())
                {
                    Console.WriteLine("Error Dominating set " + i + " Invalid");
                    return false;
                }

                Array.Fill<int>(Appears, 0);

                foreach(int n in   mDominatingSets[i].Nodes) {

                    Appears[n]++;
                }

            }
            for (int i = 0; i < mInstance.NumberOfNodes; i++) {

                if (Appears[i] > 1)
                {
                    Console.WriteLine("***********Error Included Node More Than Once*****************");
                    return false;
                }
            }


            return true;
        }

        public MD_DSP_Solution() { 
            mDominatingSets = new List<DominatingSet>();
        }

        public void AddDominating() {

            int lDom = mDominatingSets.Count - 1;

            foreach (int n in mDominatingSets[lDom].Nodes) {
                mUsedNodes[n] = lDom;
            }
        }

        public void AddDominating(DominatingSet A, List<int> Except = null)
        {

            mDominatingSets.Add(new DominatingSet(A));
            DominatingSet cDom = mDominatingSets[mDominatingSets.Count - 1];
            if (Except != null)
            {
                foreach (int n in Except)
                {
                    cDom.RemoveNodeFromDominating(n);
                }
            }
            int lDom = mDominatingSets.Count - 1;

            foreach (int n in mDominatingSets[lDom].Nodes)
            {
                mUsedNodes[n] = lDom;
            }

            if (Except != null)
            {
                foreach (int n in Except)
                {

                    mUsedNodes[n] = -1;
                }
            }
        }

        public void SetGraph(Graph iGraph) { 
        
            mInstance = iGraph;
            mUsedNodes = new int[iGraph.NumberOfNodes];
            Array.Fill<int>(mUsedNodes, -1);
            mCurrentCovered = new bool[iGraph.NumberOfNodes];
            Array.Fill<bool>(mCurrentCovered, false);
            mAvailableNodes = new List<int>();

            for (int i = 0; i < mInstance.NumberOfNodes; i++) {
                mAvailableNodes.Add(i);
            }
            mCurrentNumberOfNewNodeCovers = new int[iGraph.NumberOfNodes];
        }

        public void InitNewDominating() {

            mDominatingSets.Add(new DominatingSet(mInstance));
            /*
            for (int i = 0; i < mInstance.NumberOfNodes; i++) {
                mCurrentNumberOfNewNodeCovers[i] = mDominatingSetAvaillable.NumberOfNewCoveredNodes[i];
            }
            Array.Fill<bool>(mCurrentCovered, false);
            mNumNotCovered  = mInstance.NumberOfNodes;
            mCurrentDominating = new List<int>();
            mCurrentNumCovering = new int[mInstance.NumberOfNodes];
            Array.Fill<int>(mCurrentNumCovering, 0);
            */
        }
        public void SetStartNodes(List<int> Nodes) {

            mDominatingSets[mDominatingSets.Count - 1].Init(Nodes);
        
        }
        public bool AddNodeToDominating(int index, bool Availlable= true) {

            if (Availlable)
            {
                if (!mDominatingSetAvaillable.RemoveNodeFromDominating(index))
                    return false;
            }

            if (mDominatingSets[mDominatingSets.Count - 1].AddNodeToDominating(index))
                return false;

            return true;
            /*
            
            if (!mCurrentCovered[index])
            {
                foreach (int rn in mInstance.GetEdgesForNode(index))
                {
                    mCurrentNumberOfNewNodeCovers[rn]--;
                }
                mNumNotCovered--;
                mCurrentCovered[index] = true;
            }

            mCurrentNumCovering[index]++;

            foreach (int cn in mInstance.GetEdgesForNode(index)) {
                mCurrentNumCovering[cn]++;
                if (!mCurrentCovered[cn])
                {
                    mCurrentCovered[cn] = true;
                    foreach (int rn in mInstance.GetEdgesForNode(cn))
                    {
                        mCurrentNumberOfNewNodeCovers[rn]--;

                    }
                    mNumNotCovered--;
                }
            }

            mUsedNodes[index] = mDominatingSets.Count;   
            mAvailableNodes.Remove(index);
            mCurrentDominating.Add(index);
            */
            return true;
        }
        public bool IsDominating() { 
        
            return mDominatingSets[mDominatingSets.Count-1].NumCovered == mInstance.NumberOfNodes;
        }

        public bool IsDominating(int Index)
        {

            return mDominatingSets[Index].NumCovered == mInstance.NumberOfNodes;
        }


        public List<int> GetAvaillableThatCoverNewNodes() { 
        
            List<int>   Result = new List<int>();


            foreach (int n in mAvailableNodes) {

                if (mCurrentNumberOfNewNodeCovers[n]>0)
                    Result.Add(n);
            }

            return Result;
        }





        public int[] GetRandomizedMaxCoverAll()
        {


            RCL<int[]> cRCL = new RCL<int[]>(1);
            List<int> Imp = new List<int>();
            int cMin = int.MaxValue;
            int cMax = int.MinValue;
            double cVal;
            double cMaxVal;
            int[] temp;
            DominatingSet cDom;

            int SelectIndex = -1;
            double Coef;

            foreach (int n in mDominatingSetAvaillable.Nodes) 
            {

                for (int d = 0; d < mDominatingSets.Count; d++)
                {

                    cDom = mDominatingSets[d];
                    if (!cDom.Complete)
                    {
                        if (cDom.NumberOfNewCoveredNodes[n] > 0)
                        {

                            temp = new int[2];

                            temp[0] = n;
                            temp[1] = d;
                            cRCL.Add(temp, cDom.NumberOfNewCoveredNodes[n]);

                        }
                    }
                }
               
            }

            if (cRCL.CurrentSize == 0)
                return null;

            return cRCL.GetCandidate(mGenerator.Next() % cRCL.CurrentSize);
        }



        public int GetRandomizedMaxCover()
        {


            RCL<int> cRCL = new RCL<int>(1);
            List<int> Imp = new List<int>();
            int cMin = int.MaxValue;
            int cMax = int.MinValue;
            double cVal;
            double cMaxVal;

            int SelectIndex = -1;
            double Coef;

            foreach (int n in mDominatingSetAvaillable.Nodes)
            {

                if (mDominatingSets[mDominatingSets.Count-1].NumberOfNewCoveredNodes[n] > 0) {

                    cRCL.Add(n, mDominatingSets[mDominatingSets.Count - 1].NumberOfNewCoveredNodes[n]);

                }
            }

            if (cRCL.CurrentSize == 0)
                return -1;

            return cRCL.GetCandidate(mGenerator.Next()%cRCL.CurrentSize);
        }
        public void SetAvaillable(List<int> iAvaillable) {

            mAvailableNodes = iAvaillable;
            mDominatingSetAvaillable = new DominatingSet(iAvaillable, mInstance);
        }

        public int GetResidue()
        {
            bool[] cCovered = new bool[mInstance.NumberOfNodes];
            int Residue;
            Array.Fill<bool>(cCovered, false);

            foreach (int n in mAvailableNodes) {

                cCovered[n] = true;
                foreach (int cn in mInstance.GetEdgesForNode(n)) {

                    cCovered[cn] = true;
                }
            }
            Residue = 0;

            for (int i = 0; i < mInstance.NumberOfNodes; i++) {

                if (cCovered[i])
                    Residue++;
            }

            return Residue;
        }


    }
}
