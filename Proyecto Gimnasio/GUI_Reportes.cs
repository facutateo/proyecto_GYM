using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Gimnasio
{
    public partial class GUI_Reportes : Form
    {
        public GUI_Reportes()
        {
            InitializeComponent();
        }
        BLL.Reporte gestorReporte = new BLL.Reporte();

        const int ReporteGananciaPorMes = 0;
        const int ReportePlanMasUtilizado = 1;
        const int ReporteClasesMasInscriptos = 2;
        const int ReporteAfluenciaAltas = 3;
        const int ReporteAfluenciaInscripciones = 4;
        const int ReporteSuscripcionesPorVencer = 5;

        private void GUI_Reportes_Load(object sender, EventArgs e)
        {
            cmbReporte.Items.AddRange(new object[]
            {
                "Ganancia por mes",
                "Plan más utilizado",
                "Clases con más inscriptos",
                "Afluencia por altas de suscripción",
                "Afluencia por inscripciones a clases",
                "Suscripciones próximas a vencer"
            });
            cmbReporte.SelectedIndex = 0;
            CargarResumen();
        }

        private void CargarResumen()
        {
            try
            {
                lblGananciaTotal.Text = $"Ganancia total: {gestorReporte.GananciaTotal():C}";
                BE.ReporteMes mayor = gestorReporte.MesMayorGanancia();
                BE.ReporteMes menor = gestorReporte.MesMenorGanancia();
                lblMesMayorGanancia.Text = mayor == null ? "Mes de mayor ganancia: -" : $"Mes de mayor ganancia: {mayor.Periodo} ({mayor.Valor:C})";
                lblMesMenorGanancia.Text = menor == null ? "Mes de menor ganancia: -" : $"Mes de menor ganancia: {menor.Periodo} ({menor.Valor:C})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool esVencimiento = cmbReporte.SelectedIndex == ReporteSuscripcionesPorVencer;
            lblDias.Visible = esVencimiento;
            numDias.Visible = esVencimiento;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvReporte.DataSource = null;
                lblResultado.Text = "";
                switch (cmbReporte.SelectedIndex)
                {
                    case ReporteGananciaPorMes:
                        MostrarReporteMes(gestorReporte.GananciaPorMes(), "ganancia", true);
                        break;
                    case ReportePlanMasUtilizado:
                        MostrarReporteItem(gestorReporte.PlanMasUtilizado(), "Plan más utilizado");
                        break;
                    case ReporteClasesMasInscriptos:
                        MostrarReporteItem(gestorReporte.ClasesMasInscriptos(), "Clase con más inscriptos");
                        break;
                    case ReporteAfluenciaAltas:
                        MostrarReporteMes(gestorReporte.AfluenciaPorMes(false), "afluencia", false);
                        break;
                    case ReporteAfluenciaInscripciones:
                        MostrarReporteMes(gestorReporte.AfluenciaPorMes(true), "afluencia", false);
                        break;
                    case ReporteSuscripcionesPorVencer:
                        List<BE.SuscripcionPorVencer> porVencer = gestorReporte.SuscripcionesPorVencer((int)numDias.Value);
                        dgvReporte.DataSource = porVencer;
                        lblResultado.Text = $"{porVencer.Count} suscripciones vencen en los próximos {numDias.Value} días";
                        break;
                    default:
                        throw new Exception("Debe seleccionar un reporte");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarReporteMes(List<BE.ReporteMes> datos, string concepto, bool esDinero)
        {
            dgvReporte.DataSource = datos.Select(d => new
            {
                d.Periodo,
                Valor = esDinero ? d.Valor.ToString("C") : d.Valor.ToString("0")
            }).ToList();

            if (datos.Count == 0)
            {
                lblResultado.Text = "No hay datos para mostrar";
                return;
            }
            BE.ReporteMes mayor = datos.OrderByDescending(d => d.Valor).First();
            BE.ReporteMes menor = datos.OrderBy(d => d.Valor).First();
            string formato = esDinero ? "C" : "0";
            lblResultado.Text = $"Mayor {concepto}: {mayor.Periodo} ({mayor.Valor.ToString(formato)})   |   Menor {concepto}: {menor.Periodo} ({menor.Valor.ToString(formato)})";
        }

        private void MostrarReporteItem(List<BE.ReporteItem> datos, string titulo)
        {
            dgvReporte.DataSource = datos.Select(d => new
            {
                d.Descripcion,
                d.Cantidad,
                Porcentaje = $"{d.Porcentaje:0.00} %"
            }).ToList();

            if (datos.Count == 0 || datos[0].Cantidad == 0)
            {
                lblResultado.Text = "No hay datos para mostrar";
                return;
            }
            lblResultado.Text = $"{titulo}: {datos[0].Descripcion} ({datos[0].Porcentaje:0.00} %)";
        }
    }
}
