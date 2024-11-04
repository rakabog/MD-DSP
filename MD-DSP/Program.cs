// See https://aka.ms/new-console-template for more information
using MD_DSP;

Console.WriteLine("Hello, World!");
string cDirectoryWS= "c:\\primeri\\MD-DSP\\instances\\watts-strogatz\\validation\\";
string cDirectoryHam = "c:\\primeri\\MD-DSP\\instances\\random_graphs\\COR-hammersley_validation\\";
string cDirectoryBr = "c:\\primeri\\MD-DSP\\instances\\barabasi-albert\\validation\\";
//string cFileNameWS = "watts_n27_k7_dim1_p0c2_1.graph";
//string cFileNameWS = "watts_n291_k77_dim1_p0c2_8.graph";
 //string cFileNameWS = "watts_n324_k122_dim1_p0c2_1.graph";
//string cFileNameWS = "watts_n109_k21_dim1_p0c2_13.graph";
//string cFileNameWS = "watts_n984_k403_dim1_p0c2_17.graph";
//string cFileNameWS = "watts_n621_k196_dim1_p0c2_12.graph";
//string cFileNameWS = "watts_n241_k53_dim1_p0c2_1.graph";
//string cFileNameWS = "watts_n208_k23_dim1_p0c2_6.graph";
//string cFileNameWS = "watts_n753_k256_dim1_p0c2_12.graph";
//string cFileNameWS = "watts_n967_k179_dim1_p0c2_2.graph";
//string cFileNameBr = "barabasi_n93_m28_7.graph";
//string cFileNameBr = "barabasi_n225_m75_19.graph";
//string cFileNameBr = "barabasi_n769_m177_2.graph";
//string cFileNameBr = "barabasi_n868_m87_20.graph";
//string cFileNameBr = "barabasi_n885_m288_10.graph";
//string cFileNameBr = "barabasi_n868_m87_5.graph";
//string cFileNameBr = "barabasi_n984_m403_18.graph";
//string cFileNameBr = "barabasi_n967_m179_19.graph";
//string cFileNameBr = "barabasi_n60_m22_10.graph";
//string cFileNameBr = "barabasi_n76_m6_14.graph";
//string cFileNameBr = "barabasi_n175_m29_1.graph";
//string cFileNameHam = "27_0.50_12.txt";
//string cFileNameHam = "126_0.84_15.txt";
//string cFileNameHam = "373_0.42_20.txt";
//string cFileNameHam = "885_0.65_15.txt";
//string cFileNameHam = "967_0.37_10.txt";
//string cFileNameHam = "505_0.47_5.txt";
//string cFileNameHam = "802_0.09_6.txt";
//string cFileNameHam = "373_0.42_15.txt";
//string cFileNameHam = "76_0.16_1.txt";
//string cFileNameHam = "93_0.61_19.txt";
//string cFileNameHam = "93_0.61_10.txt";
//string cFileNameHam = "753_0.68_8.txt";
//string cFileNameHam = "159_0.56_14.txt";
//string cFileNameHam = "126_0.84_14.txt";
//string cFileNameHam = "159_0.56_14.txt";
//string cFileNameHam = "984_0.82_10.txt";
//string cFileNameHam = "258_0.89_9.txt";
//string cFileNameHam = "109_0.39_15.txt";
string cFileNameHam = "1000_0.26_15.txt";
//Graph Test = new Graph(cDirectoryWS + cFileNameWS, "WS");
//Graph Test = new Graph(cDirectoryBr + cFileNameBr, "BR");
Graph Test = new Graph(cDirectoryHam + cFileNameHam, "Rand");
MD_DSP_Problem cProblem = new MD_DSP_Problem();
MD_DSP_Cplex CplexSolver = new MD_DSP_Cplex(Test);


//CplexSolver.TimeLimit = 1000;
//CplexSolver.GenerateModel(Test);
//CplexSolver.Solve();

cProblem = new MD_DSP_Problem();

cProblem.SetInstance(Test);
cProblem.InitRandomGenerator(11);
cProblem.InitTracking();
cProblem.StartStopWatch();


Console.WriteLine("**************Swap GRASP************");
cProblem.TimeLimit = 180*1000;
cProblem.MaxFullStag = 500;
cProblem.MetaheuristicType = MD_DSP_Problem.MD_DSP_Metaheuristic.GRASP;
cProblem.LocalSeachType = MD_DSP_Problem.MD_DSP_Local.Swap;
//cProblem.SolveGRASP(100);

Console.WriteLine("**************Swap FSS************");


//cProblem.SolveFixSet(100, 5, 50000, 10, 15);


Console.WriteLine("**************Swap with 2 in 1 out GRASP************");

cProblem.LocalSeachType = MD_DSP_Problem.MD_DSP_Local.SwapWith2Out1In;
//cProblem.SolveGRASP(100);



Console.WriteLine("**************Swap with 2 in 1 out FSS************");
//cProblem.SolveFixSet(100, 5,50000, 10, 15);



cProblem.TimeLimit = 1000 * 600;
cProblem.MaxFullStag = 2000;
/*
for (int i = 0; i < 100; i++)
{
    cProblem.SolveGreedy();
    
    
}
/**/

//cProblem.SolveFixSet(100, 5, 30000, 10, 15);


/*
for (int i = 0; i < 10; i++)
{
    cProblem = new MD_DSP_Problem();

    cProblem.SetInstance(Test);
    cProblem.InitRandomGenerator(i);
    cProblem.InitTracking();
    cProblem.StartStopWatch();

    //cProblem.MultiRun(1000);
    cProblem.TimeLimit = 1000 * 600;
    cProblem.MaxFullStag = 10000;
    cProblem.SolveFixSet(100, 5, 30000, 10, 15);
}
*/
//cProblem.GenerateDominatingSetsBasedOnSolutions();
//cProblem.SetPackingSolveFixSet(10000, 20, 5, 10000, 15000, 10, 2);

//cProblem.SolveRandomSetPacking(500);
//cProblem.SetMultiRandomSetPacking(500);



MD_DSP_Problem.MD_DSP_Local[] cLocalSearches = { MD_DSP_Problem.MD_DSP_Local.Swap, MD_DSP_Problem.MD_DSP_Local.SwapWith2Out1In };
MD_DSP_Problem.MD_DSP_Metaheuristic[] cMetaheuristics = { MD_DSP_Problem.MD_DSP_Metaheuristic.GRASP, MD_DSP_Problem.MD_DSP_Metaheuristic.FSS };
string[] InstanceFolders = { "c:\\primeri\\MD-DSP\\instances\\random_graphs\\COR-hammersley_validation\\"
                        ,"c:\\primeri\\MD-DSP\\instances\\barabasi-albert\\validation\\"
                        ,"c:\\primeri\\MD-DSP\\instances\\watts-strogatz\\validation\\" };
string[] InstanceTypes = { "Rand"
                        ,"BR"
                        ,"WS" };




MD_DSP_Experiments Experiments = new MD_DSP_Experiments();

Experiments.GenerateTableJournalPaper("c:\\primeri\\MD-DSP\\Results\\CVS\\", "c:\\primeri\\MD-DSP\\ResultsTest\\", "WS","ResWS.txt");
Experiments.GenerateTableJournalPaper("c:\\primeri\\MD-DSP\\Results\\CVS\\", "c:\\primeri\\MD-DSP\\ResultsTest\\", "BR", "ResBR.txt");
Experiments.GenerateTableJournalPaper("c:\\primeri\\MD-DSP\\Results\\CVS\\", "c:\\primeri\\MD-DSP\\ResultsTest\\", "Rand", "ResRand.txt");




/*
for (int i = 0; i < InstanceFolders.Length; i++)
{

    Experiments = new MD_DSP_Experiments();
    Experiments.SolveAllCombinations(InstanceFolders[i], "c:\\primeri\\MD-DSP\\ResultsTest", InstanceTypes[i]);
}
*/
/*
for (int i = 0; i < InstanceFolders.Length; i++)
{
    for (int ils = 0; ils < cLocalSearches.Length; ils++)
    {
        for (int im = 0; im < cMetaheuristics.Length; im++)
        {

            Experiments = new MD_DSP_Experiments();
//            Experiments.PopulationSize = 100;
            Experiments.Metaheuristic = cMetaheuristics[im];
            Experiments.LocalSearchType = cLocalSearches[ils];
            Experiments.SolveAll(InstanceFolders[i], "c:\\primeri\\MD-DSP\\ResultsTest\\", InstanceTypes[i]);

        }
    }
}
*/


//Experiments.GenerateTableShortPaper("c:\\primeri\\MD-DSP\\Results\\CVS\\", "c:\\primeri\\MD-DSP\\FSS\\ShortPaper2\\", "ResShortPaper22.txt");

/*
Experiments.SolveAllGRASP("c:\\primeri\\MD-DSP\\instances\\random_graphs\\COR-hammersley_validation\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "Rand",true);
Experiments.SolveAllGRASP("c:\\primeri\\MD-DSP\\instances\\barabasi-albert\\validation\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "BR", true);
Experiments.SolveAllGRASP("c:\\primeri\\MD-DSP\\instances\\watts-strogatz\\validation\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "WS", true);
*/

//Experiments.PopulationSize = 200;
/*
Experiments.SolveAllGRASP("c:\\primeri\\MD-DSP\\instances\\random_graphs\\COR-hammersley_validation\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "Rand", false);
Experiments.SolveAllGRASP("c:\\primeri\\MD-DSP\\instances\\barabasi-albert\\validation\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "BR", false);
Experiments.SolveAllGRASP("c:\\primeri\\MD-DSP\\instances\\watts-strogatz\\validation\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "WS", false);
/*

Experiments.PopulationSize = 100;
Experiments.SolveAll("c:\\primeri\\MD-DSP\\instances\\random_graphs\\COR-hammersley_validation\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "Rand");
Experiments.SolveAll("c:\\primeri\\MD-DSP\\instances\\barabasi-albert\\validation\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "BR");
Experiments.SolveAll("c:\\primeri\\MD-DSP\\instances\\watts-strogatz\\validation\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "WS");


Experiments.PopulationSize = 200;
Experiments.SolveAll("c:\\primeri\\MD-DSP\\instances\\random_graphs\\COR-hammersley_validation\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "Rand");
Experiments.SolveAll("c:\\primeri\\MD-DSP\\instances\\barabasi-albert\\validation\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "BR");
Experiments.SolveAll("c:\\primeri\\MD-DSP\\instances\\watts-strogatz\\validation\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "WS");



/**/

/*
Experiments.PopulationSize = 100;
Experiments.SolveAll("c:\\primeri\\MD-DSP\\InShort\\Rand\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "Rand");
Experiments.SolveAll("c:\\primeri\\MD-DSP\\InShort\\Br\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "BR");
Experiments.SolveAll("c:\\primeri\\MD-DSP\\InShort\\WS\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "WS");



Experiments.PopulationSize = 200;
Experiments.SolveAll("c:\\primeri\\MD-DSP\\InShort\\Rand\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "Rand");
Experiments.SolveAll("c:\\primeri\\MD-DSP\\InShort\\Br\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "BR");
Experiments.SolveAll("c:\\primeri\\MD-DSP\\InShort\\WS\\", "c:\\primeri\\MD-DSP\\FSS\\Results\\", "WS");
*/


/**/

//MD_DSP_SetPacking_Cplex CplexSolverSetPacking = new MD_DSP_SetPacking_Cplex(cProblem.iDominatingSetHolder,Test);


//CplexSolverSetPacking.GenerateModel();

//CplexSolverSetPacking.TimeLimit = 600* 1000;
//CplexSolverSetPacking.Solve();



//cProblem.SolveRandom();
//cProblem.MultiRun(1000);
cProblem.TimeLimit = 3600 * 1000;
//cProblem.SolveFixSet(100, 5, 100000,30, 10, 2);
/**/


