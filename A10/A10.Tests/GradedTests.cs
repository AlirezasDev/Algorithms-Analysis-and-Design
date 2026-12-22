using Microsoft.VisualStudio.TestTools.UnitTesting;
using A10;
using System;
using TestCommon;

namespace A10.Tests
{
    [DeploymentItem("TestData", "A10_TestData")]
    [TestClass()]
    public class GradedTests
    {
        [TestMethod(), Timeout(1000)]
        public void SolveTest_Q1FrequencyAssignment()
        {
            RunTest(new Q1FrequencyAssignment("TD1"));
        }

        [TestMethod(), Timeout(1000)]
        public void SolveTest_Q2CleaningApartment()
        {
            RunTest(new Q2CleaningApartment("TD2"));
        }

        [TestMethod(), Timeout(1000)]
        public void SolveTest_Q3AdBudgetAllocation()
        {
            RunTest(new Q3AdBudgetAllocation("TD3"));
        }

        public static void RunTest(Processor p)
        {
            TestTools.RunLocalTest("A10", p.Process, p.TestDataName, p.Verifier,
                VerifyResultWithoutOrder: p.VerifyResultWithoutOrder,
                excludedTestCases: p.ExcludedTestCases);
        }
    }
}