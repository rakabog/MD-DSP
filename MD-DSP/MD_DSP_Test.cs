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

        int     mMaxIterations;
        long  mMaxTime;
        int     mMaxTotalStag;
        string mOutputDirectory;
        List<MD_DSP_Problem> mProblems;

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

            mMaxIterations = 20000;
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

        bool LoadResults(string Filename, long[] Info)
        {
            if (!File.Exists(Filename))
                return false;

            string[] Lines = File.ReadAllLines(Filename);
            char[] sep = { ' ' };
            string[] words;

            words = Lines[Lines.Length - 1].Split(sep);

            Info[0] = System.Convert.ToInt64(words[0]);
            Info[1] = System.Convert.ToInt64(words[1]);
            Info[2] = System.Convert.ToInt64(words[2]);

            return true;

        }

        public List<double> GetResultsFSSShortPaper(string iInputDirectory) {

            string[] filePaths = Directory.GetFiles(iInputDirectory);
            long[] Info;
            List<double> Results=new List<double>();
            
            double Sum = 0;
            for (int i = 0; i < filePaths.Length; i++) {

                Info = new long[3];
                if(LoadResults(filePaths[i], Info))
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


        public string GetParamString()
        {
            return "P"+mPopulationSize + "_K" + mK + "_St" + mMaxStag + "_Si" + mMinSize;
        }


        public void SolveAll(string iInputDirectory, string iOutputDirBase, string iType)
        {

            string OutputDir = iOutputDirBase + "\\" + iType + "\\" + GetParamString() + "\\";
            string[] filePaths;
            int ParallelInstances;
            string InstanceName;
            char[]  Split = new char[] { '\\'};
            string[] words;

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
            InstanceName = words[words.Length-1];
            InstanceName.Replace(".txt", "");
            InstanceName.Replace(".graph", "");


            while (Current < filePaths.Length)
            {

                ParallelInstances = (int)Math.Min(mBachSize, filePaths.Length - Current);
                mProblems.Clear();

                for (int i = 0; i < ParallelInstances; i++)
                {

                    Test = new Graph(filePaths[i+Current], iType);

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
                    Prob.SolveFixSet(mPopulationSize, mK, mMaxIterations, mMaxStag, mMinSize);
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

