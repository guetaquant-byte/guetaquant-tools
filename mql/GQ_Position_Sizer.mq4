//+------------------------------------------------------------------+
//|                                           GQ_Position_Sizer.mq4  |
//|                                                      Gueta Quant |
//|                                             https://guetaquant.com|
//|                                                                  |
//|  Aviso de Riesgo: Fines netamente educativos. Decreto 2555/2010. |
//+------------------------------------------------------------------+
#property copyright "Gueta Quant"
#property link      "https://guetaquant.com"
#property version   "1.10"
#property description "Calculador de lotaje por volatilidad ATR sin subir al lote mínimo (MT4)"
#property strict

#include "GQ_Position_Sizer_Core.mqh"

//--- input parameters
input double   InpRiskPercent = 2.0;       // Riesgo Máximo por Operación (%)
input int      InpATRPeriod   = 14;        // Período de Volatilidad ATR
input double   InpATRMultiplier = 2.5;     // Multiplicador ATR para Stop Loss
input double   InpFixedStopPoints = 0.0;   // Usar Stop Fijo en Puntos (0 = Usar ATR)

//--- global variables
double         gPoint = 0.0;
int            gDigits = 0;

//+------------------------------------------------------------------+
//| Expert initialization function                                   |
//+------------------------------------------------------------------+
int OnInit()
{
   // Obtener especificaciones del símbolo en MT4
   gPoint = MarketInfo(Symbol(), MODE_POINT);
   gDigits = (int)MarketInfo(Symbol(), MODE_DIGITS);
   
   Print("GQ Position Sizer EA (MT4) inicializado correctamente.");
   return(INIT_SUCCEEDED);
}

//+------------------------------------------------------------------+
//| Expert deinitialization function                                 |
//+------------------------------------------------------------------+
void OnDeinit(const int reason)
{
   // No indicators handles require release on MT4 legacy API
}

//+------------------------------------------------------------------+
//| Expert tick function                                             |
//+------------------------------------------------------------------+
void OnTick()
{
   double stopDistance = 0.0;
   
   // 1. Determinar distancia de Stop Loss
   if(InpFixedStopPoints > 0.0)
   {
      stopDistance = InpFixedStopPoints * gPoint;
   }
   else
   {
      // En MQL4 usamos la llamada directa del buffer iATR
      double atrVal = iATR(Symbol(), Period(), InpATRPeriod, 0);
      stopDistance = atrVal * InpATRMultiplier;
   }
   
   // Validar distancia mínima
   if(stopDistance <= 0.0)
   {
      Comment("GQ Sizer (MT4): Esperando datos de mercado o ATR = 0...");
      return;
   }
   
   // 2. Obtener especificaciones del balance y divisa real de la cuenta
   double balance = AccountBalance();
   double riskMoney = balance * (InpRiskPercent / 100.0);
   string acctCurrency = AccountCurrency();
   if(acctCurrency == "") acctCurrency = "CUENTA";
   
   // 3. Obtener valor monetario de un tick en divisa de la cuenta (MarketInfo)
   double tickSize = MarketInfo(Symbol(), MODE_TICKSIZE);
   double tickValue = MarketInfo(Symbol(), MODE_TICKVALUE);
   
   if(tickSize <= 0.0 || tickValue <= 0.0)
   {
      Comment("GQ Sizer (MT4): Error al obtener parámetros de ticks.");
      return;
   }
   
   // Convertir distancia de stop a ticks
   double stopTicks = stopDistance / tickSize;
   
   // 4-5. Calcular y redondear mediante el núcleo compartido (nunca sube al mínimo)
   double minLot = MarketInfo(Symbol(), MODE_MINLOT);
   double maxLot = MarketInfo(Symbol(), MODE_MAXLOT);
   double lotStep = MarketInfo(Symbol(), MODE_LOTSTEP);
   GQSizeResult res = GQCalculatePositionSize(balance, InpRiskPercent, stopTicks, tickValue, minLot, maxLot, lotStep);
   if(!res.valid)
   {
      Comment("GQ Sizer (MT4): Parámetros de contrato inválidos.");
      return;
   }
   
   // 6. Mostrar panel informativo en pantalla (solo cálculo, sin ejecutar órdenes)
   string msg = GQFormatPositionReport(
      "GUETA QUANT - POSITION SIZER (MT4)",
      Symbol(),
      acctCurrency,
      balance,
      InpRiskPercent,
      stopDistance,
      gPoint,
      gDigits,
      minLot,
      res
   );
                
   Comment(msg);
}
