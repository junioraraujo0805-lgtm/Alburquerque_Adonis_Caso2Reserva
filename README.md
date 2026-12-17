<img width="973" height="488" alt="image" src="https://github.com/user-attachments/assets/07883e58-d720-4b3e-870b-614c703ede83" /># # Hotel Brisas del Este - Reservas (frmReservas)

**Nombre:** Adonis Alburquerque  
**Matrícula:** 2025-3296  

## Descripción
Aplicación de escritorio desarrollada en C# con Windows Forms para gestionar y calcular el costo de reservas de habitaciones del hotel "Brisas del Este" (habitaciones de la 101 a la 120) en un solo formulario (`frmReservas`), utilizando `ErrorProvider` para validaciones y `MessageBox` para notificaciones.

## Datos de entrada
- **Huésped (`txtHuesped`):** obligatorio, solo letras y espacios (sin números ni símbolos).
- **Teléfono (`txtTelefono`):** exactamente 10 dígitos (se permiten guiones).
- **Habitación (`txtHabitacion`):** número entero entre 101 y 120.
- **Tipo de habitación (`cboTipo`):** `Sencilla` (RD$ 2,000), `Doble` (RD$ 3,200) o `Suite` (RD$ 5,500).
- **Noches (`txtNoches`):** número entero entre 1 y 30.

## Proceso
1. Se validan los campos con `ErrorProvider`; si hay errores, se muestra un mensaje de tipo **Error**.
2. Si la estadía es mayor a 15 noches, se muestra una alerta **Warning** para confirmar autorización de gerencia.
3. Se calcula el costo según la tarifa por noche:
   - `importe = tarifa × noches` (con **10 % de descuento** si son 5 noches o más).
   - `ITBIS = 18 %` del importe.
   - `Total = importe + ITBIS`.
4. Se solicita confirmación (**Question: Sí/No**) antes de registrar la reserva.
5. Al registrar, se actualizan el contador de reservas y el acumulador de ingresos, se desactiva **Registrar** y se muestra un mensaje **Information**.
6. El botón **Nueva reserva** limpia los campos y reactiva **Registrar** sin reiniciar los acumulados.
7. El botón **Salir** pide confirmación (**Question: Sí/No**) antes de cerrar la aplicación.

## Salida
- Importe, ITBIS y total individual de la reserva registrada.
- Contador total de reservas e ingresos acumulados.
- Resultado comprobado con el caso de prueba:
  - Habitación 101, Sencilla, 2 noches → Total: **RD$ 4,720.00**
  - Habitación 105, Doble, 5 noches → Importe: **RD$ 14,400.00**, ITBIS: **RD$ 2,592.00**, Total: **RD$ 16,992.00**
  - Acumulado final: **2 reservas, ingresos RD$ 21,712.00**

## Capturas
![Primera reserva - Habitación 101 Sencilla](<img width="973" height="488" alt="6ff9e7ad-4f53-4e42-ba44-72d98b44c083" src="https://github.com/user-attachments/assets/3f66b8d2-6b97-4580-ae66-40c249c880a1" />
)
![Segunda reserva y acumulado - Habitación 105 Doble](<img width="1026" height="489" alt="c6dc8bbd-743e-4f6d-88e3-cc8d82b3444f" src="https://github.com/user-attachments/assets/4a142e18-73a8-43e7-81d8-14174b1658ac" />

![Confirmación al salir](<img width="1029" height="511" alt="909667ea-8c78-412c-bb20-88937e2c0b1e" src="https://github.com/user-attachments/assets/7cff6e75-e09c-4b55-8c5b-b0f3c131fad1" />
)

