import { formatDate } from '../../../core/date-format';
import { MealReport, ProductReport, RequisitionReport } from '../models/requisicion.model';

export type { MealReport, ProductReport, RequisitionReport };

const MEAL_DEFS: { key: MealReport['key']; label: string; match: string }[] = [
  { key: 'desayuno', label: 'Desayuno', match: 'desayuno' },
  { key: 'almuerzo', label: 'Almuerzo', match: 'almuerzo' },
  { key: 'cena', label: 'Cena', match: 'cena' },
];

function num(value: unknown): number {
  const parsed = Number(value);
  return Number.isFinite(parsed) ? parsed : 0;
}

function text(value: unknown): string {
  return value === null || value === undefined ? '' : String(value);
}

function records(value: unknown): Record<string, unknown>[] {
  return Array.isArray(value) ? (value as Record<string, unknown>[]) : [];
}

export function buildRequisitionReport(detail: unknown): RequisitionReport | null {
  if (!detail || typeof detail !== 'object') return null;
  const source = detail as Record<string, unknown>;

  const products: ProductReport[] = records(source['detalles']).map((line) => {
    const unitCost = num(line['costoUnitario']);
    const desayuno = num(line['cantidadDesayuno']);
    const almuerzo = num(line['cantidadAlmuerzo']);
    const cena = num(line['cantidadCena']);
    const special = num(line['cantidadEspecial']);
    const quantity = desayuno + almuerzo + cena + special;
    return {
      code: text(line['codigo']),
      name: text(line['producto']),
      unit: text(line['unidad']),
      unitCost,
      desayuno,
      almuerzo,
      cena,
      special,
      quantity,
      total: unitCost * quantity,
    };
  });

  const mealRows = records(source['comidas']);
  const meals: MealReport[] = MEAL_DEFS.map(({ key, label, match }) => {
    const row = mealRows.find((item) => text(item['tipoComida']).toLowerCase().includes(match));
    const servings = num(row?.['raciones']);
    const budgetPerServing = num(row?.['presupuestoRacion']);
    const total = products.reduce((sum, product) => sum + product.unitCost * product[key], 0);
    const perServing = servings > 0 ? total / servings : 0;
    return {
      key,
      label,
      servings,
      budgetPerServing,
      budgetTotal: budgetPerServing * servings,
      total,
      perServing,
      exceeds: servings > 0 && budgetPerServing > 0 && perServing > budgetPerServing,
    };
  });

  return {
    id: num(source['id']),
    requester: text(source['solicitante'] ?? source['creadoPor']),
    aprobadoPor: text(source['aprobadoPor']),
    despachadoPor: text(source['despachadoPor']),
    operation: text(source['operacion']),
    warehouse: text(source['almacen']),
    requestDate: formatDate(source['fechaSolicitud']),
    productionDate: formatDate(source['fechaProduccion']),
    meals,
    products,
    grandTotal: products.reduce((sum, product) => sum + product.total, 0),
  };
}

const money = (value: number) =>
  `S/ ${value.toLocaleString('es-PE', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
const qty = (value: number) =>
  value ? value.toLocaleString('es-PE', { maximumFractionDigits: 3 }) : '—';

export async function buildRequisitionPdf(report: RequisitionReport): Promise<Blob> {
  const [{ jsPDF }, { default: autoTable }] = await Promise.all([
    import('jspdf'),
    import('jspdf-autotable'),
  ]);
  const doc = new jsPDF({ orientation: 'landscape', unit: 'pt', format: 'a4' });
  const margin = 36;

  doc.setFontSize(16);
  doc.text(`Requisición de insumos N.º ${report.id}`, margin, 40);
  doc.setFontSize(10);
  const headerLines = [
    `Operación: ${report.operation}    Almacén: ${report.warehouse}`,
    `Fecha de solicitud: ${report.requestDate}    Fecha de producción: ${report.productionDate}`,
  ];
  if (report.aprobadoPor || report.despachadoPor) {
    headerLines.push(
      `Aprobado por: ${report.aprobadoPor || '—'}    Despachado por: ${report.despachadoPor || '—'}`,
    );
  }
  doc.text(headerLines, margin, 58);

  autoTable(doc, {
    startY: headerLines.length > 2 ? 100 : 90,
    head: [
      [
        'Comida',
        'Raciones',
        'Presupuesto / ración',
        'Presupuesto total',
        'Costo requerido',
        'Costo / ración',
        'Estado',
      ],
    ],
    body: report.meals.map((meal) => [
      meal.label,
      String(meal.servings),
      money(meal.budgetPerServing),
      money(meal.budgetTotal),
      money(meal.total),
      money(meal.perServing),
      meal.exceeds ? 'Excede presupuesto' : 'Dentro del presupuesto',
    ]),
    headStyles: { fillColor: [38, 38, 38] },
    styles: { fontSize: 9 },
  });

  const lastY = () => (doc as unknown as { lastAutoTable: { finalY: number } }).lastAutoTable.finalY;

  for (const meal of report.meals) {
    const items = report.products.filter((product) => product[meal.key] > 0);
    let startY = lastY() + 24;
    if (startY > doc.internal.pageSize.getHeight() - 90) {
      doc.addPage();
      startY = 40;
    }
    doc.setFontSize(12);
    doc.text(
      `${meal.label} — productos que salen de almacén (${meal.servings} raciones)`,
      margin,
      startY
    );
    autoTable(doc, {
      startY: startY + 8,
      head: [['Código', 'Producto', 'Cantidad', 'Unidad', 'Costo unit.', 'Subtotal']],
      body: items.length
        ? items.map((product) => [
            product.code,
            product.name,
            qty(product[meal.key]),
            product.unit,
            money(product.unitCost),
            money(product.unitCost * product[meal.key]),
          ])
        : [[{ content: 'Sin productos para esta comida', colSpan: 6, styles: { halign: 'center' } }]],
      foot: [['', '', '', '', `Total ${meal.label}`, money(meal.total)]],
      headStyles: { fillColor: [38, 38, 38] },
      footStyles: { fillColor: [240, 240, 240], textColor: 20 },
      styles: { fontSize: 9 },
      columnStyles: { 2: { halign: 'right' }, 4: { halign: 'right' }, 5: { halign: 'right' } },
    });
  }

  doc.addPage();
  doc.setFontSize(12);
  doc.text('Resumen consolidado de productos', margin, 40);
  autoTable(doc, {
    startY: 50,
    head: [
      [
        'Código',
        'Producto',
        'Unidad',
        'Desayuno',
        'Almuerzo',
        'Cena',
        'Especial',
        'Cantidad total',
        'Costo unit.',
        'Total',
      ],
    ],
    body: report.products.map((product) => [
      product.code,
      product.name,
      product.unit,
      qty(product.desayuno),
      qty(product.almuerzo),
      qty(product.cena),
      qty(product.special),
      `${qty(product.quantity)} ${product.unit}`,
      money(product.unitCost),
      money(product.total),
    ]),
    foot: [['', '', '', '', '', '', '', '', 'TOTAL', money(report.grandTotal)]],
    headStyles: { fillColor: [38, 38, 38] },
    footStyles: { fillColor: [240, 240, 240], textColor: 20 },
    styles: { fontSize: 9 },
    columnStyles: {
      3: { halign: 'right' },
      4: { halign: 'right' },
      5: { halign: 'right' },
      6: { halign: 'right' },
      7: { halign: 'right' },
      8: { halign: 'right' },
      9: { halign: 'right' },
    },
  });

  return doc.output('blob');
}
