# Gueta Position Sizer v1.10 — Guía de Instalación

> Esta utilidad **únicamente calcula y muestra** el tamaño de posición estimado y el exceso sobre el presupuesto cuando el mínimo del bróker supera el riesgo permitido. **No ejecuta, modifica ni bloquea órdenes.**

## Archivos incluidos (mantén el `.mqh` junto al archivo principal)
- **`GQ_Position_Sizer_Core.mqh`**: núcleo de cálculo compartido (obligatorio para compilar `.mq4` o `.mq5`).
- **`GQ_Position_Sizer.mq5` / `GQ_Position_Sizer.ex5`**: utilidad para **MetaTrader 5**.
- **`GQ_Position_Sizer.mq4` / `GQ_Position_Sizer.ex4`**: utilidad para **MetaTrader 4** (en el paquete combinado `GQ_Position_Sizer-v1.10.zip`).
- **`GQ_Position_Sizer_cBot.algo`**: cBot para **cTrader** compilado con el SDK oficial `cTrader.Automate`.

## Instalación en MetaTrader 5
1. Abre **Archivo → Abrir Carpeta de Datos → `MQL5/Experts/`**.
2. Copia **ambos** `GQ_Position_Sizer.mq5` (y/o `.ex5`) **y** `GQ_Position_Sizer_Core.mqh` en la **misma carpeta**.
3. Si compilas desde código fuente, abre `GQ_Position_Sizer.mq5` en MetaEditor y presiona `F7` (`0 errors`).
4. Arrástralo a un gráfico en cuenta **demo**.

## Instalación en MetaTrader 4
1. Abre **Archivo → Abrir Carpeta de Datos → `MQL4/Experts/`**.
2. Copia **ambos** `GQ_Position_Sizer.mq4` (y/o `.ex4`) **y** `GQ_Position_Sizer_Core.mqh` en la **misma carpeta**.
3. Si compilas desde código fuente, presiona `F7` en MetaEditor MT4.
4. Arrástralo a un gráfico en cuenta **demo**.

## Nota sobre MQL5 CodeBase #77133
- El elemento `#77133` es un **indicador** de MT5 (NO un EA). Si lo usas, instálalo en **`MQL5/Indicators/`**.

## Instalación en cTrader
1. Abre **cTrader Automate** e importa `GQ_Position_Sizer_cBot.algo`.
2. Ejecútalo solo sobre una cuenta **demo** y verifica los parámetros de contrato del bróker.
