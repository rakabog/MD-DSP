using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MD_DSP
{
    internal class MD_DSP_Problem
    {
        public enum MD_DSP_Heuristic { Random=0, MaxCover=1};
        Graph mInstance;
        Random mGenerator;
        MD_DSP_SolutionHolder mSolutionHolder;
        MD_DSP_SetPacking_SolutionHolder mSetPackingSolutionHolder;
        MD_DSP_Solution mSolution;
        MD_DSP_SetPacking_Solution mSetPackingSolution;
        MD_DSP_SetPacking_Solution mSetPackingBestSolution;

        MD_DSP_Solution mBestSolution;

        MD_DSP_Cplex    mSolver;
        MD_DSP_SetPacking_Cplex mSetPackingSolver;
        DominatingSetHolder mDominatingSetHolder;
        long            mTimeLimit;
        int             mMaxFullStag;



        Stopwatch       mStopWatch;
        int             mNumberOfGeneratedSolutions;
        double          mGrowCoef;
        


        List<int> mIntermediateSolutions;
        List<long> mIntermediateSolutionsTimes;
        List<long> mIntermediateSolutionsIterations;

        public DominatingSetHolder iDominatingSetHolder{

            get { return mDominatingSetHolder; }
        
        }
        public void GenerateDominatingSetsBasedOnSolutions() {
            mSolutionHolder.GetDominigSets(out mDominatingSetHolder, out mSetPackingSolutionHolder);
            mSetPackingBestSolution = new MD_DSP_SetPacking_Solution(mSetPackingSolutionHolder.GetSolution(0));
            
            
        }

        public long TimeLimit { 
        
            get { return mTimeLimit; } 
            set {  mTimeLimit = value; }
        }
        public int MaxFullStag
        {
            get { return mMaxFullStag; }
            set {  mMaxFullStag = value; }

        }

        public Stopwatch StopWatch
        {
            get { return mStopWatch; }
            set { mStopWatch = value; }
        
        }
        public void StartStopWatch() { 
        
            mStopWatch = new Stopwatch();
            mStopWatch.Start();
        }
        public Graph Instance
        {
            get { return mInstance; }
            set { mInstance = value; }
        }
        public Random Generator { 
        
            get { return mGenerator; }
            set { mGenerator = value; }
        }

        public void InitTracking()
        {


            mIntermediateSolutions = new List<int>();
            mIntermediateSolutionsTimes = new List<long>();
            mIntermediateSolutionsIterations = new List<long>();


        }
        /*
        public void SetMultiRandomSetPacking(int iterations) {



            for (int i = 0; i < iterations; i++) {

                SolveRandomSetPacking((MD_DSP_Problem.MD_DSP_Heuristic)(i%2));
                if(i %10 == 0)
                    Console.WriteLine(i);
                if (mSolution.GetResidue() == mInstance.NumberOfNodes)
                    i = i;
                mSetPackingSolution.CalculateObjective();
                mSetPackingSolution.GenerateDominatingSetIndexes();

                CheckBest();
                mSetPackingSolutionHolder.AddSolution(mSetPackingSolution);
            }
        }
        */
        /*
        public void SolveRandomSetPacking(MD_DSP_Problem.MD_DSP_Heuristic iHeuristic) {


            mSolution = new MD_DSP_Solution();
            List<int> cCandidates;
            DominatingSet cDom;
            int cIndex;

            mSolution.SetGraph(mInstance);
            mSolution.SetGenerator(mGenerator);
            mSetPackingSolution = new MD_DSP_SetPacking_Solution(mInstance, mDominatingSetHolder);

                while (mSolution.GetResidue() >= mInstance.NumberOfNodes)
                {

                    mSolution.InitNewDominating();
                    while (!mSolution.IsDominating())
                    {

                    if ((iHeuristic == MD_DSP_Heuristic.Random))
                    {
                        cCandidates = mSolution.GetAvaillableThatCoverNewNodes();
                        mSolution.AddNodeToDominating(cCandidates[mGenerator.Next() % cCandidates.Count]);
                    }
                    else
                    {

                        mSolution.AddNodeToDominating(mSolution.GetRandomizedMaxCover());
                    }
                }

                    while (mSolution.RemoveUnnecessaryNodes(mGenerator)) ;
                    mSolution.AddDominating();
                    cDom = mSolution.DominatingSets[mSolution.DominatingSets.Count - 1];

                    mDominatingSetHolder.AddDominatingSet(cDom);
                    cIndex = mDominatingSetHolder.FindIndex(cDom);
                    mSetPackingSolution.AddDominatingSet(cIndex);


                }
            while (mSolution.CheckAllSwaps())
            {

                while (mSolution.GetResidue() >= mInstance.NumberOfNodes)
                {

                    mSolution.InitNewDominating();
                    while (!mSolution.IsDominating())
                    {

                        if ((iHeuristic == MD_DSP_Heuristic.Random))
                        {
                            cCandidates = mSolution.GetAvaillableThatCoverNewNodes();
                            mSolution.AddNodeToDominating(cCandidates[mGenerator.Next() % cCandidates.Count]);
                        }
                        else
                        {

                            mSolution.AddNodeToDominating(mSolution.GetRandomizedMaxCover());
                        }
                    }

                    while (mSolution.RemoveUnnecessaryNodes(mGenerator)) ;
                    mSolution.AddDominating();
                    cDom = mSolution.DominatingSets[mSolution.DominatingSets.Count - 1];

                    mDominatingSetHolder.AddDominatingSet(cDom);
                    cIndex = mDominatingSetHolder.FindIndex(cDom);
                    mSetPackingSolution.AddDominatingSet(cIndex);


                }
            }
                mSolution.CalculateObjective();
                
            

        }
        */
        public bool CheckBest()
        {

            int nValue = mSolution.CalculateObjective();

            if (mBestSolution == null)
            {

                mBestSolution = new MD_DSP_Solution(mSolution);
                mIntermediateSolutions.Add(mBestSolution.Objective);
                mIntermediateSolutionsIterations.Add(mNumberOfGeneratedSolutions);
                mIntermediateSolutionsTimes.Add(mStopWatch.ElapsedMilliseconds);
                Console.WriteLine(" ");
                Console.WriteLine("Value :" + mBestSolution.Objective+ " Iter: "+ mNumberOfGeneratedSolutions+ " Thread :" + Thread.CurrentThread.ManagedThreadId);
                if (!mBestSolution.IsValid()) {

                    Console.WriteLine("*********Error New Best*********");
                }

                return true;
            }
            if (nValue > mBestSolution.Objective)
            {
                mBestSolution = new MD_DSP_Solution(mSolution);
                mIntermediateSolutions.Add(mBestSolution.Objective);
                mIntermediateSolutionsIterations.Add(mNumberOfGeneratedSolutions);
                mIntermediateSolutionsTimes.Add(mStopWatch.ElapsedMilliseconds);
                Console.WriteLine(" ");
                Console.WriteLine("Value :" + mBestSolution.Objective + " Iter: " + mNumberOfGeneratedSolutions +" Time: "+ (mStopWatch.ElapsedMilliseconds/(double)1000).ToString("0.00")+"  Thread :" + Thread.CurrentThread.ManagedThreadId);
                if (!mBestSolution.IsValid())
                {

                    Console.WriteLine("*********Error New Best*********");
                }


                return true;
            }

            return false;

        }




        public bool CheckBest1()
        {

            int nValue = mSetPackingSolution.CalculateObjective();

            if (mSetPackingBestSolution == null) {

                    mSetPackingBestSolution = new MD_DSP_SetPacking_Solution(mSetPackingSolution);
                    mIntermediateSolutions.Add(mSetPackingBestSolution.Objective);
                    mIntermediateSolutionsIterations.Add(mNumberOfGeneratedSolutions);
                    mIntermediateSolutionsTimes.Add(mStopWatch.ElapsedMilliseconds);

                return true;
            }
            if (nValue > mSetPackingBestSolution.Objective)
            {
                mSetPackingBestSolution = new MD_DSP_SetPacking_Solution(mSetPackingSolution);
                mIntermediateSolutions.Add(mSetPackingBestSolution.Objective);
                mIntermediateSolutionsIterations.Add(mNumberOfGeneratedSolutions);
                mIntermediateSolutionsTimes.Add(mStopWatch.ElapsedMilliseconds);

                Console.WriteLine("Value :" + mSetPackingBestSolution.Objective);
                return true;
            }

            return false;

        }


        public MD_DSP_Problem() { 
        
            mSolutionHolder = new MD_DSP_SolutionHolder();
            
            mBestSolution = null;
        }
        public void SetInstance(Graph iInsatance) { 
        
            mInstance = iInsatance;
            mSolutionHolder.Instance = mInstance;
            mDominatingSetHolder = new DominatingSetHolder(iInsatance);
        }
        public void InitRandomGenerator(int Seed) { 
        
            mGenerator = new Random(Seed);
            mSolutionHolder.Generator = mGenerator;
        }

        public void SolveGreedy() {


            mSolution = new MD_DSP_Solution();
            mSolution.SetGraph(mInstance);
            mSolution.SetGenerator(mGenerator);
            mSolution.InitGreedy();

            while (mSolution.GenerateNewDominating());

//            Console.WriteLine(mSolution.DominatingSets.Count);
            if (!mSolution.IsValid()) {
                Console.WriteLine("Error Greedy");
            }
                
        }

        public void SolveGreedyExpanded() {

            int[] cSel;
            int counter = 0;
            int delDom;
            List<int> NotComplete = new List<int>();
            List<int> Redundant;
            int MaxNodes;
            int MaxNodesIndex;
            List<int> cZeroCovering;

            mSolution = new MD_DSP_Solution();
            mSolution.SetGraph(mInstance);
            mSolution.SetGenerator(mGenerator);
            mSolution.InitGreedyExpanded();


            while (true)
            {

                cSel = mSolution.GetRandomizedMaxCoverAll();

                while (cSel != null)
                {

                    
                    if (mSolution.DominatingSets[cSel[1]].AddNodeToDominating(cSel[0]))
                        mSolution.AvailableNodes.Remove(cSel[0]);
                        



                    if (mSolution.IsDominating(cSel[1]))
                    {
                        Redundant = mSolution.DominatingSets[cSel[1]].RemoveUnnecessaryNodes(mGenerator);
                        mSolution.DominatingSets[cSel[1]].Complete = true;

                        foreach(int n in Redundant)
                            mSolution.AvailableNodes.Add(n);
                        
                    }
/*                    
                    cZeroCovering = mSolution.GetZeroCover();
                    if (cZeroCovering.Count > 0) {

                        mSolution.InitNewDominating();
                        mSolution.AddNodeToDominating(cZeroCovering[mGenerator.Next() % cZeroCovering.Count]);
                        mSolution.AddDominating();

                    }
                    /**/
                    cSel = mSolution.GetRandomizedMaxCoverAll();

                }

                counter = 0;
                NotComplete.Clear();

                for (int d = 0; d < mSolution.DominatingSets.Count; d++)
                {

                    if (!mSolution.DominatingSets[d].Complete)
                        NotComplete.Add(d);
                }

                if (NotComplete.Count != 0)
                {

                    delDom = NotComplete[mGenerator.Next() % NotComplete.Count];

                    MaxNodes = mSolution.DominatingSets[NotComplete[0]].Nodes.Count;
                    MaxNodesIndex = 0;



                    for (int ii = 0; ii < NotComplete.Count; ii++) {

                        if (MaxNodes < mSolution.DominatingSets[NotComplete[ii]].Nodes.Count) {

                            MaxNodes = mSolution.DominatingSets[NotComplete[ii]].Nodes.Count;
                            MaxNodesIndex = ii;
                        }
                    }

                    delDom = MaxNodesIndex;
                    foreach (int n in mSolution.DominatingSets[delDom].Nodes)
                        mSolution.AvailableNodes.Add(n);

                    mSolution.DominatingSets.RemoveAt(delDom);
                }
                else
                    break;
            }

            Console.WriteLine(mSolution.DominatingSets.Count);


            if (!mSolution.IsValid())
                Console.WriteLine("Error Greedy Expand");

        }


        public void SolveGreedyFix(List<List<int>> FixSet, MD_DSP_Solution BaseSolution)
        {

            List<int> NotEmpty = new List<int>();
            List<int> Except;
            mSolution = new MD_DSP_Solution();
            mSolution.SetGraph(mInstance);
            mSolution.SetGenerator(mGenerator);
            
            mSolution.InitGreedy();
            mSolution.RemoveFixFromAvaillable(FixSet);

            for (int i = 0; i < FixSet.Count; i++) {

                if (FixSet[i].Count() > 0)
                    NotEmpty.Add(i);
            }

            MD_DSP_Problem.shuffle<int>(NotEmpty, mGenerator);

            int counter=0;
            int counter2 = 0;
            foreach (int i in NotEmpty) {
               
                if (BaseSolution.DominatingSets[i].Nodes.Count == FixSet[i].Count)
                {
                    
                    mSolution.AddDominating(BaseSolution.DominatingSets[i]);
                    continue;
                }
               
                if (BaseSolution.DominatingSets[i].Nodes.Count - FixSet[i].Count < (double)BaseSolution.DominatingSets[i].Nodes.Count/2) {

                    Except = BaseSolution.DominatingSets[i].Nodes.Except(FixSet[i]).ToList();
                    mSolution.AddDominating(BaseSolution.DominatingSets[i],Except);
                    mSolution.CompleteDominating();
                    continue;
                }
/*  */
                mSolution.GenerateNewDominatingFix(FixSet[i]);
            }
//            foreach (List<int> pDom in FixSet) {
//                mSolution.GenerateNewDominatingFix(pDom);
//            }
            while (mSolution.GenerateNewDominating()) ;

            if (!mSolution.IsValid())
            {
                Console.WriteLine("Error Greedy");
            }

        }
        public void SolveGRASP(int iNumRuns, bool UseLocal=true)
        {
            bool more;
            int Stag = 0;


            InitTracking();
            mStopWatch = new Stopwatch();
            mStopWatch.Start();

            mSolutionHolder = new MD_DSP_SolutionHolder(100);
            mSolutionHolder.Instance = mInstance;
            mNumberOfGeneratedSolutions = 0;
            
            for (int i = 0; i < iNumRuns; i++)
            {
                mNumberOfGeneratedSolutions++;
                more = UseLocal;
                mNumberOfGeneratedSolutions++;
                SolveGreedy();
                mSolution.CalculateObjective();
                while (more)
                {
                    while (mSolution.ImproveSwap())
                    mSolution.CalculateObjective();
                    more = false;
                }

                
                if (CheckBest())
                {
                    Console.WriteLine("New best iteration " + i); ;
                    Stag = 0;
                }
                else{
                    Stag++;
                }
                if (Stag > mMaxFullStag) {

                    break;
                }
                if (mStopWatch.ElapsedMilliseconds >= mTimeLimit)
                    break;

                mSolutionHolder.Add(mSolution);
            }

            mIntermediateSolutions.Add(mBestSolution.Objective);
            mIntermediateSolutionsIterations.Add(mNumberOfGeneratedSolutions);
            mIntermediateSolutionsTimes.Add(mStopWatch.ElapsedMilliseconds);
        }




        public void MultiRun(int iNumRuns) {
            bool more = true;
            int Prev = -1;
            int count;
            mSolutionHolder = new MD_DSP_SolutionHolder(100);
            mSolutionHolder.Instance = mInstance;
            for (int i = 0; i < iNumRuns; i++) {
                more = true;
//                if (i % 10 == 0)
//                    Console.Write(" " + i);
                mNumberOfGeneratedSolutions++;
                SolveGreedy();
                mSolution.CalculateObjective();
                count = 0;
                while (more)
                {
                    while (mSolution.ImproveSwap()) 
                        ;
                    mSolution.CalculateObjective();

                    if (CheckBest()) 
                        Console.WriteLine("New best iteration " + i + " count " + count); ;


                    more = false;
                    /*
                    if ((count > 0) && (Prev < mSolution.Objective)) {
                        Console.WriteLine("\nImproved by 2out "  + Prev +  "   "  + mSolution.Objective+ " at iteration " + i);
                    }
                    if ((count > 0) && (Prev >= mSolution.Objective))
                    {
                        Console.WriteLine("\nNo improved by 2 out" + i);
                    }
                    */
               
                    Prev = mSolution.Objective;
                         while (mSolution.CheckAll2Out1In()) {
                             mSolution.CalculateObjective();
                             more = true;
                        
                //        if (!mSolution.IsValid()) {
//                            Console.WriteLine("Error 2 out 1 in ");
//                                }

                            if (CheckBest())
                                Console.WriteLine("New best iteration " + i + " count " + count); ;

                    }
                    /**/
                    while (mSolution.GenerateNewDominating()) ;
                    count++;
                    /*   */
                }

                /**/
                if (CheckBest())
                    Console.WriteLine("New best iteration " + i); ;

                mSolutionHolder.Add(mSolution);
                /*
                foreach (DominatingSet Dom in mSolution.DominatingSets) { 
                    mDominatingSetHolder.AddDominatingSet(Dom);
                }
                */
            }
        }

        public void SolveFixSet(int PopulationSize, int K, int MaxIterations, int MaxStag, int MinSize)
        {

            List<int> SolutionIndexes = new List<int>();
            List<int> SelIndexes = new List<int>();
            int BaseIndex;
            int cK;
            bool more = true;
            MD_DSP_Solution BaseSolution;
            //            KPFSCplex Solver;
            int Stag = 0;
            int AddIndex;
            //            int GapZero = 0;
            double SumGap = 0;
            List<List<int>> FixSet;
            int cFixSizeSize;
            double FixCoef = 0.5;
            bool extralocal =false;
            //            int cOldMaxBinVar;
            //            int temp;

            int FullStag = 0;
            
            mStopWatch = new Stopwatch();
            mStopWatch.Start();


            MultiRun(PopulationSize);

            mNumberOfGeneratedSolutions = PopulationSize;
            FullStag = 0;
            while (mNumberOfGeneratedSolutions < MaxIterations)
            {
             
               //Console.WriteLine(mNumberOfGeneratedSolutions);
                SolutionIndexes.Clear();
                for (int j = 0; j < mSolutionHolder.GetNumSolutions(); j++)
                {
                    SolutionIndexes.Add(j);
                }

                BaseIndex = mGenerator.Next() % mSolutionHolder.GetNumSolutions();
                BaseSolution = mSolutionHolder.GetSolution(BaseIndex);
                BaseSolution.CalculateObjective();

                shuffle<int>(SolutionIndexes, mGenerator);
                SelIndexes.Clear();


                cK = 5 + mGenerator.Next() % K;

                if (mSolutionHolder.GetNumSolutions() < cK)
                    cK = mSolutionHolder.GetNumSolutions();


                for (int s = 0; s < cK; s++)
                {
                    SelIndexes.Add(SolutionIndexes[s]);

                }
                cFixSizeSize = (int)(BaseSolution.TotalNodes()* (1 - FixCoef));
    //            if (BaseSolution.TotalNodes()- cFixSizeSize < MinSize)
//                    cFixSizeSize = BaseSolution.TotalNodes() - MinSize;


                FixSet = mSolutionHolder.GetFix(BaseIndex, SelIndexes, cFixSizeSize);
//                MD_DSP_Problem.shuffle<List<int>>(FixSet, mGenerator);
                SolveGreedyFix(FixSet,BaseSolution);
                mSolution.CalculateObjective();


//               while (mSolution.ImproveSwap()) ;
                
                more = true;
                while (more)
                {
                    while (mSolution.ImproveSwap()) ;
                    more = false;
                   
                    if (extralocal)
                    {
                        while (mSolution.ImprovePush())
                        {
                            mSolution.CalculateObjective();
                            more = true;
                        }
                    }
                    /*  */
                }
                /*   */
//                mSolution.CalculateObjective();
//                mSolution.GenerateNewDominating();
                mSolution.CalculateObjective();
                if (!mSolution.IsValid()) {

                    Console.WriteLine("Error after local");
                }
                if (CheckBest()) {
                //    Console.WriteLine("Fix Size: "+ cFixSizeSize);
                }
                AddIndex = mSolutionHolder.Add(mSolution);

                if (AddIndex == -1) {
                    Stag++;
                    FullStag++;
                    if (Stag >= MaxStag) {

                        FixCoef *= 0.5;
                      if (FixCoef * BaseSolution.TotalNodes() < MinSize)
                        {
                            FixCoef /= 0.5;
                            
                          
                        }
                   /*   */  
                        Stag = 0;
                    }
                }
                else {
                    FullStag = 0;
                    Stag = 0;
                }
                
                mNumberOfGeneratedSolutions++;

                if (mNumberOfGeneratedSolutions >= MaxIterations)
                    break;
                if (mStopWatch.ElapsedMilliseconds > mTimeLimit)
                    break;
                if (FullStag > mMaxFullStag)
                    break;

//                Console.WriteLine("Generated: "+ mNumberOfGeneratedSolutions+ " Current: " + mSolution.Objective + " Stag: " + Stag + " FixSet Size:" + cFixSizeSize + " Best: " + mBestSolution.Objective);

                //    SolveGreedyFix(FixSet);
            }

            mIntermediateSolutions.Add(mBestSolution.Objective);
            mIntermediateSolutionsIterations.Add(mNumberOfGeneratedSolutions);
            mIntermediateSolutionsTimes.Add(mStopWatch.ElapsedMilliseconds);
        }

        public void SaveIntermediate(string Filename)
        {

            StreamWriter File = new StreamWriter(Filename);

            for (int i = 0; i < mIntermediateSolutions.Count; i++)
            {

                File.WriteLine(mIntermediateSolutions[i] + " " + mIntermediateSolutionsIterations[i] + " " + mIntermediateSolutionsTimes[i]);
            }
            File.Close();

            /*
            File = new StreamWriter(Filename + "IP");

            for (int i = 0; i < mStagTrack.Count; i++)
            {

                File.WriteLine(mStagTrack[i]);
            }
            File.Close();
            */
        }

        public void SetPackingSolveFixSet(int NumInitSolutions, int PopulationSize, int K, int MaxIterations, int iMaxBinVar, int MaxStag, double MaxCalcTime, double iGrowCoef = 1.2)
        {

            List<int> SolutionIndexes = new List<int>();
            List<int> SelIndexes = new List<int>();
            int BaseIndex;
            int cK;
            MD_DSP_SetPacking_Solution BaseSolution;
            MD_DSP_DomStatus[] cFix;
            MD_DSP_SetPacking_Fix Fix = new MD_DSP_SetPacking_Fix();
//            MD_DSP_SetPacking_Cplex Solver = new MD_DSP_SetPacking_Cplex(mDominatingSetHolder, mInstance);
            //            KPFSCplex Solver;
            int Stag = 0;
            double cMaxCalcTime = MaxCalcTime;
            int AddIndex;
            int cMaxBinVar = mInstance.NumberOfNodes - iMaxBinVar;
            int LastChangeGS = 0;
            int CounterGap = 0;
            int BestFitIndex;
            int TrySolutions;
            int cIndex;
            DominatingSet cDom;
            List<int> cCandidates;
            //            int GapZero = 0;
            double SumGap = 0;
            //            int cOldMaxBinVar;
            //            int temp;


            mGrowCoef = iGrowCoef;
            mStopWatch = new Stopwatch();
            mStopWatch.Start();

            InitTracking();
//            mSetPackingSolutionHolder = new MD_DSP_SetPacking_SolutionHolder(PopulationSize, mDominatingSetHolder, mInstance);
//            mSetPackingSolutionHolder.Generator = mGenerator;
//            mSolutionHolder = new MD_DSP_SolutionHolder(PopulationSize);
//            mSolutionHolder.Generator = mGenerator;
//            mSolutionHolder.Instance = mInstance;
//            mSolver = new MD_DSP_Cplex(mInstance);
//            mSolver.GenerateModel();
            mNumberOfGeneratedSolutions = 0;
//            SetMultiRandomSetPacking(NumInitSolutions);
  
            /*
            for (int i = 0; i < PopulationSize; i++)
            {

                Console.WriteLine("Solution  " + i);
                SolveRandom();
                CheckBest();
                mSolutionHolder.Add(mSolution);

            }
            */
            cMaxBinVar = iMaxBinVar;

            int cFixSize = iMaxBinVar;



            while (mNumberOfGeneratedSolutions < MaxIterations)
            {
                AddIndex = -1;

//                cFixSize = mInstance.NumberOfNodes - cMaxBinVar;

                SolutionIndexes.Clear();
                for (int j = 0; j < mSetPackingSolutionHolder.GetNumSolutions(); j++)
                {
                    SolutionIndexes.Add(j);
                }

                BaseIndex = mGenerator.Next() % mSetPackingSolutionHolder.GetNumSolutions();
                
                BaseSolution = mSetPackingSolutionHolder.GetSolution(BaseIndex); 
                BaseSolution.CalculateObjective();

                shuffle<int>(SolutionIndexes, mGenerator);
                SelIndexes.Clear();


                cK = 5 + mGenerator.Next() % K;

                if (mSetPackingSolutionHolder.GetNumSolutions() < cK)
                    cK = mSetPackingSolutionHolder.GetNumSolutions();


                for (int s = 0; s < cK; s++)
                {
                    SelIndexes.Add(SolutionIndexes[s]);

                }


                cFix = mSetPackingSolutionHolder.GetFix(BaseIndex, SelIndexes, cFixSize, mGenerator);
                Fix.mStatus = cFix;
                Fix.mHotStart = BaseSolution;

                mSetPackingSolver = new MD_DSP_SetPacking_Cplex(mDominatingSetHolder, mInstance);
                mSetPackingSolver.TimeLimit = cMaxCalcTime;

                mSetPackingSolver.GenerateModel(Fix);
                mSetPackingSolver.Solve(Fix);


                if (mSetPackingSolver.Solution != null)
                {
                    mSetPackingSolution = mSetPackingSolver.Solution;
                    if (mSetPackingSolution.GetResidue() == mInstance.NumberOfNodes) {
                        mSolution = new MD_DSP_Solution();
                        mSolution.SetGraph(mInstance);
                        mSolution.SetAvaillable(mSetPackingSolution.GetNotUsedNodes());
                        mSolution.SetGenerator(mGenerator);


                        while (mSolution.GenerateNewDominating()) {
                            cDom = mSolution.DominatingSets[mSolution.DominatingSets.Count - 1];
                            mDominatingSetHolder.AddDominatingSet(cDom);
                            cIndex = mDominatingSetHolder.FindIndex(cDom);
                            mSetPackingSolution.AddDominatingSet(cIndex);
                            mSetPackingSolution.CalculateObjective();
                            Console.WriteLine("****Corrected Objective " + mSetPackingSolution.Objective);

                        }
                   //     while (mSolution.ImproveSwap()) {

                    //        Console.WriteLine("Improve " + mSolution.Objective);
                    //    } 

/*
                        while (mSolution.GetResidue() >= mInstance.NumberOfNodes)
                        {

                            mSolution.InitNewDominating();
                            while (!mSolution.IsDominating())
                            {

                                cCandidates = mSolution.GetAvaillableThatCoverNewNodes();
                                mSolution.AddNodeToDominating(cCandidates[mGenerator.Next() % cCandidates.Count]);

                            }

//                            while (mSolution.RemoveUnnecessaryNodes()) ;

                            mSolution.AddDominating();

                            
                            Console.WriteLine("****Corrected Objective "+ mSetPackingSolution.Objective);
                        }
*/
                    }
                    mSetPackingSolution.GenerateDominatingSetIndexes();
                    mSetPackingSolution.CalculateObjective();
                    if (!mSetPackingSolution.IsValid()) {

                        Console.WriteLine("*****************************************************");
                        Console.WriteLine("*************Error!!!**********************");
                        Console.WriteLine("*****************************************************");
                    }
                    CheckBest();

                    AddIndex = mSetPackingSolutionHolder.AddSolution(mSetPackingSolution);
                    mSetPackingSolutionHolder.CorrectAllocation();
                }
                else {

                    Console.WriteLine("*****No Solution****");
                }

                if (AddIndex == -1)
                    Stag++;
                else
                    Stag = 0;

                Console.WriteLine(" Items: " + cMaxBinVar + " Time: " + cMaxCalcTime + " Current: " + mSetPackingSolution.Objective + " Base: " + BaseSolution.Objective+ " Stag: " + Stag + " Best: " + mSetPackingBestSolution.Objective);
/*
                BestFitIndex = mSolutionHolder.GetBestFit(BaseIndex, Fix);
                if (BestFitIndex < BaseIndex)
                {
                    BaseIndex = BaseIndex;
                    Console.WriteLine("**************Improve base index*************");
                }
                
                mSolver.TimeLimit = cMaxCalcTime;

                cFix.mPartialDominatingSets = Fix;
                cFix.mHotStart = mSolutionHolder.GetSolution(BestFitIndex);
                cFix.mCurrentMaxDom = mBestSolution.DominatingSets.Count;
                mSolver.Solve(cFix);
                

                mNumberOfGeneratedSolutions++;
                Stag++;


                if (mSolver.Solution == null)
                    continue;

                mSolution = mSolver.Solution;
                if (mSolution.CanRemoveNodeFromDoms())
                {
                    Stag = Stag; ;
                }


                while (mSolution.GetResidue() >= mInstance.NumberOfNodes)
                {

                    mSolution.InitNewDominating();
                    while (!mSolution.IsDominating())
                    {

                        cCandidates = mSolution.GetAvaillableThatCoverNewNodes();
                        mSolution.AddNodeToDominating(cCandidates[mGenerator.Next() % cCandidates.Count]);
                    }
                    while (mSolution.RemoveUnnecessaryNodes()) ;
                    mSolution.AddDominating();
                }

                //     mSolution.CalculateObjective();
                SumGap += mSolver.Gap;
                if (mSolver.Gap <= 0.001)
                {
                    CounterGap++;
                }

                mSolution.CalculateObjective();

                if (Math.Abs(mSolver.mObjectiveValue - mSolution.Objective) > 0.001)
                {

                    cK = cK;
                }


                AddIndex = mSolutionHolder.Add(mSolution);

                if (AddIndex != -1)
                {

                    if (mSolution.Objective == BaseSolution.Objective)
                    {
                        if (mSolution.IsSame(BaseSolution))
                        {

                        }
                    }
                }

                if (CheckBest())
                {

                }

                //           Console.WriteLine(" Items: " + cMaxBinVar + "/" + cFix.GetNumStatus(KPFSSolution.KPFSItemStatus.Using) + " In Sol : " + mBestSolution.GetNumberOfUsedItems() + " Stag: " + Stag + " Best : " + mBestSolution.Objective);
                Console.WriteLine(" Items: " + cMaxBinVar + " Time: " + cMaxCalcTime + " Current: " + mSolution.Objective + " Base: " + cFix.mHotStart.Objective + " Stag: " + Stag + " Best: " + mBestSolution.Objective);


                if (AddIndex >= 0)
                {
                    Stag = 0;
                }

                if (Stag >= MaxStag)
                {

                    TrySolutions = mNumberOfGeneratedSolutions - LastChangeGS;

                    if (CounterGap >= TrySolutions * 0.9)
                    {
                        cMaxBinVar = (int)(cMaxBinVar * mGrowCoef);

                        if (cMaxBinVar > mInstance.NumberOfNodes)
                            break;

                    }
                    else
                    {
                        cMaxCalcTime *= 2;
                    }

                    CounterGap = 0;
                    LastChangeGS = mNumberOfGeneratedSolutions;

                    if (cMaxCalcTime > 6.4)
                        break;

                    //   mStagTrack.Add(cMaxCalcTime.ToString() + "  " + mNumberOfSolutionsGenerated + " " + mStopWatch.ElapsedMilliseconds);
                    Stag = 0;
                
            }
                */

                //                if (mBestSolution.Objective == mInstance.Optimal)
                //                    break;
               if (mStopWatch.ElapsedMilliseconds > mTimeLimit)
                    break;
            }
//            mSolver.Dispose();
        }

        

        static public void shuffle<T>(List<T> list, Random nGenerator)
        {
            //            Random rng = new Random();   // i.e., java.util.Random.
            int n = list.Count;        // The number of items left to shuffle (loop invariant).
            while (n > 1)
            {
                int k = nGenerator.Next(n);  // 0 <= k < n.
                n--;                     // n is now the last pertinent index;
                T temp = list[n];     // swap array[n] with array[k] (does nothing if k == n).
                list[n] = list[k];
                list[k] = temp;
            }
        }
    }
}
