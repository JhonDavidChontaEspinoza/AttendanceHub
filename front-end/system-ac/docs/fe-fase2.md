Tu enfoque es correcto: el precio del producto es tu costo de compra, no una tarifa al campamento, y lo que se calcula es cuánto cuesta alimentar a los trabajadores. Por eso la lista de precios sobra en este flujo. Lo que sigue es el plan; no he modificado nada, porque en este modo solo puedo leer.

Cambios en el backend (RequisicionesEndpoints.cs)
Quitar ListaPrecioId del request y de su validador. Hoy el validador exige ListaPrecioId > 0.
Tomar el costo desde el producto. En crear y editar, en vez de buscar en ListasPrecioDetalle, leer el Producto (su campo es PrecioReferencia, que el listado expone como precio). Si el producto no existe o su costo es 0, devolver un error claro.
Congelar el costo en la requisición. Guardar ese valor en el detalle de la requisición. Así el costo histórico no cambia si luego actualizas el precio del producto.
Renombrar PrecioLista a CostoUnitario. Es solo un renombrado del campo RequisicionDetalle.PrecioLista, para que el nombre refleje que es un costo.
Quitar ListaPrecioId de la entidad Requisicion. Esto requiere una migración EF que elimine la columna y su relación.
Revisar si algo más usa ListaPrecio. Los endpoints y tablas de listas de precio podrían quedar sin uso. Los dejaría por ahora y te preguntaría antes de eliminarlos.
Cambios en el frontend
requisition-page.ts: quitar priceListId, la validación "Selecciona la lista de precios", la carga de listPriceLists y el campo listaPrecioId del body.
requisition-page.html: quitar el selector "Lista de precios".
Etiquetas: cambiar "Precio unitario" por "Costo unitario".
requisition-page.spec.ts: ajustar las pruebas que dependan de esos campos.
Cosas que encontré y conviene corregir
"Tipo de requisición (código API)": hoy es un campo numérico libre. Debería ser un selector (Ordinaria / Especial) con valores fijos. Con el campo vacío, la validación del front bloquea el registro.
Edición: EditarRequisicion no valida que el precio sea mayor que 0, a diferencia de crear.
Comidas por id fijo: la validación del tope en el backend asume que el desayuno es el id 1, el almuerzo el 2 y la cena el 3. Funciona con tus datos, pero es frágil.
Antes de implementar, necesito saber
¿Quito ListaPrecioId y los endpoints de listas de precio por completo, o solo lo saco de la requisición y dejo el resto?
¿Hay requisiciones ya guardadas en la base de datos? Eso cambia cómo hago la migración (columna eliminada y valores existentes).
