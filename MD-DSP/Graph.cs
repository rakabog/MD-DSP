using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MD_DSP
{
    public class Graph
    {

        bool[][]        mAdjacency;
        List<int>[]     mEdgesForNode;
        int             mNumberOfNodes;
        int             mNumberOfEdges;

        public Graph() {

            mNumberOfNodes = 10;
        } 
        public bool IsAdjacent(int NodeA, int  NodeB) {

            return mAdjacency[NodeA][NodeB];
        } 

        public List<int> GetEdgesForNode(int node) { 
            return mEdgesForNode[node];
        }
        public int NumberOfNodes
        {
            get { return mNumberOfNodes; }
        }
        public List<int> GetNotCoveredForList(List<int> iNodes) { 
        
                List<int> Result = new List<int>();
                int[]     cCovered = new int[mNumberOfNodes];

            Array.Fill<int>(cCovered, 0);

            foreach (int cn in iNodes) {
                cCovered[cn]++;
                foreach (int nn in GetEdgesForNode(cn))
                {
                    cCovered[nn]++;
                }
            }

            for (int cn = 0; cn < mNumberOfNodes; cn++) {

                if (cCovered[cn] == 0)
                    Result.Add(cn);
            }
                
            return Result;
        }

        public List<int> GetNodesThatCover(List<int> iNodes) {

            List<int> Result = new List<int>();
            int[] cCovers = new int[mNumberOfNodes];
            
            Array.Fill<int>(cCovers,0);

            foreach (int cn in iNodes) {
                cCovers[cn]++;
                foreach (int nn in GetEdgesForNode(cn))
                {
                    cCovers[nn]++;
                }

            }
            for (int cn = 0; cn < mNumberOfNodes; cn++)
            {

                if (cCovers[cn] > 0)
                    Result.Add(cn);
            }


            return Result;
        }

        public List<int> GetPotentialExtentionToDom(List<int> PartialDom) {
            return GetNodesThatCover(GetNotCoveredForList(PartialDom));
        }

        public int GetMinEdges() {

            int Result = int.MaxValue;

            for (int i = 0; i < mNumberOfNodes; i++) { 
            
                if(Result > mEdgesForNode[i].Count)
                    Result = mEdgesForNode[i].Count;
            }

            return Result;
        
        }

        public List<int> GetNodesWithMinEdges() {

            List<int> Result = new List<int>();
            int MinEdges = int.MaxValue;


            for (int i = 0; i < mNumberOfNodes; i++)
            {
                if (MinEdges > mEdgesForNode[i].Count)
                {

                    Result.Clear();
                    Result.Add(i);
                    MinEdges = mEdgesForNode[i].Count;
                }
                else {

                    if (MinEdges == mEdgesForNode.Count()) { 
                        
                            Result.Add(i);
                    }
                
                }

            }


            return Result;
        }


        public bool NodeCoversAllNodes(int Node, List<int> NeedToCover)
        {

            List<int> Result = new List<int>();

            foreach (int n in NeedToCover)
            {
                if (n == Node)
                    continue;
                if (!IsAdjacent(Node, n))
                    return false;

            }
            return true;
        }


        public Graph(string Filename, string Type = "Rand")
        {
            if ((Type == "BR") || (Type == "WS"))
                LoadBlumGraphType1(Filename);
            if (Type == "Rand")
                LoadBlumGraphType2(Filename);

        }


        public void Allocate() {

            mAdjacency = new bool[mNumberOfNodes][];
            mEdgesForNode = new List<int>[mNumberOfNodes];
            for (int i = 0; i< mNumberOfNodes; i++) {

                mAdjacency[i] = new bool[mNumberOfNodes];
                mEdgesForNode[i] = new List<int>();
                Array.Fill<bool>(mAdjacency[i], false);
            }
        }

        public void LoadBlumGraphType1(string FileName)
        {
            string[]    Lines = File.ReadAllLines(FileName);
            string[]    words;
            int line = 0;
            int cNumberOfEdges = 0;
            int nI, nJ;

            words = Lines[line].Split(' ');
            mNumberOfNodes = Convert.ToInt32(words[0]);
            cNumberOfEdges = Convert.ToInt32(words[1]);
            Allocate();

            line++;
            for (int i = 0; i < cNumberOfEdges; i++) {
                words = Lines[line].Split(' ');
                nI = Convert.ToInt32(words[0]);
                nJ = Convert.ToInt32(words[1]);

                mAdjacency[nI][nJ] = true;
                mAdjacency[nJ][nI] = true;
                mEdgesForNode[nI].Add(nJ);
                mEdgesForNode[nJ].Add(nI);
                line++;
            }
        }
        public void LoadBlumGraphType2(string FileName)
        {
            string[] Lines = File.ReadAllLines(FileName);
            string[] words;
            int line = 0;
            int cNumberOfEdges = 0;
            int nI, nJ;

            words = Lines[line].Split(' ');
            mNumberOfNodes = Convert.ToInt32(words[0]);
            cNumberOfEdges = Convert.ToInt32(words[1]);
            Allocate();

            line++;
            for (int i = 0; i < mNumberOfNodes; i++)
            {
                words = Lines[line].Split(' ');
                for (int j = 0; j < mNumberOfNodes; j++) {

                    if (words[j] == "1") {
                        mAdjacency[i][j] = true;
                        mAdjacency[i][j] = true;
                        mEdgesForNode[i].Add(j);
//                        mEdgesForNode[j].Add(i);
                    }
                }

                line++;
            }
        }



    }
}
