using ILOG.Concert;
using ILOG.CPLEX;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MD_DSP
{
    internal class MD_DSP_SetPacking_Cplex
    {
        DominatingSetHolder mInstance;
        Graph               mGraph;
        private IIntVar[] x;   // Decision variables
        Cplex cplex;
        private IIntVar[] NotUsed;   // Decision variables
        private IIntVar[] r;   // Decision variables
        double mTimeLimit;
        MD_DSP_SetPacking_Solution mSolution;


        public MD_DSP_SetPacking_Solution Solution { 
        
            get { return mSolution; }
        }
        public double TimeLimit
        {
            get { return mTimeLimit; }
            set { mTimeLimit = value; }
        }

        public MD_DSP_SetPacking_Cplex(DominatingSetHolder iInstance, Graph iGraph)
        {

            mInstance = iInstance;
            this.mGraph = iGraph;
            this.x = x;
            this.cplex = cplex;
            this.mTimeLimit = mTimeLimit;
        }
        public void GenerateVariables()
        {

            int[] xlb = new int[mInstance.DominatingSets.Count];
            int[] xub = new int[mInstance.DominatingSets.Count];

            int[] rlb = new int[mGraph.NumberOfNodes];
            int[] rub = new int[mGraph.NumberOfNodes];



            Array.Fill<int>(xlb, 0);
            Array.Fill<int>(xub, 1);

            Array.Fill<int>(rlb, 0);
            Array.Fill<int>(rub, 1);


            x = cplex.IntVarArray(mInstance.DominatingSets.Count, xlb, xub);


            for (int i = 0; i < mInstance.DominatingSets.Count; i++)
            {
                x[i].Name = "x" + (i);
                
            }

            
            NotUsed = cplex.IntVarArray(mGraph.NumberOfNodes, rlb, rub);
            r = cplex.IntVarArray(mGraph.NumberOfNodes, rlb, rub);

            for (int i = 0; i < mGraph.NumberOfNodes; i++)
            {
                r[i].Name = "r" + (i);
                NotUsed[i].Name = "n" + (i);
            }
            /**/
        }


        void GenerateObjective()
        {

            IObjective objective1;
            ILinearNumExpr expr = cplex.LinearNumExpr();

            expr = cplex.LinearNumExpr();

            for (int i = 0; i < mInstance.DominatingSets.Count; i++)
            {
                expr.AddTerm(10000, x[i]);
                
            }
            for (int i = 0; i < mGraph.NumberOfNodes; i++)
            {
                expr.AddTerm(1, r[i]);

            }

            
            objective1 = cplex.Maximize(expr);
            cplex.Add(objective1);
        }

        private void GenerateFixConstraints(MD_DSP_SetPacking_Fix Fix)
        {
            if (Fix != null) {

                if (Fix.mStatus != null) {

                    for(int i=0; i < mInstance.DominatingSets.Count; i++) { 
                        ILinearIntExpr expr = cplex.LinearIntExpr();
                        if (Fix.mStatus[i] == MD_DSP_DomStatus.Using)
                        {
                            expr.AddTerm(1, x[i]);
                            cplex.AddEq(1, expr);
                        }
                        if (Fix.mStatus[i] == MD_DSP_DomStatus.NotUsing)
                        {
                            expr.AddTerm(1, x[i]);
                            cplex.AddEq(0, expr);
                        }


                    }
                }
            }

        }

        private void GenerateConstraintsResidue()
        {

            ILinearIntExpr expr = cplex.LinearIntExpr();
            
            for (int i = 0; i < mInstance.DominatingSetsContainingNode.Length; i++)
            {
                    expr = cplex.LinearIntExpr();
                    expr.AddTerm(1, NotUsed[i]);

                    foreach (int cDom in mInstance.DominatingSetsContainingNode[i])
                    {

                        expr.AddTerm(1, x[cDom]);
                    }

                    cplex.AddEq(1, expr);
            }

            /*    expr = cplex.LinearIntExpr();

                expr.AddTerm(1, n[i]);


                for (int s = 0; s < mMaxDom; s++)
                {

                    expr.AddTerm(1, x[s][i]);
                }

                cplex.AddEq(1, expr);
            }
*/
            for (int i = 0; i < mGraph.NumberOfNodes; i++)
            {

                expr = cplex.LinearIntExpr();

                expr.AddTerm(1, r[i]);
                expr.AddTerm(-1, NotUsed[i]);
                foreach (int nc in mGraph.GetEdgesForNode(i))
                {
                    expr.AddTerm(-1, NotUsed[nc]);
                }

                cplex.AddGe(0, expr);


            }
            
        }


        private void GenerateConstraints()
        {

            ILinearIntExpr expr = cplex.LinearIntExpr();



            // for all s
            // sum_{i in N} x_si <= 1

            for (int i = 0; i < mInstance.DominatingSetsContainingNode.Length; i++)
            {
                expr = cplex.LinearIntExpr();

                foreach (int cDom in mInstance.DominatingSetsContainingNode[i])
                {

                    expr.AddTerm(1, x[cDom]);
                }

                cplex.AddGe(1, expr);
            }
        }

        public void GenerateModel(MD_DSP_SetPacking_Fix Fix = null)
        {

            cplex = new Cplex();
            GenerateVariables();
            GenerateConstraints();
            GenerateConstraintsResidue();
            if (Fix != null)
                            GenerateFixConstraints(Fix);
            GenerateObjective();
            //            if (Fix != null){
            //                        GenerateFixConstraints(Fix);
            //            }

        }

        public void Solve(MD_DSP_SetPacking_Fix Fix = null)
        {
            //            IIntVar[] startvar = new IIntVar[mMaxDom + mMaxDom * mInstance.NumberOfNodes];
            //            double[] startval = new double[mMaxDom + mMaxDom * mInstance.NumberOfNodes];
            IIntVar[] startvar = null;
            double[] startval = null;



            if (Fix != null)
            {

                if (Fix.mHotStart != null)
                {

                    startvar = new IIntVar[mInstance.DominatingSets.Count];
                    startval = new double[mInstance.DominatingSets.Count];

                    Array.Fill<double>(startval, 0);

                    for (int s = 0; s < mInstance.DominatingSets.Count; s++)
                    {

                        startvar[s] = x[s];

                    }
                    foreach (int iDom in Fix.mHotStart.DominatingSets)
                    {
                        startval[iDom] = 1;

                    }

                    cplex.AddMIPStart(startvar, startval, Cplex.MIPStartEffort.SolveMIP);

                }
            }



         //    cplex.ExportModel("lpex1.lp");

            if (mTimeLimit > 0)
                    cplex.SetParam(Cplex.Param.TimeLimit, mTimeLimit);
//                cplex.SetOut(null);

            

            if (cplex.Solve())
            {

                double[] xres;
                List<int> cDomSets = new List<int>();
                xres = cplex.GetValues(x);

                for (int i = 0; i < xres.Length; i++) {

                    if (Math.Round(xres[i]) == 1) { 
                    
                        cDomSets.Add(i);
                    }
                }

                mSolution = new MD_DSP_SetPacking_Solution(cDomSets, mGraph, mInstance);
                mSolution.CalculateObjective();
//                Console.WriteLine(mSolution.Objective + " Cplex " + cplex.ObjValue);
                /*
                mSolution = new MD_DSP_Solution();
                mSolution.SetGraph(mInstance);
                int[] cUsedNode = new int[mInstance.NumberOfNodes];
                Array.Fill<int>(cUsedNode, -1);

                mObjectiveValue = cplex.ObjValue;
                //                Console.WriteLine("************************************");
                mGap = cplex.GetMIPRelativeGap();

                double[] xres;
                for (int s = 0; s < mMaxDom; s++)
                {
                    xres = cplex.GetValues(x[s]);

                    for (int i = 0; i < mInstance.NumberOfNodes; i++)
                    {


                        if ((int)Math.Round(xres[i]) == 1)
                        {
                            cUsedNode[i] = s;
                        }
                    }

                }
*/



            }
            cplex.Dispose();
        }
    }
}
