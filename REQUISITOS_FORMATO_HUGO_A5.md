# Requisitos del formato Hugo Alejandro A5

Estado: referencia recibida del usuario el 08/12/2026. Pendiente de incorporar la imagen original como archivo y calibrar una impresión física.

## Identidad del formato

- Nombre provisional: Nota de venta Hugo Alejandro A5.
- Empresa visible: Hugo Alejandro Oviedo Alvarado.
- Actividad visible: Sellos personalizados - publicidad en general.
- Orientación: horizontal.
- Papel informado: A5, interpretado como 210 × 148 mm. El usuario escribió centímetros, pero A5 corresponde a milímetros.
- Impresora informada: HP LaserJet Pro M402dn, láser monocromática.
- Máximo de líneas: 10.

## Modalidades requeridas

1. PDF con plantilla: imprime encabezado, logo/textos fijos, recuadros y datos variables sobre papel blanco.
2. PDF solo datos: imprime únicamente los datos variables sobre formularios que ya contienen el diseño.

Las dos modalidades deben usar las mismas posiciones y tamaño físico. La salida solo datos no debe duplicar encabezado, líneas, rótulos, serie ni número que ya estén preimpresos.

## Campos variables observados

- Nombre o razón social del cliente.
- RUC/C.I. del cliente.
- Teléfono.
- Dirección.
- Correo electrónico.
- Fecha de emisión separada en día, mes y año.
- Hasta diez líneas con:
  - cantidad;
  - descripción;
  - valor unitario;
  - total de línea.
- Total general en dólares.
- Firma autorizada.
- Recibí conforme.

## Elementos fijos observados

- Nombre y actividad de la empresa.
- RUC de la empresa.
- Dirección, teléfono, correo y redes sociales.
- Título Nota de venta.
- Identificación de régimen.
- Autorización.
- Pie de imprenta, emisión, caducidad y original/copia.
- Líneas, columnas, recuadros y rótulos.

Estos elementos pertenecen a la plantilla. Los datos legales y comerciales no se deben copiar a otra empresa: cada perfil tendrá su propia plantilla y configuración.

## Diferencias respecto al formato Bodoni actual

- Tamaño informado A5: 210 × 148 mm, frente a los 200 × 145 mm del formato Bodoni actual.
- Impresora objetivo HP LaserJet Pro M402dn.
- Distribución visual y posiciones distintas.
- Serie visible en la muestra: `001-001-00`.
- Número visible en la muestra: `0000326`.
- El total ocupa un recuadro grande en la esquina inferior derecha.

## Información pendiente antes de activar emisiones

1. Confirmar que el tamaño físico es exactamente 210 × 148 mm y no 210 × 148,5 mm.
2. Entregar la plantilla como archivo PNG/JPG/PDF original, no solo una captura del chat.
3. Confirmar si serie y número vienen preimpresos en cada formulario.
4. Confirmar cuántos dígitos debe generar el programa y cuál es el último número válido.
5. Confirmar rango autorizado, fechas de emisión/caducidad y reglas aplicables para este perfil.
6. Confirmar si la salida completa debe ocultar el número fijo de la imagen y dibujar el número asignado por el programa.
7. Realizar una impresión al 100 % en la HP LaserJet Pro M402dn y medir desplazamientos horizontal/vertical.

## Criterios de aceptación

- La vista previa muestra la plantilla correcta y los datos en sus casillas.
- El PDF completo no conserva un número fijo de ejemplo.
- El PDF solo datos no duplica ningún elemento preimpreso.
- Se admiten diez líneas sin invadir el total ni las firmas.
- La página PDF mide el tamaño A5 confirmado.
- La impresión física en la HP LaserJet Pro M402dn coincide con el formulario al 100 %.
- Cambiar entre Bodoni y Hugo A5 no mezcla plantillas, tamaños, series, numeración ni calibración.
