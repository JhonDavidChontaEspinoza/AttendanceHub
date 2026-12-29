using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SystemAcApi.Common.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCoreModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "system_ac");

            migrationBuilder.CreateTable(
                name: "almacen",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CodigoSunat = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_almacen", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "categoria",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categoria", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cierre_periodo",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Anio = table.Column<int>(type: "integer", nullable: false),
                    Mes = table.Column<int>(type: "integer", nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CerradoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CerradoPor = table.Column<string>(type: "text", nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cierre_periodo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "familia",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Codigo = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_familia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "lista_precio",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Periodo = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
                    CalendarioCosto = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lista_precio", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "operacion_campamento",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Codigo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_operacion_campamento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tercero",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Documento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    EsProveedor = table.Column<bool>(type: "boolean", nullable: false),
                    EsSolicitante = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tercero", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tipo_comida",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Codigo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tipo_comida", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tipo_movimiento",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Codigo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Naturaleza = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tipo_movimiento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "unidad_medida",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unidad_medida", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "requisicion",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    OperacionId = table.Column<long>(type: "bigint", nullable: false),
                    SolicitanteId = table.Column<long>(type: "bigint", nullable: false),
                    FechaSolicitud = table.Column<DateOnly>(type: "date", nullable: false),
                    FechaProduccion = table.Column<DateOnly>(type: "date", nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ListaPrecioId = table.Column<long>(type: "bigint", nullable: false),
                    AlmacenId = table.Column<long>(type: "bigint", nullable: false),
                    MotivoEspecial = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_requisicion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_requisicion_almacen_AlmacenId",
                        column: x => x.AlmacenId,
                        principalSchema: "system_ac",
                        principalTable: "almacen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_requisicion_lista_precio_ListaPrecioId",
                        column: x => x.ListaPrecioId,
                        principalSchema: "system_ac",
                        principalTable: "lista_precio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_requisicion_operacion_campamento_OperacionId",
                        column: x => x.OperacionId,
                        principalSchema: "system_ac",
                        principalTable: "operacion_campamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_requisicion_tercero_SolicitanteId",
                        column: x => x.SolicitanteId,
                        principalSchema: "system_ac",
                        principalTable: "tercero",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "presupuesto_racion",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OperacionId = table.Column<long>(type: "bigint", nullable: false),
                    TipoComidaId = table.Column<long>(type: "bigint", nullable: false),
                    Monto = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    VigenteDesde = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    VigenteHasta = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_presupuesto_racion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_presupuesto_racion_operacion_campamento_OperacionId",
                        column: x => x.OperacionId,
                        principalSchema: "system_ac",
                        principalTable: "operacion_campamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_presupuesto_racion_tipo_comida_TipoComidaId",
                        column: x => x.TipoComidaId,
                        principalSchema: "system_ac",
                        principalTable: "tipo_comida",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "producto",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Codigo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PrecioReferencia = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    FamiliaId = table.Column<long>(type: "bigint", nullable: false),
                    UnidadMedidaId = table.Column<long>(type: "bigint", nullable: false),
                    CategoriaId = table.Column<long>(type: "bigint", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_producto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_producto_categoria_CategoriaId",
                        column: x => x.CategoriaId,
                        principalSchema: "system_ac",
                        principalTable: "categoria",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_producto_familia_FamiliaId",
                        column: x => x.FamiliaId,
                        principalSchema: "system_ac",
                        principalTable: "familia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_producto_unidad_medida_UnidadMedidaId",
                        column: x => x.UnidadMedidaId,
                        principalSchema: "system_ac",
                        principalTable: "unidad_medida",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "movimiento_cabecera",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TipoMovimientoId = table.Column<long>(type: "bigint", nullable: false),
                    AlmacenOrigenId = table.Column<long>(type: "bigint", nullable: true),
                    AlmacenDestinoId = table.Column<long>(type: "bigint", nullable: true),
                    Documento = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    TerceroId = table.Column<long>(type: "bigint", nullable: true),
                    RequisicionId = table.Column<long>(type: "bigint", nullable: true),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movimiento_cabecera", x => x.Id);
                    table.ForeignKey(
                        name: "FK_movimiento_cabecera_almacen_AlmacenDestinoId",
                        column: x => x.AlmacenDestinoId,
                        principalSchema: "system_ac",
                        principalTable: "almacen",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_movimiento_cabecera_almacen_AlmacenOrigenId",
                        column: x => x.AlmacenOrigenId,
                        principalSchema: "system_ac",
                        principalTable: "almacen",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_movimiento_cabecera_requisicion_RequisicionId",
                        column: x => x.RequisicionId,
                        principalSchema: "system_ac",
                        principalTable: "requisicion",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_movimiento_cabecera_tercero_TerceroId",
                        column: x => x.TerceroId,
                        principalSchema: "system_ac",
                        principalTable: "tercero",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_movimiento_cabecera_tipo_movimiento_TipoMovimientoId",
                        column: x => x.TipoMovimientoId,
                        principalSchema: "system_ac",
                        principalTable: "tipo_movimiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "requisicion_comida",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RequisicionId = table.Column<long>(type: "bigint", nullable: false),
                    TipoComidaId = table.Column<long>(type: "bigint", nullable: false),
                    Raciones = table.Column<int>(type: "integer", nullable: false),
                    PresupuestoRacion = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    OperacionId = table.Column<long>(type: "bigint", nullable: false),
                    FechaProduccion = table.Column<DateOnly>(type: "date", nullable: false),
                    Anulada = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_requisicion_comida", x => x.Id);
                    table.ForeignKey(
                        name: "FK_requisicion_comida_requisicion_RequisicionId",
                        column: x => x.RequisicionId,
                        principalSchema: "system_ac",
                        principalTable: "requisicion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_requisicion_comida_tipo_comida_TipoComidaId",
                        column: x => x.TipoComidaId,
                        principalSchema: "system_ac",
                        principalTable: "tipo_comida",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cierre_periodo_saldo",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CierreId = table.Column<long>(type: "bigint", nullable: false),
                    ProductoId = table.Column<long>(type: "bigint", nullable: false),
                    AlmacenId = table.Column<long>(type: "bigint", nullable: false),
                    StockInicial = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    ValorInicial = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    StockFinal = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    ValorFinal = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cierre_periodo_saldo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cierre_periodo_saldo_almacen_AlmacenId",
                        column: x => x.AlmacenId,
                        principalSchema: "system_ac",
                        principalTable: "almacen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_cierre_periodo_saldo_cierre_periodo_CierreId",
                        column: x => x.CierreId,
                        principalSchema: "system_ac",
                        principalTable: "cierre_periodo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_cierre_periodo_saldo_producto_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "system_ac",
                        principalTable: "producto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "lista_precio_detalle",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ListaPrecioId = table.Column<long>(type: "bigint", nullable: false),
                    ProductoId = table.Column<long>(type: "bigint", nullable: false),
                    Valor = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lista_precio_detalle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_lista_precio_detalle_lista_precio_ListaPrecioId",
                        column: x => x.ListaPrecioId,
                        principalSchema: "system_ac",
                        principalTable: "lista_precio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lista_precio_detalle_producto_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "system_ac",
                        principalTable: "producto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "requisicion_detalle",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RequisicionId = table.Column<long>(type: "bigint", nullable: false),
                    ProductoId = table.Column<long>(type: "bigint", nullable: false),
                    PrecioLista = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    CantidadDesayuno = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    CantidadAlmuerzo = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    CantidadCena = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    CantidadEspecial = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_requisicion_detalle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_requisicion_detalle_producto_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "system_ac",
                        principalTable: "producto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_requisicion_detalle_requisicion_RequisicionId",
                        column: x => x.RequisicionId,
                        principalSchema: "system_ac",
                        principalTable: "requisicion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "saldo_producto_almacen",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProductoId = table.Column<long>(type: "bigint", nullable: false),
                    AlmacenId = table.Column<long>(type: "bigint", nullable: false),
                    Stock = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    CostoPromedio = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_saldo_producto_almacen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_saldo_producto_almacen_almacen_AlmacenId",
                        column: x => x.AlmacenId,
                        principalSchema: "system_ac",
                        principalTable: "almacen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_saldo_producto_almacen_producto_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "system_ac",
                        principalTable: "producto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "despacho",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RequisicionId = table.Column<long>(type: "bigint", nullable: false),
                    Fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsuarioId = table.Column<long>(type: "bigint", nullable: false),
                    MovimientoId = table.Column<long>(type: "bigint", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_despacho", x => x.Id);
                    table.ForeignKey(
                        name: "FK_despacho_movimiento_cabecera_MovimientoId",
                        column: x => x.MovimientoId,
                        principalSchema: "system_ac",
                        principalTable: "movimiento_cabecera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_despacho_requisicion_RequisicionId",
                        column: x => x.RequisicionId,
                        principalSchema: "system_ac",
                        principalTable: "requisicion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "movimiento_detalle",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MovimientoId = table.Column<long>(type: "bigint", nullable: false),
                    ProductoId = table.Column<long>(type: "bigint", nullable: false),
                    Cantidad = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    CostoUnitario = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    CostoTotal = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    SaldoResultante = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    CostoPromedioResultante = table.Column<decimal>(type: "numeric(18,6)", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movimiento_detalle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_movimiento_detalle_movimiento_cabecera_MovimientoId",
                        column: x => x.MovimientoId,
                        principalSchema: "system_ac",
                        principalTable: "movimiento_cabecera",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_movimiento_detalle_producto_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "system_ac",
                        principalTable: "producto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "system_ac",
                table: "tipo_comida",
                columns: new[] { "Id", "Activo", "Codigo", "CreadoEn", "CreadoPor", "ModificadoEn", "ModificadoPor", "Nombre" },
                values: new object[,]
                {
                    { 1L, true, "DESAYUNO", new DateTime(2026, 11, 2, 22, 48, 51, 632, DateTimeKind.Utc).AddTicks(8528), "system", null, null, "DESAYUNO" },
                    { 2L, true, "ALMUERZO", new DateTime(2026, 11, 2, 22, 48, 51, 632, DateTimeKind.Utc).AddTicks(8966), "system", null, null, "ALMUERZO" },
                    { 3L, true, "CENA", new DateTime(2026, 11, 2, 22, 48, 51, 632, DateTimeKind.Utc).AddTicks(8967), "system", null, null, "CENA" }
                });

            migrationBuilder.InsertData(
                schema: "system_ac",
                table: "tipo_movimiento",
                columns: new[] { "Id", "Activo", "Codigo", "CreadoEn", "CreadoPor", "ModificadoEn", "ModificadoPor", "Naturaleza", "Nombre" },
                values: new object[,]
                {
                    { 1L, true, "COMPRA", new DateTime(2026, 11, 2, 22, 48, 51, 633, DateTimeKind.Utc).AddTicks(2864), "system", null, null, "Entrada", "COMPRA" },
                    { 2L, true, "CONSUMO_REQUISICION", new DateTime(2026, 11, 2, 22, 48, 51, 633, DateTimeKind.Utc).AddTicks(3292), "system", null, null, "Salida", "CONSUMO REQUISICION" },
                    { 3L, true, "AJUSTE_ENTRADA", new DateTime(2026, 11, 2, 22, 48, 51, 633, DateTimeKind.Utc).AddTicks(3293), "system", null, null, "Entrada", "AJUSTE ENTRADA" },
                    { 4L, true, "AJUSTE_SALIDA", new DateTime(2026, 11, 2, 22, 48, 51, 633, DateTimeKind.Utc).AddTicks(3294), "system", null, null, "Salida", "AJUSTE SALIDA" },
                    { 5L, true, "TRANSFERENCIA_SALIDA", new DateTime(2026, 11, 2, 22, 48, 51, 633, DateTimeKind.Utc).AddTicks(3295), "system", null, null, "Salida", "TRANSFERENCIA SALIDA" },
                    { 6L, true, "TRANSFERENCIA_ENTRADA", new DateTime(2026, 11, 2, 22, 48, 51, 633, DateTimeKind.Utc).AddTicks(3296), "system", null, null, "Entrada", "TRANSFERENCIA ENTRADA" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_almacen_CodigoSunat",
                schema: "system_ac",
                table: "almacen",
                column: "CodigoSunat",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cierre_periodo_Anio_Mes",
                schema: "system_ac",
                table: "cierre_periodo",
                columns: new[] { "Anio", "Mes" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cierre_periodo_saldo_AlmacenId",
                schema: "system_ac",
                table: "cierre_periodo_saldo",
                column: "AlmacenId");

            migrationBuilder.CreateIndex(
                name: "IX_cierre_periodo_saldo_CierreId",
                schema: "system_ac",
                table: "cierre_periodo_saldo",
                column: "CierreId");

            migrationBuilder.CreateIndex(
                name: "IX_cierre_periodo_saldo_ProductoId",
                schema: "system_ac",
                table: "cierre_periodo_saldo",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_despacho_MovimientoId",
                schema: "system_ac",
                table: "despacho",
                column: "MovimientoId");

            migrationBuilder.CreateIndex(
                name: "IX_despacho_RequisicionId",
                schema: "system_ac",
                table: "despacho",
                column: "RequisicionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_familia_Codigo",
                schema: "system_ac",
                table: "familia",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lista_precio_Periodo",
                schema: "system_ac",
                table: "lista_precio",
                column: "Periodo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lista_precio_detalle_ListaPrecioId_ProductoId",
                schema: "system_ac",
                table: "lista_precio_detalle",
                columns: new[] { "ListaPrecioId", "ProductoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lista_precio_detalle_ProductoId",
                schema: "system_ac",
                table: "lista_precio_detalle",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_movimiento_cabecera_AlmacenDestinoId",
                schema: "system_ac",
                table: "movimiento_cabecera",
                column: "AlmacenDestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_movimiento_cabecera_AlmacenOrigenId",
                schema: "system_ac",
                table: "movimiento_cabecera",
                column: "AlmacenOrigenId");

            migrationBuilder.CreateIndex(
                name: "IX_movimiento_cabecera_RequisicionId",
                schema: "system_ac",
                table: "movimiento_cabecera",
                column: "RequisicionId");

            migrationBuilder.CreateIndex(
                name: "IX_movimiento_cabecera_TerceroId",
                schema: "system_ac",
                table: "movimiento_cabecera",
                column: "TerceroId");

            migrationBuilder.CreateIndex(
                name: "IX_movimiento_cabecera_TipoMovimientoId",
                schema: "system_ac",
                table: "movimiento_cabecera",
                column: "TipoMovimientoId");

            migrationBuilder.CreateIndex(
                name: "IX_movimiento_detalle_MovimientoId",
                schema: "system_ac",
                table: "movimiento_detalle",
                column: "MovimientoId");

            migrationBuilder.CreateIndex(
                name: "IX_movimiento_detalle_ProductoId",
                schema: "system_ac",
                table: "movimiento_detalle",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_operacion_campamento_Codigo",
                schema: "system_ac",
                table: "operacion_campamento",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_presupuesto_racion_OperacionId_TipoComidaId_VigenteDesde",
                schema: "system_ac",
                table: "presupuesto_racion",
                columns: new[] { "OperacionId", "TipoComidaId", "VigenteDesde" });

            migrationBuilder.CreateIndex(
                name: "IX_presupuesto_racion_TipoComidaId",
                schema: "system_ac",
                table: "presupuesto_racion",
                column: "TipoComidaId");

            migrationBuilder.CreateIndex(
                name: "IX_producto_CategoriaId",
                schema: "system_ac",
                table: "producto",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_producto_Codigo",
                schema: "system_ac",
                table: "producto",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_producto_FamiliaId",
                schema: "system_ac",
                table: "producto",
                column: "FamiliaId");

            migrationBuilder.CreateIndex(
                name: "IX_producto_UnidadMedidaId",
                schema: "system_ac",
                table: "producto",
                column: "UnidadMedidaId");

            migrationBuilder.CreateIndex(
                name: "IX_requisicion_AlmacenId",
                schema: "system_ac",
                table: "requisicion",
                column: "AlmacenId");

            migrationBuilder.CreateIndex(
                name: "IX_requisicion_ListaPrecioId",
                schema: "system_ac",
                table: "requisicion",
                column: "ListaPrecioId");

            migrationBuilder.CreateIndex(
                name: "IX_requisicion_OperacionId",
                schema: "system_ac",
                table: "requisicion",
                column: "OperacionId");

            migrationBuilder.CreateIndex(
                name: "IX_requisicion_SolicitanteId",
                schema: "system_ac",
                table: "requisicion",
                column: "SolicitanteId");

            migrationBuilder.CreateIndex(
                name: "IX_requisicion_comida_OperacionId_FechaProduccion_TipoComidaId~",
                schema: "system_ac",
                table: "requisicion_comida",
                columns: new[] { "OperacionId", "FechaProduccion", "TipoComidaId", "Anulada" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_requisicion_comida_RequisicionId",
                schema: "system_ac",
                table: "requisicion_comida",
                column: "RequisicionId");

            migrationBuilder.CreateIndex(
                name: "IX_requisicion_comida_TipoComidaId",
                schema: "system_ac",
                table: "requisicion_comida",
                column: "TipoComidaId");

            migrationBuilder.CreateIndex(
                name: "IX_requisicion_detalle_ProductoId",
                schema: "system_ac",
                table: "requisicion_detalle",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_requisicion_detalle_RequisicionId",
                schema: "system_ac",
                table: "requisicion_detalle",
                column: "RequisicionId");

            migrationBuilder.CreateIndex(
                name: "IX_saldo_producto_almacen_AlmacenId",
                schema: "system_ac",
                table: "saldo_producto_almacen",
                column: "AlmacenId");

            migrationBuilder.CreateIndex(
                name: "IX_saldo_producto_almacen_ProductoId_AlmacenId",
                schema: "system_ac",
                table: "saldo_producto_almacen",
                columns: new[] { "ProductoId", "AlmacenId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tercero_Documento",
                schema: "system_ac",
                table: "tercero",
                column: "Documento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tipo_comida_Codigo",
                schema: "system_ac",
                table: "tipo_comida",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tipo_movimiento_Codigo",
                schema: "system_ac",
                table: "tipo_movimiento",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_unidad_medida_Codigo",
                schema: "system_ac",
                table: "unidad_medida",
                column: "Codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cierre_periodo_saldo",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "despacho",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "lista_precio_detalle",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "movimiento_detalle",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "presupuesto_racion",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "requisicion_comida",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "requisicion_detalle",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "saldo_producto_almacen",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "cierre_periodo",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "movimiento_cabecera",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "tipo_comida",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "producto",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "requisicion",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "tipo_movimiento",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "categoria",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "familia",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "unidad_medida",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "almacen",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "lista_precio",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "operacion_campamento",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "tercero",
                schema: "system_ac");
        }
    }
}
