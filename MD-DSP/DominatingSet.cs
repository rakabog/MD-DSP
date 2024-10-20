using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace MD_DSP
{
    internal class DominatingSet
    {
        List<int> mNodes;

        int mNumCovered;

        int[] mUsedNodes;
        int[] mNumberOfCoveringNodes;
        int[] mNumberOfNewCoveredNodes;
        bool mComplete;

        Graph mInstance;


        public bool Complete
        {
            get { return mComplete; }
            set { mComplete = value; }
        }
        public int NumCovered {

            get { return mNumCovered; }
        }
        public List<int> Nodes {
            get { return mNodes; }
        }

        public int[] UsedNodes {

            get { return mUsedNodes; }
        }

        public int[] NumberOfNewCoveredNodes
        {
            get { return mNumberOfNewCoveredNodes; }
        }

        public int[] NumberOfCoveringNodes
        {
            get { return mNumberOfCoveringNodes; }
        }
    
        public DominatingSet(List<int> mNodes, int[] mUsedNodes, Graph mInstance)
        {
            this.mNodes = mNodes;
            this.mUsedNodes = mUsedNodes;
            this.mInstance = mInstance;
        }
        public DominatingSet(Graph iInstance) {

            mInstance = iInstance;
            Allocate();
            Init();
        }

        public DominatingSet(DominatingSet A)
        {

            mInstance = A.mInstance;
            Allocate();

            mNumCovered = A.mNumCovered;
            Array.Copy(A.mNumberOfCoveringNodes, mNumberOfCoveringNodes, mInstance.NumberOfNodes);
            Array.Copy(A.mNumberOfNewCoveredNodes, mNumberOfNewCoveredNodes, mInstance.NumberOfNodes);
            Array.Copy(A.mUsedNodes, mUsedNodes, mInstance.NumberOfNodes);
            mNodes = new List<int>(A.Nodes);
        }


        void Allocate() {

            mNodes = new List<int>();
            mUsedNodes = new int[mInstance.NumberOfNodes];
            mNumberOfCoveringNodes = new int[mInstance.NumberOfNodes];
            mNumberOfNewCoveredNodes = new int[mInstance.NumberOfNodes];


        }
        public void Init() {


            Array.Fill<int>(mUsedNodes, 0);
            Array.Fill<int>(mNumberOfCoveringNodes, 0);
            Array.Fill<int>(mNumberOfNewCoveredNodes, 0);

            mNumCovered = 0;
            mComplete = false;
            for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {
                mNumberOfNewCoveredNodes[i] = mInstance.GetEdgesForNode(i).Count + 1;
                
            }

        }

        public void Init(List<int> iNodes) {

            Array.Fill<int>(mUsedNodes, 0);
            Array.Fill<int>(mNumberOfCoveringNodes, 0);
            Array.Fill<int>(mNumberOfNewCoveredNodes, 0);

            mNumCovered = 0;
            mNodes = new List<int>(iNodes);

            foreach (int n in iNodes) {
                
                mUsedNodes[n] = 1;
                mNumberOfCoveringNodes[n]++;
                foreach(int nc in mInstance.GetEdgesForNode(n))
                    mNumberOfCoveringNodes[nc]++;
            }
            for (int i = 0; i < mInstance.NumberOfNodes; i++) {
                               

                if (mNumberOfCoveringNodes[i] == 0)
                    mNumberOfNewCoveredNodes[i]++;
                else {
                    mNumCovered++;
                }

                foreach (int n in mInstance.GetEdgesForNode(i)) {
                    if (NumberOfCoveringNodes[n]== 0)
                        mNumberOfNewCoveredNodes[i]++;
                }
            }

        
        }

        public DominatingSet(List<int> iNodes, Graph iInstance)
        {
            mInstance = iInstance;
            Allocate();
            
            Init();
            SetNodes(iNodes);
        }


        public void SetNodes(List<int> iNodes) { 
            mNodes = iNodes;

            foreach (int n in iNodes) {
                mUsedNodes[n] = 1;
                mNumberOfCoveringNodes[n]++;
                foreach (int nc in mInstance.GetEdgesForNode(n)) {
                    mNumberOfCoveringNodes[nc]++;
                }
            }
            if (iNodes.Count == mInstance.NumberOfNodes) {

                for (int i = 0; i < mInstance.NumberOfNodes; i++) {
                    mNumberOfNewCoveredNodes[i] = 0;
                }
            }
            mNumCovered = 0;
            for (int i = 0; i < mInstance.NumberOfNodes; i++) {

                if (mNumberOfCoveringNodes[i]>0)
                    mNumCovered++;
            }

            


        }
        public bool IsSame(DominatingSet A) { 
        
            if(A.mNodes.Count != mNodes.Count)
                return false;
            foreach (int n in A.mNodes) {

                if (mUsedNodes[n] != 1)
                    return false;
            }

            return true;
        }

        public bool IsSame(List<int> A)
        {

            if (A.Count != mNodes.Count)
                return false;
            foreach (int n in A)
            {

                if (mUsedNodes[n] != 1)
                    return false;
            }

            return true;
        }
        public bool IsValid()
        {

            int[] Covered = new int[mInstance.NumberOfNodes];
            Array.Fill<int>(Covered, 0);

            foreach (int n in mNodes)
            {

                Covered[n]++;
                foreach (int cn in mInstance.GetEdgesForNode(n))
                    Covered[cn]++;
            }

            for (int cn = 0; cn < mInstance.NumberOfNodes; cn++)
            {
                if (Covered[cn] == 0)
                    return false;
            }
            return true;
        }

        public bool AddNodeToDominating(int index)
        {

            
            if (mUsedNodes[index] == 1)
                return false;


            mNumberOfCoveringNodes[index]++;
            mNodes.Add(index);

            if (mNumberOfCoveringNodes[index] == 1) {

                mNumCovered++;
                mNumberOfNewCoveredNodes[index]--;

                foreach (int rn in mInstance.GetEdgesForNode(index))
                {
                    mNumberOfNewCoveredNodes[rn]--;
                }

            }
            


            foreach (int n in mInstance.GetEdgesForNode(index))
            {
                mNumberOfCoveringNodes[n]++;
                if (mNumberOfCoveringNodes[n] == 1)
                {
                    mNumCovered++;
                    mNumberOfNewCoveredNodes[n]--;
                    foreach (int rn in mInstance.GetEdgesForNode(n))
                    {
                            mNumberOfNewCoveredNodes[rn]--;
                    }
                    
                }



            }
            mUsedNodes[index] = 1;
 
            return true;
        }
        public bool AddNodeToDominating(int index, List<int> NodesOfInterest)
        {
            List<int> UseList;

            if (mUsedNodes[index] == 1)
                return false;


            mNumberOfCoveringNodes[index]++;
            mNodes.Add(index);

            if (mNumberOfCoveringNodes[index] == 1)
            {

                mNumCovered++;
                mNumberOfNewCoveredNodes[index]--;

                if (mInstance.GetEdgesForNode(index).Count < NodesOfInterest.Count)
                    UseList = mInstance.GetEdgesForNode(index);
                else
                    UseList = NodesOfInterest;
                foreach (int rn in UseList)
                {
                    if(mInstance.IsAdjacent(rn, index))
                        mNumberOfNewCoveredNodes[rn]--;
                }

            }



            foreach (int n in mInstance.GetEdgesForNode(index))
            {
                mNumberOfCoveringNodes[n]++;
                if (mNumberOfCoveringNodes[n] == 1)
                {
                    mNumCovered++;
                    mNumberOfNewCoveredNodes[n]--;

                    if (mInstance.GetEdgesForNode(n).Count < NodesOfInterest.Count)
                        UseList = mInstance.GetEdgesForNode(n);
                    else
                        UseList = NodesOfInterest;



                    foreach (int rn in UseList)
                    {
                        if (mInstance.IsAdjacent(rn, n))
                            mNumberOfNewCoveredNodes[rn]--;
                    }

                }



            }
            mUsedNodes[index] = 1;

            return true;
        }



        public bool RemoveNodeFromDominating(int index)
        {

            if (mUsedNodes[index] == 0)
                return false;


            mNumberOfCoveringNodes[index]--;
            mUsedNodes[index] = 0;
            mNodes.Remove(index);

            if (mNumberOfCoveringNodes[index] == 0)
            {
                mNumCovered--;
                foreach (int rn in mInstance.GetEdgesForNode(index))
                {
                    mNumberOfNewCoveredNodes[rn]++;
                }

            }


            foreach (int n in mInstance.GetEdgesForNode(index))
            {
                mNumberOfCoveringNodes[n]--;
                if (mNumberOfCoveringNodes[n] == 0)
                {
                    mNumCovered--;
                    mNumberOfNewCoveredNodes[n]++;

                    foreach (int rn in mInstance.GetEdgesForNode(n))
                    {
                        mNumberOfNewCoveredNodes[rn]++;
                    }

                }
            }
            return true;
        }


        public List<int> GetUniqueCoverForNode(int InsideNode){

            List<int> Result = new List<int>();

            if(mNumberOfCoveringNodes[InsideNode] == 1)
                Result.Add(InsideNode);
            foreach (int n in mInstance.GetEdgesForNode(InsideNode)) {

                if (mNumberOfCoveringNodes[n] ==1) { 
                    Result.Add(n);
                }
            }
            return Result;
        }

        public List<int> GetMaxTwoCoverForNode(int InsideNode)
        {

            List<int> Result = new List<int>();

            if ((mNumberOfCoveringNodes[InsideNode] == 1) || (mNumberOfCoveringNodes[InsideNode] == 2))
                Result.Add(InsideNode);
            foreach (int n in mInstance.GetEdgesForNode(InsideNode))
            {

                if ((mNumberOfCoveringNodes[n] == 1) || (mNumberOfCoveringNodes[n] == 2))
                {
                    Result.Add(n);
                }
            }
            return Result;
        }

        public void GetOneAndTwoCoverForNode(int InsideNode, out List<int> OneCover, out List<int> TwoCover)
        {

            OneCover = new List<int>();
            TwoCover = new List<int>();

            if (mNumberOfCoveringNodes[InsideNode] == 1)
            {
                OneCover.Add(InsideNode);
            }
            else
            {
                if (mNumberOfCoveringNodes[InsideNode] == 2)
                    OneCover.Add(InsideNode);
            }
            foreach (int n in mInstance.GetEdgesForNode(InsideNode))
            {

                if (mNumberOfCoveringNodes[n] == 1)
                {
                    OneCover.Add(n);
                }
                else
                {

                    if (mNumberOfCoveringNodes[n] == 2)
                    {
                        TwoCover.Add(n);
                    }

                }

            }
        }


        public List<int> GetDualCoverForNodes(int InsideNode1, int InsideNode2, List<int> TwoCover1)
        {

            List<int> Result = new List<int>();


            if ((mNumberOfCoveringNodes[InsideNode1] == 2) && mInstance.IsAdjacent(InsideNode1, InsideNode2))
                Result.Add(InsideNode1);
            if ((mNumberOfCoveringNodes[InsideNode2] == 2) && mInstance.IsAdjacent(InsideNode1, InsideNode2))
                Result.Add(InsideNode2);

            foreach (int n in TwoCover1)
            {

                if ((n != InsideNode2) && mInstance.IsAdjacent(n, InsideNode2))
                {
                    Result.Add(n);
                }

            }


            return Result;
        }

            public List<int> GetUniqueCoverForNodes(int InsideNode1, int InsideNode2, List<int> OneCover1, List<int> TwoCover1,
                                                                                  List<int> OneCover2)
        {

            List<int> Result = new List<int>();
            List<int> TwoUnique = new List<int>();
            List<int> CheckNodesOne;
            List<int> CheckNodesTwo;


            if (mNumberOfCoveringNodes[InsideNode1] == 1)
                Result.Add(InsideNode1);
            if (mNumberOfCoveringNodes[InsideNode2] == 1)
                Result.Add(InsideNode2);

            if ((mNumberOfCoveringNodes[InsideNode1] == 2) && mInstance.IsAdjacent(InsideNode1, InsideNode2))
                Result.Add(InsideNode1);
            if ((mNumberOfCoveringNodes[InsideNode2] == 2) && mInstance.IsAdjacent(InsideNode1, InsideNode2))
                Result.Add(InsideNode2);


            if (OneCover1 == null)
                CheckNodesOne = mInstance.GetEdgesForNode(InsideNode1);
            else
                CheckNodesOne = OneCover1;

            if (TwoCover1 == null)
                CheckNodesTwo = mInstance.GetEdgesForNode(InsideNode1);
            else
                CheckNodesTwo = TwoCover1;


            Result.AddRange(CheckNodesOne);


            foreach (int n in CheckNodesTwo) {

                if ((n != InsideNode2) && mInstance.IsAdjacent(n, InsideNode2))
                {
                    Result.Add(n);
                }

            }

            Result.AddRange(OneCover2);


            return Result;
        }


        public List<int> GetNotCoveredNodes()
        {

            List<int> Result = new List<int>();

            for(int n=0; n < mInstance.NumberOfNodes; n++)
            {

                if (mNumberOfCoveringNodes[n] == 0)
                {
                    Result.Add(n);
                }
            }
            return Result;
        }


        public bool NodeCoversAllNodes (int Node, List<int> NeedToCover)
        {

            List<int> Result = new List<int>();

            foreach (int n in NeedToCover)
            {
                if (n == Node)
                    continue;
                if (!mInstance.IsAdjacent(Node, n))
                    return false;

            }
            return true;
        }
        public bool IsDominatingWithoutNode(int index) {

            if (mUsedNodes[index] != 1)
                return true;
            if (mNumberOfCoveringNodes[index] < 2)
                return false;

            foreach (int n in mInstance.GetEdgesForNode(index)) {

                if (mNumberOfCoveringNodes[n] < 2)
                    return false;
            }

            return true;
        }

        public List<int> RemoveUnnecessaryNodes(Random iGenerator) {

            List<int> Result = new List<int>();
            int start = 0;
            List<int> cNodes = new List<int>(mNodes);

            MD_DSP_Problem.shuffle<int>(cNodes, iGenerator);

            foreach(int n in  cNodes) {
                if (IsDominatingWithoutNode(n)) { 
                    Result.Add(n);
                    RemoveNodeFromDominating(n);
                }
            }

            

            return Result;


        }

    }
}



