# Algorithms Analysis and Design (AD)

[![.NET 8](https://img.shields.io/badge/C%23-.NET%208-purple.svg)]() [![Python](https://img.shields.io/badge/Final%20Project-Python-blue.svg)]()

Course assignments, midterm exam, and final projects for **Algorithms Analysis and Design** (Spring 2021, Iran University of Science and Technology, Instructor: Dr. Sauleh Eetemadi).

Course page: https://www.sauleh.ir/ad99/

## Repository Structure

| Folder | Topic | Problems |
| --- | --- | --- |
| `TestCommon/` | Shared grading harness and Google OR-Tools CP-SAT verifier | `Processor`, `TestTools` |
| `A1/` | Graph algorithms 1: Connectivity | `Q1MazeExit`, `Q2AddExitToMaze`, `Q3Acyclic`, `Q4OrderOfCourse`, `Q5StronglyConnected` |
| `A2/` | Graph algorithms 2: Paths 1 | `Q1ShortestPath`, `Q2BipartiteGraph` |
| `A3/` | Graph algorithms 3: Paths 2 | `Q1MinCost`, `Q2DetectingAnomalies`, `Q3ExchangingMoney`, `Q4FriendSuggestion` |
| `A4/` | Graph algorithms 4: MST and A* | `Q1BuildingRoads`, `Q2Clustering`, `Q3ComputeDistance` |
| `E1/` | Exam 1: Graph algorithms | `Q1Betweenness`, `Q2RoadReconstruction` |
| `A5/` | String algorithms 1: Tries and Suffix Trees | `Q1ConstructTrie`, `Q2MultiplePatternMatching`, `Q3GeneralizedMPM`, `Q4SuffixTree`, `Q5ShortestNonSharedSubstring` |
| `A6/` | String algorithms 2: Burrows-Wheeler Transform | `Q1ConstructBWT`, `Q2ReconstructStringFromBWT`, `Q3MatchingAgainCompressedString`, `Q4ConstructSuffixArray` |
| `A7/` | String algorithms 3: KMP and Suffix Arrays | `Q1FindAllOccur`, `Q2CunstructSuffixArray`, `Q3PatternMatchingSuffixArray` |
| `A8/` | Network flows and bipartite matching | `Q1Evaquating`, `Q2Airlines`, `Q3Stocks` |
| `A9/` | Linear programming and Gaussian elimination | `Q1InferEnergyValues`, `Q2OptimalDiet`, `Q3OnlineAdAllocation` |
| `A10/` | NP-Complete reductions to SAT | `Q1FrequencyAssignment`, `Q2CleaningApartment`, `Q3AdBudgetAllocation` |
| `FinalProject/` | Genome assembly (`phiX174`) and Twitter community / SCC discovery | `GenomeProject/`, `GraphProject/` |

## Running the Tests

```bash
dotnet test Algorithms-Analysis-and-Design.sln -c Release
python FinalProject/GraphProject/community_analysis.py
```

## License & Contact

- **License:** See repository `LICENSE` file (if present); otherwise all rights reserved for educational/portfolio viewing.
- **Author:** [Alireza Sepehri](https://github.com/AlirezasDev) · [LinkedIn](https://www.linkedin.com/in/alsep/) · [alsep.ir](https://alsep.ir)
