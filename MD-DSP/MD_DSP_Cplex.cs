using ILOG.Concert;
using ILOG.CPLEX;

namespace MD_DSP
{
    class MD_DSP_Cplex
    {

        Graph mInstance;

        private IIntVar[] y;   // Decision variables
        private IIntVar[][] x;   // Decision variables
        private IIntVar[] n;   // Decision variables
        private IIntVar[] r;   // Decision variables
        Cplex cplex;
        bool mSolved;
        double mTimeLimit;
        public double mObjectiveValue;
        MD_DSP_Solution mSolution;
        int             mMaxDom;
        double mGap;
        public double Gap
        {
            get { return mGap; }

        }


        public MD_DSP_Solution Solution
        {
            get { return mSolution; }
        }
        public void Dispose()
        {

            cplex.End();
        }


        public double TimeLimit
        {
            get { return mTimeLimit; }
            set { mTimeLimit = value; }
        }


        public MD_DSP_Cplex(Graph iInstance)
        {
            mInstance = iInstance;
            mTimeLimit = 0;
            //            GenerateModel();
        }
        public void GenerateFixConstraints(MD_DSP_Fix  Fix)
        {

            int[] NotUsed = new int[mInstance.NumberOfNodes];
            List<int> PotExt;
            Array.Fill<int>(NotUsed, 0);
            int acounter = 0;
            bool IsDominating;
            for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {
                for (int s = 0; s < mMaxDom; s++)
                {
                    x[s][i].UB = 1;
                    x[s][i].LB = 0;
                }
            }


            for (int s = 0; s < Fix.mPartialDominatingSets.Count; s++)
            {
                
                if(Fix.mHotStart == null)
                    IsDominating = false;
                else
                    IsDominating = Fix.mPartialDominatingSets[s].Count == Fix.mHotStart.DominatingSets[s].Nodes.Count;

                if (IsDominating)
                {
                    acounter++;
                    for (int i = 0; i < mInstance.NumberOfNodes; i++)
                    {
                        x[s][i].UB = 0;
                        x[s][i].LB = 0;
                    }


                }
                else {

                    PotExt = mInstance.GetPotentialExtentionToDom(Fix.mPartialDominatingSets[s]);
                
                }
                foreach (int i in Fix.mPartialDominatingSets[s])
                {

                    x[s][i].UB = 1;
                    x[s][i].LB = 1;
                    NotUsed[i]++;
                }
            }
            
            for (int s = Fix.mPartialDominatingSets.Count + 1; s < mMaxDom; s++)
            {
             

                for (int i = 0; i < mInstance.NumberOfNodes; i++)
                {
                    x[s][i].UB = 0;
                    x[s][i].LB = 0;


                }
            }
            /**/
        }
        public void GenerateModel(MD_DSP_Fix Fix = null)
        {

            cplex = new Cplex();
            GenerateVariables();
            GenerateConstraints();
            GenerateConstraintsResidue();
            if(Fix!= null)
                 GenerateFixConstraints(Fix);
            GenerateObjective();
//            if (Fix != null){
//                        GenerateFixConstraints(Fix);
//            }
            
        }

        private void GenerateVariables()
        {
            mMaxDom = mInstance.GetMinEdges() + 1;
//            mMaxDom = 2;

            int[] ylb = new int[mMaxDom];
            int[] yub = new int[mMaxDom];
            int[] xlb = new int[mInstance.NumberOfNodes];
            int[] xub = new int[mInstance.NumberOfNodes];
            


            Array.Fill<int>(ylb, 0);
            Array.Fill<int>(yub, 1);
            Array.Fill<int>(xlb, 0);
            Array.Fill<int>(xub, 1);

            y = cplex.IntVarArray(mMaxDom, ylb, yub);
            n = cplex.IntVarArray(mInstance.NumberOfNodes, xlb, xub);
            r = cplex.IntVarArray(mInstance.NumberOfNodes, xlb, xub);

            for (int s = 0; s < mMaxDom; s++)
            {
                y[s].Name = "y" + (s);
            }
            

            for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {
                r[i].Name = "r" + (i);
                n[i].Name = "n" + (i);
            }

            
            x = new IIntVar[mMaxDom][];

            for (int s = 0; s < mMaxDom; s++)
            {
                x[s] = cplex.IntVarArray(mInstance.NumberOfNodes, xlb, xub); ;
            }

            for (int s = 0; s < mMaxDom; s++)
            {
                for (int i = 0; i < mInstance.NumberOfNodes; i++)
                {
                    x[s][i].Name = "x" + (s)+"_"+(i);
                }
            }


        }
        void GenerateObjective()
        {

            IObjective objective1;
            ILinearNumExpr expr = cplex.LinearNumExpr();

            expr = cplex.LinearNumExpr();

            for (int i = 0; i < mMaxDom; i++)
            {
                expr.AddTerm(10000, y[i]);
            }
            
            for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {
                expr.AddTerm(1, r[i]);
            }
            /**/


            objective1 = cplex.Maximize(expr);
            cplex.Add(objective1);
        }

        private void GenerateConstraintsResidue()
        {

            ILinearIntExpr expr = cplex.LinearIntExpr();
            for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {
                expr = cplex.LinearIntExpr();

                expr.AddTerm(1, n[i]);


                for (int s = 0; s < mMaxDom; s++)
                {

                    expr.AddTerm(1, x[s][i]);
                }

                cplex.AddEq(1, expr);
            }

            for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {

                expr = cplex.LinearIntExpr();

                expr.AddTerm(1, r[i]);
                expr.AddTerm(-1, n[i]);
                foreach (int nc in mInstance.GetEdgesForNode(i))
                {
                    expr.AddTerm(-1, n[nc]);
                }

                cplex.AddGe(0, expr);


            }
        }
            private void GenerateConstraints()
        {

            ILinearIntExpr expr = cplex.LinearIntExpr();
            ILinearNumExpr exprNum = cplex.LinearNumExpr();



            // for all s
            // sum_{i in N} x_si <= 1
            for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {
                expr = cplex.LinearIntExpr();
                for (int s = 0; s < mMaxDom; s++)
                {
                    
                    expr.AddTerm(1, x[s][i]);

                }

                cplex.AddLe(expr, 1);
            }
            // y_s >= x_si
            for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {
                for (int j = 0; j < mMaxDom; j++)
                {
                    expr = cplex.LinearIntExpr();
                    expr.AddTerm(-1, x[j][i]);
                    expr.AddTerm(1, y[j]);

                    cplex.AddGe(expr, 0);

                }
            }
            for (int i = 0; i < mInstance.NumberOfNodes; i++)
            {
                for (int j = 0; j < mMaxDom; j++)
                {


                    expr = cplex.LinearIntExpr();
                    expr.AddTerm(1, x[j][i]);
                    expr.AddTerm(-1, y[j]);

                    foreach (int nc in mInstance.GetEdgesForNode(i))
                    {
                        expr.AddTerm(1, x[j][nc]);
                    }

                    cplex.AddGe(expr, 0);

                }
            }
            /*
            for (int s = 1; s < mMaxDom; s++) {

                expr = cplex.LinearIntExpr();
                expr.AddTerm(1, y[s]);
                expr.AddTerm(-1, y[s-1]);

                cplex.AddLe(expr, 0);


            }
            */
        }


        public void Solve(MD_DSP_Fix Fix = null)
        {
//            IIntVar[] startvar = new IIntVar[mMaxDom + mMaxDom * mInstance.NumberOfNodes];
//            double[] startval = new double[mMaxDom + mMaxDom * mInstance.NumberOfNodes];
            IIntVar[] startvar = null;
            double[] startval = null;


            if (Fix != null) {

                if (Fix.mPartialDominatingSets != null)
                    GenerateFixConstraints(Fix);
            }


            if (Fix != null){

                    if (Fix.mHotStart != null){

                    startvar = new IIntVar[mMaxDom+ mMaxDom*mInstance.NumberOfNodes];
                    startval = new double[mMaxDom + mMaxDom * mInstance.NumberOfNodes];

                    Array.Fill<double>(startval, 0);
                    
                    for (int s = 0; s < mMaxDom; s++){

                        startvar[s] = y[s];
                        if (s < Fix.mHotStart.DominatingSets.Count)
                        {
                            startval[s] = 1;
                        }
                    }
                    

                    //                    for (int s = 0; s < mMaxDom; s++)
                    for (int s = 0; s < mMaxDom; s++)
                    {

                        for (int i = 0; i < mInstance.NumberOfNodes; i++)
                        {
                            startvar[mMaxDom + s* mInstance.NumberOfNodes+ i] = x[s][i];

                        }
                        for (int i = 0; i < mInstance.NumberOfNodes; i++)
                        {

                            if (Fix.mHotStart.UsedNodes[i] != -1)
                                startval[ mMaxDom + Fix.mHotStart.UsedNodes[i] * mInstance.NumberOfNodes + i] = 1;

                        }
                    }

                    cplex.AddMIPStart(startvar, startval, Cplex.MIPStartEffort.SolveMIP);

                }
               
                
            }


//            cplex.ExportModel("lpex1.lp");

            if (mTimeLimit > 0)
                cplex.SetParam(Cplex.Param.TimeLimit, mTimeLimit);
//            cplex.SetOut(null);



            if (cplex.Solve())
            {
                mSolution = new MD_DSP_Solution();
                mSolution.SetGraph(mInstance);
                int[]     cUsedNode = new int[mInstance.NumberOfNodes];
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

                mSolution.CreateSolutionBasedOnUsedNodes(cUsedNode);
                mSolution.CalculateObjective();
//                    Console.Write("CPLEX Solution value:" + cplex.ObjValue + " Convert solution value:" + mSolution.Objective+"  Gap :" + cplex.GetMIPRelativeGap().ToString("0.0000") + cplex.Ncols + " Time Limit:" + mTimeLimit);
                //                Console.WriteLine("Num Nodes Visited: " + cplex.Nnodes + "  Num Iter :" + cplex.Niterations + " Time Limit:" + mTimeLimit+ "****************");
                //                Console.WriteLine("************************************");
                /*
                                double[] xres = cplex.GetValues(x);

                                for (int i = 0; i < mInstance.NumItems; i++)
                                {

                                    if ((int)Math.Round(xres[i]) == 1)
                                    {
                                        //                        System.Console.WriteLine("x" + i + " " + xres[i]);
                                        mSolution.SetStatusItem(i, KPFSSolution.KPFSItemStatus.Using);
                                    }
                                    else
                                    {

                                        mSolution.SetStatusItem(i, KPFSSolution.KPFSItemStatus.NotUsing);
                                    }
                                }
                            }
                            else
                            {
                                mSolved = false;
                                mSolution = null;
                          //      Console.WriteLine("Failed to find a solution.");
                            }
                        */
                //           cplex.End();
            }


        }
            

    /*
    public void GenerateFixConstraints(KPFSCplexEXT Fix)
    {

        KPFSSolution.KPFSItemStatus[] fStates = new KPFSSolution.KPFSItemStatus[Fix.mStates.Length];


        for (int i = 0; i < Fix.mStates.Length; i++)
        {
            switch (Fix.mStates[i])
            {
                case KPFSSolution.KPFSItemStatus.Unknown:

                    if (x[i].UB != 1)
                        x[i].UB = 1;
                    if (x[i].LB != 0)
                        x[i].LB = 0;

                    break;

                case KPFSSolution.KPFSItemStatus.NotUsing:

                    if (x[i].UB != 0)
                        x[i].UB = 0;
                    if (x[i].LB != 0)
                        x[i].LB = 0;

                    break;

                case KPFSSolution.KPFSItemStatus.Using:

                    if (x[i].UB != 1)
                        x[i].UB = 1;
                    if (x[i].LB != 1)
                        x[i].LB = 1;
                    break;
            }

        }


    }

    private void GenerateVariables()
    {

        x = new IIntVar[mInstance.NumItems];
        v = new INumVar[mInstance.NumForfiets];


        int[] xlb = new int[mInstance.NumItems];
        int[] xub = new int[mInstance.NumItems];

        double[] vlb = new double[mInstance.NumForfiets];
        double[] vub = new double[mInstance.NumForfiets];





        for (int i = 0; i < mInstance.NumItems; i++)
        {

            xlb[i] = 0;
            xub[i] = 1;
        }
        int counter = 0;
        for (int i = 0; i < mInstance.NumForfiets; i++)
        {

            vlb[i] = 0;
            vub[i] = mInstance.Forfiets[i].mItems.Count - mInstance.Forfiets[i].mNumViolation;
            vub[i] = mInstance.GetBoundForV(i);

            if (mInstance.GetBoundForV(i) < mInstance.Forfiets[i].mItems.Count - mInstance.Forfiets[i].mNumViolation)
                counter++;

        }


        // Define the variables
        x = cplex.IntVarArray(mInstance.NumItems, xlb, xub);
        v = cplex.NumVarArray(mInstance.NumForfiets, vlb, vub);


        for (int i = 0; i < mInstance.NumItems; i++)
        {
            x[i].Name = "x" + (i);
        }


        for (int i = 0; i < mInstance.NumForfiets; i++)
        {
   //         v[i].Name = "v" + mInstance.Forfiets[i].mItem1 + "_"+ mInstance.Forfiets[i].mItem2;
            v[i].Name = "v" + i;
        }




    }

    /*
    void GenerateObjective()
    {

        IObjective objective1;
        ILinearNumExpr expr = cplex.LinearNumExpr();

        expr = cplex.LinearNumExpr();

        for (int i = 0; i < mInstance.NumItems; i++)
        {
            expr.AddTerm(mInstance.ItemValues[i], x[i]);
        }

        for (int i = 0; i < mInstance.NumForfiets; i++)
        {
            expr.AddTerm(-mInstance.Forfiets[i].mCost, v[i]);
        }



        objective1 = cplex.Maximize(expr);
        cplex.Add(objective1);
    }
    /*
    private void GenerateConstraints()
    {

        ILinearIntExpr expr = cplex.LinearIntExpr();
        ILinearNumExpr exprNum = cplex.LinearNumExpr();

        // Define the constraints

        expr = cplex.LinearIntExpr();
            for (int j = 0; j < mInstance.NumItems; j++)
            {
                expr.AddTerm(mInstance.ItemWeights[j], x[j]);
            }
            cplex.AddLe(expr, mInstance.Capacity);

        for (int i = 0; i < mInstance.NumForfiets; i++)
        {

            exprNum = cplex.LinearNumExpr();

            foreach (int item in mInstance.Forfiets[i].mItems) {

                exprNum.AddTerm(1, x[item]);

            }

            exprNum.AddTerm(-1, v[i]);
            cplex.AddLe(exprNum, mInstance.Forfiets[i].mNumViolation);

        }
        exprNum = cplex.LinearNumExpr();


        for (int i = 0; i < mInstance.NumForfiets; i++)
        {
            exprNum.AddTerm(1, v[i]);
        }

        cplex.AddLe(exprNum, mInstance.MaxAllowedViolations);

    }

        public void AddFixedConstraints(int[] fix)
    {
        for (int i = 0; i < fix.Length; i++)
        {
            if (fix[i] == 1 || fix[i] == 0)
            {
                cplex.AddEq(x[i], fix[i]);
            }
        }
    }
    /*
    public void Solve(KPFSCplexEXT Fix = null)
    {

        GenerateFixConstraints(Fix);


        if (Fix != null)
        {

            if (Fix.mHotStart != null)
            {

                IIntVar[] startvar = new IIntVar[mInstance.NumItems];
                double[] startval = new double[mInstance.NumItems];

                for (int i = 0; i < mInstance.NumItems; i++)
                {

                    startvar[i] = x[i];
                    if (Fix.mHotStart.ItemStatuses[i] == KPFSSolution.KPFSItemStatus.Using)
                        startval[i] = 1;
                    else
                        startval[i] = 0;
                }

                cplex.AddMIPStart(startvar, startval, Cplex.MIPStartEffort.SolveMIP);
            }
        }

//              cplex.ExportModel("lpex1.lp");

        if (mTimeLimit > 0)
            cplex.SetParam(Cplex.Param.TimeLimit, mTimeLimit);
        cplex.SetOut(null);



        if (cplex.Solve())
        {
            mSolution = new KPFSSolution(mInstance);

            mObjectiveValue = cplex.ObjValue;
            //                Console.WriteLine("************************************");
            mGap = cplex.GetMIPRelativeGap();


            Console.Write("Solution value: " + cplex.ObjValue + "  Gap :" + cplex.GetMIPRelativeGap().ToString("0.0000") + cplex.Ncols + " Time Limit:" + mTimeLimit);
//                Console.WriteLine("Num Nodes Visited: " + cplex.Nnodes + "  Num Iter :" + cplex.Niterations + " Time Limit:" + mTimeLimit+ "****************");
//                Console.WriteLine("************************************");

            double[] xres = cplex.GetValues(x);

            for (int i = 0; i < mInstance.NumItems; i++)
            {

                if ((int)Math.Round(xres[i]) == 1)
                {
                    //                        System.Console.WriteLine("x" + i + " " + xres[i]);
                    mSolution.SetStatusItem(i, KPFSSolution.KPFSItemStatus.Using);
                }
                else
                {

                    mSolution.SetStatusItem(i, KPFSSolution.KPFSItemStatus.NotUsing);
                }
            }
        }
        else
        {
            mSolved = false;
            mSolution = null;
            Console.WriteLine("Failed to find a solution.");
        }
 //       cplex.End();
    }

    */

}


}
