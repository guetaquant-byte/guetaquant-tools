//+------------------------------------------------------------------+
//|                                       GQ_Position_Sizer_Test.mq5 |
//|                                                      Gueta Quant |
//|  Deterministic self-test calling GQCalculatePositionSize()       |
//|  directly from GQ_Position_Sizer_Core.mqh (no real orders).      |
//+------------------------------------------------------------------+
#property copyright "Gueta Quant"
#property link      "https://guetaquant.com"
#property version   "1.10"

#include "../GQ_Position_Sizer_Core.mqh"

bool AlmostEq(double a, double b, double tol = 1e-6)
{
   return MathAbs(a - b) <= tol;
}

bool RunAllTests(string &summary)
{
   bool ok = true;
   summary = "";

   // Fixture 1: Gold ($4 budget, $5 min-lot risk -> 0.00 lots, +$1.00 excess)
   GQSizeResult g = GQCalculatePositionSize(400.0, 1.0, 500.0, 1.0, 0.01, 100.0, 0.01);
   if(!g.valid || !g.belowMin || !AlmostEq(g.recommendedLots, 0.0) || !AlmostEq(g.riskMoney, 4.0) || !AlmostEq(g.minLotRisk, 5.0) || !AlmostEq(g.excessRisk, 1.0))
   {
      summary += "FAIL gold_below_min\n";
      ok = false;
   }
   else summary += "PASS gold_below_min rec=0.00 minRisk=5.00 excess=1.00\n";

   // Fixture 2: EURUSD ($10k, 1%, 200 ticks, $1/tick/lot -> 0.50 lots, $100 risk)
   GQSizeResult e = GQCalculatePositionSize(10000.0, 1.0, 200.0, 1.0, 0.01, 100.0, 0.01);
   if(!e.valid || e.belowMin || !AlmostEq(e.recommendedLots, 0.50) || !AlmostEq(e.effectiveRisk, 100.0))
   {
      summary += "FAIL eurusd_default\n";
      ok = false;
   }
   else summary += "PASS eurusd_default rec=0.50 risk=100.00\n";

   // Fixture 3: Non-USD account currency label propagation (EUR)
   string report = GQFormatPositionReport("TEST", "EURUSD", "EUR", 10000.0, 1.0, 0.0020, 0.00001, 5, 0.01, e);
   if(StringFind(report, "10000.00 EUR") < 0 || StringFind(report, "100.00 EUR") < 0 || StringFind(report, "USD") >= 0)
   {
      summary += "FAIL non_usd_eur\n";
      ok = false;
   }
   else summary += "PASS non_usd_eur currency=EUR\n";

   int fh = FileOpen("gq_position_sizer_test_result.txt", FILE_WRITE | FILE_TXT | FILE_ANSI);
   if(fh != INVALID_HANDLE)
   {
      FileWriteString(fh, (ok ? "ALL_PASS\n" : "SOME_FAIL\n") + summary);
      FileClose(fh);
   }
   Print(ok ? "ALL_PASS\n" : "SOME_FAIL\n", summary);
   return ok;
}

int OnInit()
{
   string summary = "";
   bool ok = RunAllTests(summary);
   return ok ? INIT_SUCCEEDED : INIT_FAILED;
}

double OnTester()
{
   string summary = "";
   return RunAllTests(summary) ? 1.0 : -1.0;
}
//+------------------------------------------------------------------+
