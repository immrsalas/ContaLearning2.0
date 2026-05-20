namespace CuentaPlay.Models;

public class Leccion
{
    public string Titulo { get; set; } = "";
    public string Explicacion { get; set; } = "";
    public string Ejemplo { get; set; } = "";
    public string Tip { get; set; } = "";
}

public class Pregunta
{
    public string Texto { get; set; } = "";
    public List<string> Opciones { get; set; } = new();
    public string Respuesta { get; set; } = "";
    public string Retroalimentacion { get; set; } = "";
}

public class Cuenta
{
    public string Nombre { get; set; } = "";
    public string Tipo { get; set; } = "";
    public string Descripcion { get; set; } = "";
}

public static class BancoDatos
{
    public static List<Leccion> Lecciones = new()
    {
        new Leccion { Titulo = "¿Qué es la contabilidad?", Explicacion = "La contabilidad es una técnica que registra, clasifica y resume las operaciones económicas de una persona o empresa. Su objetivo es mostrar de forma clara cuánto se tiene, cuánto se debe, cuánto se gana y cuánto se gasta.", Ejemplo = "Si una papelería compra mercancía, vende libretas, paga renta o recibe dinero de sus clientes, cada movimiento se registra contablemente.", Tip = "Piensa en la contabilidad como el historial ordenado del dinero de un negocio." },
        new Leccion { Titulo = "Importancia de la contabilidad", Explicacion = "Sirve para tomar decisiones. Con los registros contables se puede saber si un negocio tiene ganancias, pérdidas, deudas altas o recursos suficientes para seguir funcionando.", Ejemplo = "Si las ventas suben pero también suben demasiado los gastos, la contabilidad ayuda a detectar el problema.", Tip = "No solo es registrar; también es interpretar la información." },
        new Leccion { Titulo = "Cuentas contables", Explicacion = "Las cuentas contables son nombres que se usan para ordenar los movimientos económicos. Cada cuenta representa un recurso, una deuda, una aportación, un ingreso o un gasto.", Ejemplo = "Caja, Bancos, Clientes, Proveedores, Capital social, Ventas y Gasto de renta son cuentas contables.", Tip = "Una cuenta responde a la pregunta: ¿qué elemento del negocio se está moviendo?" },
        new Leccion { Titulo = "Activo", Explicacion = "El activo representa los bienes y derechos que tiene una empresa. Son recursos que pueden usarse para operar o generar beneficios.", Ejemplo = "Caja, Bancos, Clientes, Mercancías, Equipo de cómputo, Mobiliario, Terrenos y Edificios.", Tip = "Si la empresa lo posee o tiene derecho a cobrarlo, normalmente es activo." },
        new Leccion { Titulo = "Activo circulante", Explicacion = "Son activos que se convierten en dinero, se venden o se usan en poco tiempo, generalmente dentro de un año.", Ejemplo = "Caja, Bancos, Clientes, Inventario de mercancías, Documentos por cobrar e IVA acreditable.", Tip = "Circulante significa que se mueve rápido dentro del negocio." },
        new Leccion { Titulo = "Activo no circulante", Explicacion = "Son bienes que la empresa usa por más tiempo para operar. No se compran para venderse de inmediato, sino para ayudar al funcionamiento del negocio.", Ejemplo = "Equipo de oficina, Equipo de cómputo, Mobiliario, Maquinaria, Terrenos y Edificios.", Tip = "Si dura mucho tiempo en la empresa, probablemente es activo no circulante." },
        new Leccion { Titulo = "Pasivo", Explicacion = "El pasivo representa las deudas y obligaciones que la empresa debe pagar a otras personas, bancos o instituciones.", Ejemplo = "Proveedores, Acreedores diversos, Documentos por pagar, Préstamos bancarios e Impuestos por pagar.", Tip = "Si la empresa debe pagarlo, normalmente es pasivo." },
        new Leccion { Titulo = "Pasivo a corto plazo", Explicacion = "Son deudas que deben pagarse en poco tiempo, normalmente antes de un año.", Ejemplo = "Proveedores, Sueldos por pagar, IVA por pagar, Impuestos por pagar y Documentos por pagar a corto plazo.", Tip = "Corto plazo significa que la obligación está cercana." },
        new Leccion { Titulo = "Pasivo a largo plazo", Explicacion = "Son deudas que se pagarán en un periodo mayor a un año. Se relacionan con financiamientos importantes.", Ejemplo = "Préstamo bancario a largo plazo, Hipoteca por pagar y Documentos por pagar a largo plazo.", Tip = "Largo plazo significa que la empresa tiene más tiempo para liquidarlo." },
        new Leccion { Titulo = "Capital contable", Explicacion = "El capital contable representa la parte que pertenece al dueño o socios. Se forma con aportaciones, utilidades retenidas o pérdidas acumuladas.", Ejemplo = "Capital social, Aportaciones de socios, Utilidad del ejercicio y Pérdida del ejercicio.", Tip = "Capital = lo que realmente pertenece a los propietarios después de restar deudas." },
        new Leccion { Titulo = "Ingresos", Explicacion = "Los ingresos son aumentos económicos que se generan principalmente por vender productos o prestar servicios.", Ejemplo = "Ventas, Ingresos por servicios, Intereses ganados y Comisiones ganadas.", Tip = "Si entra dinero por la actividad del negocio, suele ser ingreso." },
        new Leccion { Titulo = "Gastos", Explicacion = "Los gastos son salidas de dinero o consumos necesarios para que la empresa funcione. Disminuyen la utilidad.", Ejemplo = "Gasto de renta, Gasto de luz, Gasto de teléfono, Sueldos, Publicidad y Papelería.", Tip = "Si se paga para operar el negocio y no se espera recuperarlo directamente, suele ser gasto." },
        new Leccion { Titulo = "Cargo y abono", Explicacion = "El cargo se registra en el lado izquierdo de una cuenta T y el abono en el lado derecho. Dependiendo del tipo de cuenta, un cargo o abono puede aumentar o disminuir su saldo.", Ejemplo = "Caja aumenta con cargos cuando entra dinero y disminuye con abonos cuando sale dinero.", Tip = "Cargo no siempre significa aumentar; depende de la naturaleza de la cuenta." },
        new Leccion { Titulo = "Cuenta T", Explicacion = "La cuenta T es un esquema visual que ayuda a representar cargos y abonos. A la izquierda se coloca el debe y a la derecha el haber.", Ejemplo = "En Caja: si entra efectivo se registra en el debe; si sale efectivo se registra en el haber.", Tip = "Es útil para practicar antes de hacer asientos contables completos." },
        new Leccion { Titulo = "Naturaleza de las cuentas", Explicacion = "Cada tipo de cuenta tiene una naturaleza. Activo y gastos aumentan con cargo. Pasivo, capital e ingresos aumentan con abono.", Ejemplo = "Si aumentan las ventas, se abona Ventas. Si aumenta Caja, se carga Caja.", Tip = "Regla rápida: Activo y gastos cargan para aumentar; pasivo, capital e ingresos abonan para aumentar." },
        new Leccion { Titulo = "Partida doble", Explicacion = "La partida doble indica que en cada operación debe existir al menos un cargo y un abono por la misma cantidad. Esto mantiene el equilibrio contable.", Ejemplo = "Si compras mercancía de contado por $500: cargas Mercancías por $500 y abonas Caja por $500.", Tip = "Todo movimiento tiene origen y destino." },
        new Leccion { Titulo = "Ecuación contable básica", Explicacion = "La ecuación contable muestra la relación entre lo que tiene la empresa, lo que debe y lo que pertenece a los dueños.", Ejemplo = "Activo = Pasivo + Capital. Si una empresa tiene $10,000 en activos y debe $4,000, su capital es $6,000.", Tip = "Si un lado cambia, el otro también debe explicarlo." },
        new Leccion { Titulo = "Asiento contable", Explicacion = "Un asiento contable es el registro formal de una operación. Incluye fecha, cuentas afectadas, cargos, abonos y una breve descripción.", Ejemplo = "Compra de equipo de cómputo de contado: se carga Equipo de cómputo y se abona Bancos.", Tip = "Primero identifica qué cuenta aumenta y cuál disminuye." },
        new Leccion { Titulo = "Balanza de comprobación", Explicacion = "Es un reporte que muestra los saldos de las cuentas para verificar que la suma de cargos sea igual a la suma de abonos.", Ejemplo = "Si los cargos suman $15,000, los abonos también deben sumar $15,000.", Tip = "Si no cuadra, probablemente hubo un error en el registro." },
        new Leccion { Titulo = "Estados financieros básicos", Explicacion = "Son reportes que resumen la situación económica de la empresa. Los más conocidos son el balance general y el estado de resultados.", Ejemplo = "El balance muestra activos, pasivos y capital. El estado de resultados muestra ingresos, gastos y utilidad o pérdida.", Tip = "Sirven para explicar la salud del negocio." }
    };

    public static List<Pregunta> Preguntas = new()
    {
        new Pregunta { Texto = "¿Qué representa el activo?", Opciones = new() { "Deudas", "Bienes y derechos", "Gastos", "Ventas" }, Respuesta = "Bienes y derechos", Retroalimentacion = "El activo son los recursos que posee la empresa." },
        new Pregunta { Texto = "¿Cuál de estas cuentas es de pasivo?", Opciones = new() { "Caja", "Bancos", "Proveedores", "Equipo de cómputo" }, Respuesta = "Proveedores", Retroalimentacion = "Proveedores representa una deuda por pagar." },
        new Pregunta { Texto = "¿Dónde se coloca el cargo en la cuenta T?", Opciones = new() { "Izquierda", "Derecha", "Arriba", "Abajo" }, Respuesta = "Izquierda", Retroalimentacion = "El cargo se registra en el debe, del lado izquierdo." },
        new Pregunta { Texto = "¿Qué cuenta representa dinero disponible?", Opciones = new() { "Caja", "Proveedores", "Capital", "Gasto de renta" }, Respuesta = "Caja", Retroalimentacion = "Caja representa efectivo disponible." },
        new Pregunta { Texto = "¿Qué representa el capital?", Opciones = new() { "Deuda con bancos", "Inversión del dueño o socios", "Mercancía vendida", "Dinero prestado" }, Respuesta = "Inversión del dueño o socios", Retroalimentacion = "El capital refleja la aportación del propietario o socios." },
        new Pregunta { Texto = "¿Qué tipo de cuenta es Ventas?", Opciones = new() { "Activo", "Pasivo", "Ingreso", "Gasto" }, Respuesta = "Ingreso", Retroalimentacion = "Ventas es un ingreso porque representa dinero generado por la actividad del negocio." },
        new Pregunta { Texto = "¿Qué indica la partida doble?", Opciones = new() { "Solo se registra una cuenta", "Debe haber cargo y abono por la misma cantidad", "Solo se registran ingresos", "Los gastos no se registran" }, Respuesta = "Debe haber cargo y abono por la misma cantidad", Retroalimentacion = "La partida doble mantiene el equilibrio contable." },
        new Pregunta { Texto = "¿Cuál cuenta aumenta con abono?", Opciones = new() { "Caja", "Bancos", "Ventas", "Clientes" }, Respuesta = "Ventas", Retroalimentacion = "Los ingresos aumentan con abono." },
        new Pregunta { Texto = "¿Cuál cuenta aumenta con cargo?", Opciones = new() { "Proveedores", "Capital social", "Caja", "Ventas" }, Respuesta = "Caja", Retroalimentacion = "Las cuentas de activo aumentan con cargo." },
        new Pregunta { Texto = "¿Qué reporte revisa que cargos y abonos cuadren?", Opciones = new() { "Factura", "Balanza de comprobación", "Contrato", "Nota de venta" }, Respuesta = "Balanza de comprobación", Retroalimentacion = "La balanza ayuda a verificar el equilibrio entre cargos y abonos." }
    };

    public static List<Cuenta> Cuentas = new()
    {
        new Cuenta { Nombre = "Caja", Tipo = "Activo", Descripcion = "Dinero en efectivo disponible." },
        new Cuenta { Nombre = "Bancos", Tipo = "Activo", Descripcion = "Dinero guardado en cuentas bancarias." },
        new Cuenta { Nombre = "Clientes", Tipo = "Activo", Descripcion = "Personas o empresas que deben por ventas a crédito." },
        new Cuenta { Nombre = "Documentos por cobrar", Tipo = "Activo", Descripcion = "Derechos de cobro respaldados por documentos." },
        new Cuenta { Nombre = "Deudores diversos", Tipo = "Activo", Descripcion = "Personas que deben dinero por conceptos distintos a ventas." },
        new Cuenta { Nombre = "Mercancías", Tipo = "Activo", Descripcion = "Productos disponibles para vender." },
        new Cuenta { Nombre = "Inventario", Tipo = "Activo", Descripcion = "Existencias de productos o materiales." },
        new Cuenta { Nombre = "IVA acreditable", Tipo = "Activo", Descripcion = "IVA pagado que puede acreditarse." },
        new Cuenta { Nombre = "Equipo de cómputo", Tipo = "Activo", Descripcion = "Computadoras y dispositivos usados en la empresa." },
        new Cuenta { Nombre = "Equipo de oficina", Tipo = "Activo", Descripcion = "Herramientas y equipo usado en oficinas." },
        new Cuenta { Nombre = "Mobiliario", Tipo = "Activo", Descripcion = "Muebles usados por la empresa." },
        new Cuenta { Nombre = "Maquinaria", Tipo = "Activo", Descripcion = "Máquinas utilizadas para producir o trabajar." },
        new Cuenta { Nombre = "Terrenos", Tipo = "Activo", Descripcion = "Propiedades de tierra de la empresa." },
        new Cuenta { Nombre = "Edificios", Tipo = "Activo", Descripcion = "Construcciones propiedad de la empresa." },
        new Cuenta { Nombre = "Papelería y útiles", Tipo = "Activo", Descripcion = "Material comprado que todavía no se consume." },
        new Cuenta { Nombre = "Seguros pagados por anticipado", Tipo = "Activo", Descripcion = "Servicios pagados antes de usarse." },

        new Cuenta { Nombre = "Proveedores", Tipo = "Pasivo", Descripcion = "Deudas por compra de mercancía a crédito." },
        new Cuenta { Nombre = "Acreedores diversos", Tipo = "Pasivo", Descripcion = "Deudas por conceptos distintos a mercancías." },
        new Cuenta { Nombre = "Documentos por pagar", Tipo = "Pasivo", Descripcion = "Obligaciones respaldadas por documentos." },
        new Cuenta { Nombre = "Préstamo bancario", Tipo = "Pasivo", Descripcion = "Dinero que se debe al banco." },
        new Cuenta { Nombre = "Hipoteca por pagar", Tipo = "Pasivo", Descripcion = "Deuda garantizada con un inmueble." },
        new Cuenta { Nombre = "Impuestos por pagar", Tipo = "Pasivo", Descripcion = "Obligaciones pendientes con autoridad fiscal." },
        new Cuenta { Nombre = "IVA por pagar", Tipo = "Pasivo", Descripcion = "IVA cobrado pendiente de entregar." },
        new Cuenta { Nombre = "Sueldos por pagar", Tipo = "Pasivo", Descripcion = "Salarios pendientes de pago." },
        new Cuenta { Nombre = "Rentas cobradas por anticipado", Tipo = "Pasivo", Descripcion = "Dinero recibido antes de prestar el servicio." },
        new Cuenta { Nombre = "Intereses por pagar", Tipo = "Pasivo", Descripcion = "Intereses pendientes de liquidar." },

        new Cuenta { Nombre = "Capital social", Tipo = "Capital", Descripcion = "Aportación inicial de socios o dueño." },
        new Cuenta { Nombre = "Aportaciones de socios", Tipo = "Capital", Descripcion = "Recursos entregados por los socios." },
        new Cuenta { Nombre = "Utilidad del ejercicio", Tipo = "Capital", Descripcion = "Ganancia obtenida en el periodo." },
        new Cuenta { Nombre = "Pérdida del ejercicio", Tipo = "Capital", Descripcion = "Resultado negativo del periodo." },
        new Cuenta { Nombre = "Utilidades retenidas", Tipo = "Capital", Descripcion = "Ganancias acumuladas no retiradas." },

        new Cuenta { Nombre = "Ventas", Tipo = "Ingreso", Descripcion = "Ingresos por vender productos." },
        new Cuenta { Nombre = "Ingresos por servicios", Tipo = "Ingreso", Descripcion = "Ingresos por prestar servicios." },
        new Cuenta { Nombre = "Intereses ganados", Tipo = "Ingreso", Descripcion = "Dinero ganado por intereses." },
        new Cuenta { Nombre = "Comisiones ganadas", Tipo = "Ingreso", Descripcion = "Ingresos por comisiones." },
        new Cuenta { Nombre = "Rentas cobradas", Tipo = "Ingreso", Descripcion = "Ingresos por rentar bienes." },
        new Cuenta { Nombre = "Descuentos sobre compras", Tipo = "Ingreso", Descripcion = "Beneficio obtenido al comprar con descuento." },

        new Cuenta { Nombre = "Gasto de renta", Tipo = "Gasto", Descripcion = "Pago por usar un local u oficina." },
        new Cuenta { Nombre = "Gasto de luz", Tipo = "Gasto", Descripcion = "Pago de energía eléctrica." },
        new Cuenta { Nombre = "Gasto de agua", Tipo = "Gasto", Descripcion = "Pago del servicio de agua." },
        new Cuenta { Nombre = "Gasto de teléfono", Tipo = "Gasto", Descripcion = "Pago de telefonía o internet." },
        new Cuenta { Nombre = "Sueldos y salarios", Tipo = "Gasto", Descripcion = "Pago a trabajadores." },
        new Cuenta { Nombre = "Publicidad", Tipo = "Gasto", Descripcion = "Pago para promocionar el negocio." },
        new Cuenta { Nombre = "Papelería consumida", Tipo = "Gasto", Descripcion = "Material de oficina ya utilizado." },
        new Cuenta { Nombre = "Mantenimiento", Tipo = "Gasto", Descripcion = "Pago para conservar equipo o instalaciones." },
        new Cuenta { Nombre = "Depreciación", Tipo = "Gasto", Descripcion = "Desgaste contable de activos fijos." },
        new Cuenta { Nombre = "Intereses pagados", Tipo = "Gasto", Descripcion = "Costo financiero por préstamos." },
        new Cuenta { Nombre = "Comisiones pagadas", Tipo = "Gasto", Descripcion = "Pago de comisiones a terceros." }
    };
}
