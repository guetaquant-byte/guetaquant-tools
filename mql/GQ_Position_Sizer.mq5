//+------------------------------------------------------------------+
//|                                           GQ_Position_Sizer.mq5  |
//|                                                      Gueta Quant |
//|                                             https://guetaquant.com|
//|                                                                  |
//|  Aviso de Riesgo: Fines netamente educativos. Decreto 2555/2010. |
//+------------------------------------------------------------------+
#property copyright "Gueta Quant"
#property link      "https://guetaquant.com"
#property version   "1.10"
#property description "Calculador de lotaje por volatilidad ATR sin subir al lote mínimo (MT5)"

#include "GQ_Position_Sizer_Core.mqh"

//--- input parameters
input double   InpRiskPercent = 2.0;       // Riesgo Máximo por Operación (%)
input int      InpATRPeriod   = 14;        // Período de Volatilidad ATR
input double   InpATRMultiplier = 2.5;     // Multiplicador ATR para Stop Loss
input double   InpFixedStopPoints = 0.0;   // Usar Stop Fijo en Puntos (0 = Usar ATR)

//--- global variables
int            gATRHandle = INVALID_HANDLE;
double         gPoint = 0.0;
int            gDigits = 0;

//+------------------------------------------------------------------+
//| Expert initialization function                                   |
//+------------------------------------------------------------------+
int OnInit()
{
   // Obtener especificaciones del símbolo
   gPoint = SymbolInfoDouble(_Symbol, SYMBOL_POINT);
   gDigits = (int)SymbolInfoInteger(_Symbol, SYMBOL_DIGITS);
   
   // Inicializar indicador ATR si no se usa stop fijo
   if(InpFixedStopPoints <= 0.0)
   {
      gATRHandle = iATR(_Symbol, _Period, InpATRPeriod);
      if(gATRHandle == INVALID_HANDLE)
      {
         Print("Error al crear el indicador iATR. Código: ", GetLastError());
         return(INIT_FAILED);
      }
   }
   
   Print("GQ Position Sizer EA inicializado correctamente.");
   return(INIT_SUCCEEDED);
}

//+------------------------------------------------------------------+
//| Expert deinitialization function                                 |
//+------------------------------------------------------------------+
void OnDeinit(const int reason)
{
   if(gATRHandle != INVALID_HANDLE)
   {
      IndicatorRelease(gATRHandle);
   }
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
      double atrBuffer[];
      ArraySetAsSeries(atrBuffer, true);
      
      if(CopyBuffer(gATRHandle, 0, 0, 1, atrBuffer) < 1)
      {
         Print("Error al copiar datos del buffer de ATR.");
         return;
      }
      
      double atrVal = atrBuffer[0];
      stopDistance = atrVal * InpATRMultiplier;
   }
   
   // Validar distancia mínima
   if(stopDistance <= 0.0)
   {
      Comment("GQ Sizer: Esperando datos de mercado o ATR = 0...");
      return;
   }
   
   // 2. Obtener especificaciones del balance y divisa real de la cuenta
   double balance = AccountInfoDouble(ACCOUNT_BALANCE);
   double riskMoney = balance * (InpRiskPercent / 100.0);
   string acctCurrency = AccountInfoString(ACCOUNT_CURRENCY);
   if(acctCurrency == "") acctCurrency = "CUENTA";
   
   // 3. Obtener valor monetario de un tick en pérdida (divisa de la cuenta)
   double tickSize = SymbolInfoDouble(_Symbol, SYMBOL_TRADE_TICK_SIZE);
   double tickValue = SymbolInfoDouble(_Symbol, SYMBOL_TRADE_TICK_VALUE_LOSS);
   if(tickValue <= 0.0) tickValue = SymbolInfoDouble(_Symbol, SYMBOL_TRADE_TICK_VALUE);
   
   if(tickSize <= 0.0 || tickValue <= 0.0)
   {
      Comment("GQ Sizer: Error al obtener parámetros de ticks.");
      return;
   }
   
   // Convertir distancia de stop a ticks
   double stopTicks = stopDistance / tickSize;
   
   // 4-5. Calcular y redondear mediante el núcleo compartido (nunca sube al mínimo)
   double minLot = SymbolInfoDouble(_Symbol, SYMBOL_VOLUME_MIN);
   double maxLot = SymbolInfoDouble(_Symbol, SYMBOL_VOLUME_MAX);
   double lotStep = SymbolInfoDouble(_Symbol, SYMBOL_VOLUME_STEP);
   GQSizeResult res = GQCalculatePositionSize(balance, InpRiskPercent, stopTicks, tickValue, minLot, maxLot, lotStep);
   if(!res.valid)
   {
      Comment("GQ Sizer: Parámetros de contrato inválidos.");
      return;
   }
   
   // 6. Mostrar panel informativo en pantalla (solo cálculo, sin ejecutar órdenes)
   string msg = GQFormatPositionReport(
      "GUETA QUANT - POSITION SIZER",
      _Symbol,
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
//+------------------------------------------------------------------+
