using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MD_DSP
{
    internal class MD_DSP_Experiments
    {
        int mPopulationSize;
        int mK;
        int mMinSize;
        int mMaxStag;
        int mBachSize;
        MD_DSP_Problem.MD_DSP_Local mLocalSearchType;
        MD_DSP_Problem.MD_DSP_Metaheuristic mMetaheuristic;


        int     mMaxIterations;
        long  mMaxTime;
        int     mMaxTotalStag;
        string mOutputDirectory;
        List<MD_DSP_Problem> mProblems;
        public MD_DSP_Problem.MD_DSP_Local LocalSearchType { 
            get { return mLocalSearchType; }
            set { mLocalSearchType = value; }
        }

        public MD_DSP_Problem.MD_DSP_Metaheuristic Metaheuristic { 
        
            get { return mMetaheuristic; }
            set { mMetaheuristic = value; }
        }

        public int PopulationSize
        {
            get { return mPopulationSize; }
            set {  mPopulationSize = value; }

        }

        public MD_DSP_Experiments() {

            mPopulationSize = 100;
            mK = 5;
            mMaxStag = 10;
            mMinSize = 15;

            mMaxIterations = 30000;
            mMaxTime = 900 *1000;
            mMaxTotalStag = 2000;
            mBachSize = 5;



        }

        public List<double[]> GetBlumTableResult(string FileName) { 
        
            List<double[]> Result = new List<double[]>();
            string[] Lines = File.ReadAllLines(FileName);
            double[] temp;
            string[] words;

            for (int i = 1; i < Lines.Length; i++)
            {

                words = Lines[i].Split(',');

                if (
                    ((Convert.ToDouble(words[0]) > 299) && (Convert.ToDouble(words[0]) < 400))
                    || ((Convert.ToDouble(words[0]) > 599) && (Convert.ToDouble(words[0]) < 700))
                    || ((Convert.ToDouble(words[0]) > 899) && (Convert.ToDouble(words[0]) < 1000))
                    )
                {

                    temp = new double[3];
                    temp[0] = Convert.ToDouble(words[0]);
                    temp[1] = Convert.ToDouble(words[1]);
                    temp[2] = Convert.ToDouble(words[4]);


                    Result.Add(temp);

                }
            }

                return Result;
        }

        public List<double[]> GetBlumTableResultJournal(string FileName)
        {

            List<double[]> Result = new List<double[]>();
            string[] Lines = File.ReadAllLines(FileName);
            double[] temp;
            string[] words;
            double tMax;




            for (int i = 1; i < Lines.Length; i++)
            {

                words = Lines[i].Split(',');


                    temp = new double[4];
                    temp[0] = Convert.ToDouble(words[0]);
                    temp[1] = Convert.ToDouble(words[1]);
                    temp[2] = Convert.ToDouble(words[5]);


                    tMax = Math.Max(Convert.ToDouble(words[2]), Convert.ToDouble(words[3]));
                    tMax = Math.Max(tMax, Convert.ToDouble(words[4]));
                    temp[3] = tMax;

                    Result.Add(temp);

            }

            return Result;
        }




        bool LoadResults(string Filename, long[] Info,bool last = true)
        {
            if (!File.Exists(Filename))
                return false;

            string[] Lines = File.ReadAllLines(Filename);
            char[] sep = { ' ' };
            string[] words;

            if(last)
                words = Lines[Lines.Length - 1].Split(sep);
            else
                words = Lines[0].Split(sep);

            Info[0] = System.Convert.ToInt64(words[0]);
            Info[1] = System.Convert.ToInt64(words[1]);
            Info[2] = System.Convert.ToInt64(words[2]);

            return true;

        }

        public List<double> GetResultsFSSShortPaper(string iInputDirectory,bool last = true, int index = 5) {

            string[] filePaths = Directory.GetFiles(iInputDirectory);
            List<string> filePaths1=null;
            long[] Info;
            List<double> Results=new List<double>();

            int k;
            string[] words = filePaths[0].Split('_');

            filePaths1 =  filePaths.OrderBy(x => Convert.ToInt64(x.Split('_')[index].Replace("n", ""))).ToList();


            double Sum = 0;
            for (int i = 0; i < filePaths1.Count; i++) {

                Info = new long[3];
                if(LoadResults(filePaths1[i], Info,last))
                            Sum += Info[0]/10000;

                if (i % 20 == 19) {
                    
                    Results.Add(Sum/20);
                    Sum = 0;
                }

            }

            return Results;


        }
        
        public void GenerateTableShortPaper(string RootBlum, string RootFSS, string OutputFile)
        {
            List<double[]> ResBlumWS = GetBlumTableResult(RootBlum + "WS.csv");
            List<double[]> ResBlumRandom = GetBlumTableResult(RootBlum + "Random.csv");
            List<double[]> ResBlumBr = GetBlumTableResult(RootBlum + "Br.csv");
            List<double> ResFSSWS = GetResultsFSSShortPaper(RootFSS + "\\WS\\");
            List<double> ResFSSRandom = GetResultsFSSShortPaper(RootFSS + "\\Random\\");
            List<double> ResFSSBr = GetResultsFSSShortPaper(RootFSS + "\\Br\\");
            StreamWriter outFile = new StreamWriter(OutputFile);
            string cLine;


            for (int i = 0; i < ResBlumBr.Count; i++) {


                
                cLine  = ((int)ResBlumRandom[i][0]) +" & ";

                cLine += ResBlumRandom[i][1].ToString("0.00") + " & ";
                cLine += " & ";

                if (ResBlumRandom[i][2]> ResFSSRandom[i])
                    cLine += "\\underline{"+ ResBlumRandom[i][2].ToString("0.00") +"}"+ " & ";
                else
                    cLine += ResBlumRandom[i][2].ToString("0.00") + " & ";

                

                if (ResBlumRandom[i][2] < ResFSSRandom[i])
                    cLine += "\\underline{" + ResFSSRandom[i].ToString("0.00") + "}" + " & ";
                else
                    cLine += ResFSSRandom[i].ToString("0.00") + " & ";



                cLine += " & ";

//                cLine += ResBlumWS[i][1].ToString("0.00") + " & ";


                if (ResBlumWS[i][2] > ResFSSWS[i])
                    cLine += "\\underline{" + ResBlumWS[i][2].ToString("0.00") + "}" + " & ";
                else
                    cLine += ResBlumWS[i][2].ToString("0.00") + " & ";


                if (ResBlumWS[i][2] < ResFSSWS[i])
                    cLine += "\\underline{" + ResFSSWS[i].ToString("0.00") + "}" + " & ";
                else
                    cLine += ResFSSWS[i].ToString("0.00") + " & ";

                cLine += " & ";

//                cLine += ResBlumBr[i][1].ToString("0.00") + " & ";


                if (ResBlumBr[i][2] > ResFSSBr[i])
                    cLine += "\\underline{" + ResBlumBr[i][2].ToString("0.00") + "}" + " & ";
                else
                    cLine += ResBlumBr[i][2].ToString("0.00") + " & ";


                if (ResBlumBr[i][2] < ResFSSBr[i])
                    cLine += "\\underline{" + ResFSSBr[i].ToString("0.00") + "}";
                else
                    cLine += ResFSSBr[i].ToString("0.00");


//                cLine += ResBlumBr[i][2].ToString("0.00") + " & ";
//                cLine += ResFSSBr[i].ToString("0.00") + " & ";
                
                cLine += "\\\\";



                outFile.WriteLine(cLine);


            }

            outFile.Close();
            

        }


        public void GenerateTableJournalPaper(string RootBlum, string RootFSS, string GraphType, string OutputFile)
        {

            List<double[]> ResBlum = GetBlumTableResultJournal(RootBlum + GraphType + ".csv");

            List<double> Current;
            List<List<double>> MyMethods = new List<List<double>>();

            int Her = 5;
            int Met = 8;

            if ((GraphType == "WS") || (GraphType == "BR"))
            {

                Her = 5;
                Met = 8;

            }
            else {

                Her = 4;
                Met = 7;
            }


            Current = GetResultsFSSShortPaper(RootFSS + GraphType + "\\GRASP_None\\MSt2000\\", false, Her);
            MyMethods.Add(Current);


            Current = GetResultsFSSShortPaper(RootFSS +  GraphType + "\\GRASP_Swap\\MSt2000\\", false, Her);
            MyMethods.Add(Current);

            Current = GetResultsFSSShortPaper(RootFSS +  GraphType + "\\GRASP_SwapWith2Out1In\\MSt2000\\", false, Her);
            MyMethods.Add(Current);




            Current = GetResultsFSSShortPaper(RootFSS +GraphType+ "\\GRASP_Swap\\MSt2000\\", true, Her);
            MyMethods.Add(Current);

            Current = GetResultsFSSShortPaper(RootFSS + GraphType + "\\GRASP_SwapWith2Out1In\\MSt2000\\", true, Her);
            MyMethods.Add(Current);


            Current = GetResultsFSSShortPaper(RootFSS  + GraphType + "\\FSS_Swap\\P100_K5_St10_Si15\\", true, Met);
            MyMethods.Add(Current);

            Current = GetResultsFSSShortPaper(RootFSS  + GraphType + "\\FSS_SwapWith2Out1In\\P100_K5_St10_Si15\\", true, Met);
            MyMethods.Add(Current);





            StreamWriter outFile = new StreamWriter(OutputFile);
            string cLine;

            List<double> BlumGreedy = new List<double>();
            List<double> BlumCSM = new List<double>();

            for (int i = 0; i < ResBlum.Count; i++)
            {



                cLine = Convert.ToString((int)ResBlum[i][0]);
                cLine += " & "+  ResBlum[i][1].ToString("0.00");
                cLine += " & " + ResBlum[i][2].ToString("0.00");

                BlumGreedy.Add(ResBlum[i][2]);
                

                cLine += " & " + MyMethods[0][i].ToString("0.00");
                cLine += " & " + (MyMethods[1][i]-MyMethods[0][i]).ToString("0.00");
                cLine += " & " + (MyMethods[2][i]-MyMethods[0][i]).ToString("0.00");
                cLine += " & ";
                BlumCSM.Add(ResBlum[i][3]);


                cLine += " & " + (MyMethods[6][i] - ResBlum[i][3]).ToString("0.00");
                cLine += " & " + (MyMethods[6][i] - MyMethods[3][i]).ToString("0.00");
                cLine += " & " + (MyMethods[6][i] - MyMethods[4][i]).ToString("0.00");
                cLine += " & " + (MyMethods[6][i] - MyMethods[5][i]).ToString("0.00");
                cLine += " & " + MyMethods[6][i].ToString("0.00");

                cLine += " \\\\ ";



                /*

                if (ResBlumRandom[i][2] > ResFSSRandom[i])
                    cLine += "\\underline{" + ResBlumRandom[i][2].ToString("0.00") + "}" + " & ";
                else
                    cLine += ResBlumRandom[i][2].ToString("0.00") + " & ";



                if (ResBlumRandom[i][2] < ResFSSRandom[i])
                    cLine += "\\underline{" + ResFSSRandom[i].ToString("0.00") + "}" + " & ";
                else
                    cLine += ResFSSRandom[i].ToString("0.00") + " & ";
                


                cLine += " & ";

                //                cLine += ResBlumWS[i][1].ToString("0.00") + " & ";


                if (ResBlumWS[i][2] > ResFSSWS[i])
                    cLine += "\\underline{" + ResBlumWS[i][2].ToString("0.00") + "}" + " & ";
                else
                    cLine += ResBlumWS[i][2].ToString("0.00") + " & ";


                if (ResBlumWS[i][2] < ResFSSWS[i])
                    cLine += "\\underline{" + ResFSSWS[i].ToString("0.00") + "}" + " & ";
                else
                    cLine += ResFSSWS[i].ToString("0.00") + " & ";

                cLine += " & ";

                //                cLine += ResBlumBr[i][1].ToString("0.00") + " & ";


                if (ResBlumBr[i][2] > ResFSSBr[i])
                    cLine += "\\underline{" + ResBlumBr[i][2].ToString("0.00") + "}" + " & ";
                else
                    cLine += ResBlumBr[i][2].ToString("0.00") + " & ";


                if (ResBlumBr[i][2] < ResFSSBr[i])
                    cLine += "\\underline{" + ResFSSBr[i].ToString("0.00") + "}";
                else
                    cLine += ResFSSBr[i].ToString("0.00");


                //                cLine += ResBlumBr[i][2].ToString("0.00") + " & ";
                //                cLine += ResFSSBr[i].ToString("0.00") + " & ";

                cLine += "\\\\";
                */


                outFile.WriteLine(cLine);
                if (i % 6 == 5)
                    outFile.WriteLine("\\midrule"); ;



            }


            cLine = " & Average & " + BlumGreedy.Average().ToString("0.00") + " & " + MyMethods[0].Average().ToString("0.00")
                            + " & "+(MyMethods[1].Average() - MyMethods[0].Average()).ToString("0.00")
                            + " & " + (MyMethods[2].Average() - MyMethods[0].Average()).ToString("0.00");
            cLine += " & & " + (-BlumCSM.Average() + MyMethods[6].Average()).ToString("0.00")
                    + " &" + (MyMethods[6].Average() - MyMethods[3].Average()).ToString("0.00")
                    + " &" + (MyMethods[6].Average() - MyMethods[4].Average()).ToString("0.00")
                    + " &" + (MyMethods[6].Average() - MyMethods[5].Average()).ToString("0.00")
                    + " &" + (MyMethods[6].Average()).ToString("0.00") + "\\\\";

            outFile.WriteLine(cLine);

            outFile.Close();
            

        }



        public string GetParamString()
        {
            if(mMetaheuristic == MD_DSP_Problem.MD_DSP_Metaheuristic.FSS)
                return "P"+mPopulationSize + "_K" + mK + "_St" + mMaxStag + "_Si" + mMinSize;
            if(mMetaheuristic == MD_DSP_Problem.MD_DSP_Metaheuristic.GRASP)
                return "MSt" + mMaxTotalStag;

            return "NotParam";

        }


        public void SolveAllInstancesOfSize(int ParallelInstances, int StartIndex, string[] filePaths, string iType, string OutputDir ) {


            MD_DSP_Problem cProblem;
            mProblems.Clear();
            Graph Test;
            char[] Split = new char[] { '\\' };
            string[] words;
            string InstanceName;
            int existFiles = 0;
            string tName;


            mProblems.Clear();





            for (int i = 0; i < ParallelInstances; i++)
            {

                Test = new Graph(filePaths[i + StartIndex], iType);

                cProblem = new MD_DSP_Problem();
                cProblem.SetInstance(Test);
                cProblem.InitRandomGenerator(0);
                cProblem.TimeLimit = mMaxTime;
                cProblem.MaxFullStag = mMaxTotalStag;
                cProblem.LocalSeachType = mLocalSearchType;
                cProblem.MetaheuristicType = mMetaheuristic;


                mProblems.Add(cProblem);
            }

            for (int i = 0; i < ParallelInstances; i++)
            {

                words = filePaths[i + StartIndex].Split(Split);
                InstanceName = words[words.Length - 1];
//                InstanceName = InstanceName.Replace(".txt", "");
//                InstanceName = InstanceName.Replace(".graph", "");

                InstanceName.Replace(".txt", "");
                InstanceName.Replace(".graph", "");


                tName = OutputDir + "Res_" + mProblems[i].GetSolverName() + "_" + InstanceName + ".txt";

                if (!System.IO.File.Exists(tName))
                    break;
                existFiles++;




            }

            if (existFiles == ParallelInstances)
                return;




            Parallel.ForEach(mProblems, Prob =>
            {

                Prob.InitTracking();
                Prob.StartStopWatch();

                if (Prob.MetaheuristicType == MD_DSP_Problem.MD_DSP_Metaheuristic.FSS)
                    Prob.SolveFixSet(mPopulationSize, mK, mMaxIterations, mMaxStag, mMinSize);
                if (Prob.MetaheuristicType == MD_DSP_Problem.MD_DSP_Metaheuristic.GRASP)
                    Prob.SolveGRASP(mMaxIterations);
            }
            );

            for (int i = 0; i < ParallelInstances; i++)
            {

                words = filePaths[i + StartIndex].Split(Split);
                InstanceName = words[words.Length - 1];
//                InstanceName = InstanceName.Replace(".txt", "");
//                InstanceName = InstanceName.Replace(".graph", "");
                InstanceName = InstanceName.Replace(".txt", "");
                InstanceName = InstanceName.Replace(".graph", "");


                mProblems[i].SaveIntermediate(OutputDir + "Res_" + mProblems[i].GetSolverName() + "_" + InstanceName + ".txt");

            }




        }


        public string GetAndCreateOutputDirectory(string iOutputDirBase, string iType) {

            string OutputDir = iOutputDirBase + "\\" + iType + "\\" + mMetaheuristic.ToString() + "_" + mLocalSearchType.ToString() + "\\" + GetParamString() + "\\";



            if (!System.IO.Directory.Exists(iOutputDirBase + "\\" + iType))
            {
                System.IO.Directory.CreateDirectory(iOutputDirBase + "\\" + iType);
            }

            if (!System.IO.Directory.Exists(OutputDir))
            {
                System.IO.Directory.CreateDirectory(OutputDir);
            }




            return OutputDir;


        }
        public void SolveAll(string iInputDirectory, string iOutputDirBase, string iType, bool AllCombinations = false)
        {



            string OutputDir;
            string[] filePaths;
            int ParallelInstances;

            mProblems = new List<MD_DSP_Problem>();
            filePaths = Directory.GetFiles(iInputDirectory);
            Array.Sort(filePaths);

            int Current = 0;
            Current += 20;

            while (Current < filePaths.Length)
            {
                ParallelInstances = (int)Math.Min(mBachSize, filePaths.Length - Current);
                OutputDir = GetAndCreateOutputDirectory(iOutputDirBase, iType);
                SolveAllInstancesOfSize(ParallelInstances, Current, filePaths, iType, OutputDir);
                Current += ParallelInstances;

            }

        }


        public void SolveAllCombinations(string iInputDirectory, string iOutputDirBase, string iType)
        {



            string OutputDir;
            string[] filePaths;
            int ParallelInstances;
            string InstanceName;
            char[] Split = new char[] { '\\' };
            string[] words;
            int TimeLimit;

            MD_DSP_Problem.MD_DSP_Local[] cLocalSearches = { MD_DSP_Problem.MD_DSP_Local.Swap, MD_DSP_Problem.MD_DSP_Local.SwapWith2Out1In };
            MD_DSP_Problem.MD_DSP_Metaheuristic[] cMetaheuristics = { MD_DSP_Problem.MD_DSP_Metaheuristic.GRASP, MD_DSP_Problem.MD_DSP_Metaheuristic.FSS };


//            MD_DSP_Problem.MD_DSP_Local[] cLocalSearches = { MD_DSP_Problem.MD_DSP_Local.None };
//            MD_DSP_Problem.MD_DSP_Metaheuristic[] cMetaheuristics = { MD_DSP_Problem.MD_DSP_Metaheuristic.GRASP};



            mProblems = new List<MD_DSP_Problem>();
            filePaths = Directory.GetFiles(iInputDirectory);
            Array.Sort(filePaths);

            int Current = 0;

            while (Current < filePaths.Length)
            {
                ParallelInstances = (int)Math.Min(mBachSize, filePaths.Length - Current);
                words = filePaths[Current].Split(Split);
                InstanceName = words[words.Length - 1];
                words = InstanceName.Split('_');
                if ((words[0] == "watts") || (words[0] == "barabasi"))
                {
                    words[1] = words[1].Replace("n", "");
                    TimeLimit = Int32.Parse(words[1]) / 2;
                }
                else
                    TimeLimit = Int32.Parse(words[0]) / 2;

                for (int im = 0; im < cMetaheuristics.Length; im++)
                {
                    for (int ils = 0; ils < cLocalSearches.Length; ils++)
                    {
                        mMetaheuristic = cMetaheuristics[im];
                        mLocalSearchType = cLocalSearches[ils];
                        mMaxTime = (int)(TimeLimit * 1000 * 1.5);

                        OutputDir = GetAndCreateOutputDirectory(iOutputDirBase, iType);
                        SolveAllInstancesOfSize(ParallelInstances, Current, filePaths, iType, OutputDir);


                    }
                }

                Current += ParallelInstances;

            }

        }



        public void SolveAllGRASP(string iInputDirectory, string iOutputDirBase, string iType, bool UseLocal)
        {

            string OutputDir = iOutputDirBase + "\\" + iType + "\\GRASP\\";
            string[] filePaths;
            int ParallelInstances;
            string InstanceName;
            char[] Split = new char[] { '\\' };
            string[] words;
            if(UseLocal)
                OutputDir = iOutputDirBase + "\\" + iType + "\\GRASP\\";
            else
                OutputDir = iOutputDirBase + "\\" + iType + "\\Greedy\\";

            Graph Test;
            MD_DSP_Problem cProblem;
            mProblems = new List<MD_DSP_Problem>();

            if (!System.IO.Directory.Exists(iOutputDirBase + "\\" + iType))
            {
                System.IO.Directory.CreateDirectory(iOutputDirBase + "\\" + iType);
            }

            if (!System.IO.Directory.Exists(OutputDir))
            {
                System.IO.Directory.CreateDirectory(OutputDir);
            }

            filePaths = Directory.GetFiles(iInputDirectory);

            Array.Sort(filePaths);

            int Current = 0;

            words = filePaths[0].Split(Split);
            InstanceName = words[words.Length - 1];
            InstanceName.Replace(".txt", "");
            InstanceName.Replace(".graph", "");


            while (Current < filePaths.Length)
            {

                ParallelInstances = (int)Math.Min(mBachSize, filePaths.Length - Current);
                mProblems.Clear();

                for (int i = 0; i < ParallelInstances; i++)
                {

                    Test = new Graph(filePaths[i + Current], iType);

                    cProblem = new MD_DSP_Problem();
                    cProblem.SetInstance(Test);
                    cProblem.InitRandomGenerator(0);
                    cProblem.TimeLimit = mMaxTime;
                    cProblem.MaxFullStag = mMaxTotalStag;
                    mProblems.Add(cProblem);
                }

                Parallel.ForEach(mProblems, Prob =>
                {

                    Prob.InitTracking();
                    Prob.StartStopWatch(); ;
//                    Prob.SolveFixSet(mPopulationSize, mK, mMaxIterations, mMaxStag, mMinSize);
                    Prob.SolveGRASP(mMaxIterations, UseLocal);
                }
                );

                for (int i = 0; i < ParallelInstances; i++)
                {

                    words = filePaths[i + Current].Split(Split);
                    InstanceName = words[words.Length - 1];
                    InstanceName.Replace(".txt", "");
                    InstanceName.Replace(".graph", "");


                    mProblems[i].SaveIntermediate(OutputDir + "Res_" + InstanceName + ".txt");

                }



                Current += ParallelInstances;

            }

        }


    }
}

