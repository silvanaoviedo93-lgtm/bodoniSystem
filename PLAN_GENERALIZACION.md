# Plan para generalizar los formatos de impresión

## Objetivo
Convertir `bodoniSystem` en un programa reutilizable por distintas empresas, de modo que los datos comerciales y el diseño de la nota de venta puedan cambiarse sin modificar el código.

## Alcance inicial
- Mantener el formato actual como perfil de referencia.
- Agregar un segundo perfil para la nueva empresa.
- Permitir seleccionar la empresa y el formato antes de imprimir.
- Generar una vista previa y validar la salida antes de imprimir.
- Mantener separados los datos de la venta, los datos de la empresa y el diseño del documento.

## Fase 1: incorporar y entender el programa actual
1. Copiar al repositorio una versión limpia del programa, `Abrir_Practica.cmd` y los recursos necesarios.
2. Excluir copias de seguridad, archivos temporales, datos reales de clientes y credenciales mediante `.gitignore`.
3. Identificar:
   - lenguaje, dependencias y forma de inicio;
   - dónde se guardan clientes, productos, ventas y numeración;
   - cómo se construye e imprime actualmente la nota;
   - qué datos están escritos directamente en el código;
   - qué archivos de CorelDRAW u otras plantillas intervienen.
4. Documentar el flujo actual: captura de venta → cálculo → plantilla → vista previa → impresión.

**Resultado:** inventario técnico y una ejecución reproducible del sistema actual.

## Fase 2: definir un modelo común de nota de venta
Crear un modelo independiente del diseño con estas secciones:
- empresa: nombre comercial, identificación, dirección, teléfonos, correo, logotipo y datos de autorización;
- documento: tipo, número, fecha, vigencia, original/copia y observaciones;
- cliente: nombre, identificación, dirección, teléfono y correo;
- detalle: cantidad, descripción, valor unitario, descuento, impuestos configurables y total;
- totales y firmas.

Los campos opcionales deben poder ocultarse sin romper el formato.

**Resultado:** una única estructura de datos que pueda alimentar cualquier plantilla.

## Fase 3: separar configuración y diseño
Crear perfiles de empresa, por ejemplo:

```text
config/empresas/bodoni.json
config/empresas/nueva-empresa.json
```

Cada perfil contendrá datos de la empresa y preferencias de impresión, sin datos de clientes ni secretos.

Crear plantillas independientes, por ejemplo:

```text
plantillas/nota-a5-bodoni/
plantillas/nota-nueva-empresa/
```

Cada plantilla definirá tamaño de papel, orientación, márgenes, posiciones, tipografía, colores, columnas, copias y campos visibles.

**Resultado:** cambiar de empresa o formato mediante configuración, sin editar la lógica de ventas.

## Fase 4: crear un motor de impresión adaptable
1. Definir una interfaz común de renderizado.
2. Implementar primero el formato actual para comprobar que no cambie el resultado.
3. Implementar el formato de la nueva empresa como segunda plantilla.
4. Agregar:
   - selección de perfil;
   - vista previa;
   - exportación a PDF;
   - impresión con tamaño y orientación correctos;
   - mensajes claros cuando falte un dato requerido.
5. Si CorelDRAW es obligatorio, encapsular su uso en un adaptador. Si no lo es, evaluar una salida PDF directa para facilitar la instalación en otros equipos.

**Resultado:** dos formatos funcionando con el mismo conjunto de datos.

## Fase 5: seguridad y control de datos
- No guardar credenciales, correos privados ni ventas reales en GitHub.
- Usar datos ficticios en ejemplos y pruebas.
- Separar la numeración por empresa y evitar duplicados.
- Crear copias de seguridad antes de migrar datos.
- Validar con la empresa y su asesor responsable que el documento final conserve los campos y reglas vigentes que les correspondan.

## Fase 6: pruebas
Probar como mínimo:
- formato actual y formato nuevo;
- notas con una y muchas líneas;
- textos largos y caracteres especiales;
- campos opcionales vacíos;
- redondeos y totales;
- A5 y cualquier otro tamaño requerido;
- vista previa, PDF e impresión física;
- instalación en una computadora distinta.

Comparar visualmente cada salida con su plantilla aprobada.

## Fase 7: entrega a otra empresa
1. Preparar un instalador o carpeta portable.
2. Incluir un asistente sencillo para registrar la empresa y elegir plantilla/impresora.
3. Añadir manual de instalación, configuración, respaldo y actualización.
4. Ejecutar una prueba de aceptación con datos ficticios.
5. Entregar una versión etiquetada y conservar una ruta de actualización.

## Orden de implementación recomendado
1. Subir el código y los recursos faltantes al repositorio.
2. Crear `.gitignore` y eliminar datos sensibles del historial antes de publicar más archivos.
3. Ejecutar y documentar el comportamiento actual.
4. Extraer el modelo común de datos.
5. Convertir el formato actual en la primera plantilla configurable.
6. Obtener una muestra del formato de la segunda empresa y crear su perfil.
7. Agregar selección, vista previa y PDF.
8. Probar ambos formatos y preparar la entrega.

## Información necesaria de la segunda empresa
- ejemplo vacío del documento y una muestra impresa;
- tamaño de papel, orientación, márgenes y número de copias;
- logotipo, colores y tipografías;
- campos obligatorios y opcionales;
- columnas, cálculos y totales;
- reglas de numeración;
- impresora y sistema operativo usados;
- requisitos de exportación o archivo PDF.

## Criterios de finalización
- El formato actual sigue funcionando.
- La nueva empresa puede configurarse sin cambiar el código.
- Una misma venta puede renderizarse con cualquiera de las plantillas compatibles.
- No hay datos reales o credenciales en el repositorio.
- La vista previa coincide con la impresión aprobada.
- La instalación y configuración están documentadas.
