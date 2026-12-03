# Orden de salida y cierre de OT

El proyecto de inicio es `SistemaMantenimiento`. Seleccione «Orden de salida y cierre de OT». Usa autenticación de Windows. Para otra instancia configure la variable de entorno `CIERREOT_CONEXION`. La solución comparte la instancia SQL Server con `OrdenPedido`, que aporta las OT asignadas, los pedidos, las reservas y el stock físico.

## Instalación

1. Verificar que `OrdenPedido.dbo.opDisponibilidad` y el módulo de pedidos estén instalados. Sus scripts pertenecen a la rama de Orden de Pedido.
2. Para una base `CierreOT` nueva, crearla y ejecutar `01_EsquemaNuevo.sql`. Para la base existente que ya contiene las ocho tablas del modelo, pasar al siguiente paso.
3. Desde una cuenta administradora de ambas bases, ejecutar `02_Flujo.sql` con SQLCMD en modo de parada por error y codificación UTF-8. Por ejemplo, desde esta carpeta:

   ```powershell
   sqlcmd -S . -E -C -b -f 65001 -i 02_Flujo.sql
   ```

   El script instala procedimientos, historial, detalle de devoluciones, vínculo a la OT de origen y tarifa de cierre. Firma los procedimientos que consultan o actualizan `OrdenPedido` mediante un certificado exclusivo de este módulo. La aplicación necesita ejecutar los procedimientos mediante su rol en `CierreOT`. La firma permite las lecturas y actualizaciones específicas en la base de origen.
4. Un administrador debe asociar cada cuenta o grupo de Windows a su rol en `CierreOT`. Ejemplo para Almacén, sustituyendo la cuenta por una existente:

   ```sql
   USE CierreOT;
   CREATE USER [DOMINIO\Almacen] FOR LOGIN [DOMINIO\Almacen];
   ALTER ROLE CierreAlmacen ADD MEMBER [DOMINIO\Almacen];
   ```

   Los otros roles son `CierreTecnico` y `CierreJefe`. Los miembros de `db_owner` acceden a las tres bandejas. El historial guarda el inicio de sesión original de SQL Server.
5. En el catálogo de `CierreOT`, registrar el equipo con el mismo código que en `OrdenPedido`, el tipo de mantenimiento con el mismo nombre y los componentes del equipo con sus códigos y costos unitarios. Los identificadores numéricos son independientes en cada base.

## Operación

- **Almacén** selecciona una OT asignada y despacha cada pedido pendiente con sus cantidades reservadas. Para una OT sin pedido puede especificar cantidades manuales dentro del stock libre. El despacho actualiza el stock físico de origen, refleja el saldo en el catálogo local y registra la salida en una transacción. Un pedido en espera de compra debe resolverse antes de iniciar el trabajo.
- **Técnico** consulta las salidas, registra el inicio y declara el trabajo realizado, las horas de ese tramo y las unidades a devolver por línea. Cada devolución actualiza el inventario y el subtotal neto.
- **Jefe de Mantenimiento** registra la prueba de funcionamiento. Un resultado no conforme devuelve la OT al técnico y conserva los intentos anteriores. Después de una prueba conforme, el jefe ingresa la tarifa por hora y confirma el cierre. El informe conserva cantidades, costos unitarios al despacho, costos netos, horas acumuladas y costo total. La OT cerrada queda disponible para consulta.
