namespace BarberBook.WinForms;

public class MainForm : Form
{
    // ⚠ Cambia el puerto por el de tu API (launchSettings.json, perfil "http")
    private readonly ApiClient _api = new("http://localhost:5080/");

    private readonly TabControl tabs = new() { Dock = DockStyle.Fill };
    private readonly StatusStrip barra = new();
    private readonly ToolStripStatusLabel lblEstado = new("Listo");

    // Pestaña Clientes
    private readonly TextBox txtCliNombre = new();
    private readonly TextBox txtCliTel = new();
    private readonly DataGridView dgvClientes = CrearGrid();

    // Pestaña Barberos
    private readonly TextBox txtBarNombre = new();
    private readonly TextBox txtBarTel = new();
    private readonly TextBox txtBarEsp = new();
    private readonly DataGridView dgvBarberos = CrearGrid();

    // Pestaña Nueva reserva
    private readonly ComboBox cmbResCliente = CrearCombo();
    private readonly ComboBox cmbResBarbero = CrearCombo();
    private readonly ComboBox cmbResServicio = CrearCombo();
    private readonly DateTimePicker dtpResFecha = new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd/MM/yyyy  HH:mm",
        Value = DateTime.Today.AddDays(1).AddHours(10)
    };

    // Pestaña Agenda
    private readonly DateTimePicker dtpDia = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today };
    private readonly ComboBox cmbFiltroBarbero = CrearCombo();
    private readonly DataGridView dgvReservas = CrearGrid();
    private readonly Label lblTotal = new() { AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold) };

    public MainForm()
    {
        Text = "BarberBook - Reservas de Barbería";
        Font = new Font("Segoe UI", 10);
        Size = new Size(920, 640);
        StartPosition = FormStartPosition.CenterScreen;

        cmbResCliente.DisplayMember = "Nombre";
        cmbResBarbero.DisplayMember = "Nombre";
        cmbResServicio.DisplayMember = "Texto";
        cmbFiltroBarbero.DisplayMember = "Nombre";

        ConstruirTabClientes();
        ConstruirTabBarberos();
        ConstruirTabReserva();
        ConstruirTabAgenda();

        barra.Items.Add(lblEstado);
        Controls.Add(tabs);    // primero el que llena
        Controls.Add(barra);   // luego la barra inferior

        Load += async (_, _) => await Ejecutar(CargarTodo);
    }

    // =====================  CONSTRUCCIÓN DE LA INTERFAZ  =====================

    private void ConstruirTabClientes()
    {
        var tab = new TabPage("Clientes");
        txtCliNombre.SetBounds(120, 20, 280, 28);
        txtCliTel.SetBounds(120, 60, 280, 28);
        dgvClientes.SetBounds(20, 150, 850, 380);

        tab.Controls.AddRange(new Control[]
        {
            Etiqueta("Nombre:", 20, 23), txtCliNombre,
            Etiqueta("Teléfono:", 20, 63), txtCliTel,
            Boton("Registrar cliente", 120, 100, 180, RegistrarCliente),
            dgvClientes
        });
        tabs.TabPages.Add(tab);
    }

    private void ConstruirTabBarberos()
    {
        var tab = new TabPage("Barberos");
        txtBarNombre.SetBounds(120, 20, 280, 28);
        txtBarTel.SetBounds(120, 60, 280, 28);
        txtBarEsp.SetBounds(120, 100, 280, 28);
        dgvBarberos.SetBounds(20, 190, 850, 340);

        tab.Controls.AddRange(new Control[]
        {
            Etiqueta("Nombre:", 20, 23), txtBarNombre,
            Etiqueta("Teléfono:", 20, 63), txtBarTel,
            Etiqueta("Especialidad:", 20, 103), txtBarEsp,
            Boton("Registrar barbero", 120, 140, 180, RegistrarBarbero),
            dgvBarberos
        });
        tabs.TabPages.Add(tab);
    }

    private void ConstruirTabReserva()
    {
        var tab = new TabPage("Nueva reserva");
        cmbResCliente.SetBounds(150, 20, 380, 28);
        cmbResBarbero.SetBounds(150, 60, 380, 28);
        cmbResServicio.SetBounds(150, 100, 380, 28);
        dtpResFecha.SetBounds(150, 140, 220, 28);

        tab.Controls.AddRange(new Control[]
        {
            Etiqueta("Cliente:", 20, 23), cmbResCliente,
            Etiqueta("Barbero:", 20, 63), cmbResBarbero,
            Etiqueta("Servicio:", 20, 103), cmbResServicio,
            Etiqueta("Fecha y hora:", 20, 143), dtpResFecha,
            Boton("Crear reserva", 150, 195, 180, CrearReserva),
            Boton("Recargar listas", 345, 195, 185, CargarTodo)
        });
        tabs.TabPages.Add(tab);
    }

    private void ConstruirTabAgenda()
    {
        var tab = new TabPage("Agenda del día");
        dtpDia.SetBounds(70, 20, 130, 28);
        cmbFiltroBarbero.SetBounds(310, 20, 220, 28);
        dgvReservas.SetBounds(20, 70, 850, 380);

        lblTotal.Location = new Point(20, 470);
        lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

        var btnCancelar = Boton("Cancelar reserva seleccionada", 600, 465, 270, CancelarReserva);
        btnCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        tab.Controls.AddRange(new Control[]
        {
            Etiqueta("Día:", 20, 23), dtpDia,
            Etiqueta("Barbero:", 235, 23), cmbFiltroBarbero,
            Boton("Consultar", 550, 18, 120, CargarAgenda),
            dgvReservas, lblTotal, btnCancelar
        });
        tabs.TabPages.Add(tab);
    }

    // =====================  CARGA DE DATOS  =====================

    private async Task CargarTodo()
    {
        await CargarClientes();
        await CargarBarberos();
        await CargarServicios();
        await CargarAgenda();
        lblEstado.Text = "Datos cargados.";
    }

    private async Task CargarClientes()
    {
        var lista = await _api.ListarClientes();
        dgvClientes.DataSource = lista;
        cmbResCliente.DataSource = lista.ToList();   // copia para que no se sincronicen las selecciones
    }

    private async Task CargarBarberos()
    {
        var lista = await _api.ListarBarberos();
        dgvBarberos.DataSource = lista;
        cmbResBarbero.DataSource = lista.ToList();

        var filtro = new List<BarberoDto> { new(0, "(Todos)", "", "") };
        filtro.AddRange(lista);
        cmbFiltroBarbero.DataSource = filtro;
    }

    private async Task CargarServicios() =>
        cmbResServicio.DataSource = await _api.ListarServicios();

    private async Task CargarAgenda()
    {
        int? barberoId = null;
        if (cmbFiltroBarbero.SelectedItem is BarberoDto b && b.Id != 0) barberoId = b.Id;

        var lista = await _api.ListarReservas(dtpDia.Value, barberoId);
        dgvReservas.DataSource = lista;

        Columna(dgvReservas, "FechaHora", "Fecha y hora", "dd/MM/yyyy HH:mm");
        Columna(dgvReservas, "Precio", "Precio (RD$)", "N2");

        foreach (DataGridViewRow fila in dgvReservas.Rows)
            if (fila.DataBoundItem is ReservaDto { Estado: "Cancelada" })
                fila.DefaultCellStyle.ForeColor = Color.Gray;

        var total = lista.Where(r => r.Estado != "Cancelada").Sum(r => r.Precio);
        lblTotal.Text = $"Total del día: RD$ {total:N2}";
    }

    // =====================  ACCIONES  =====================

    private async Task RegistrarCliente()
    {
        var r = await _api.RegistrarCliente(txtCliNombre.Text, txtCliTel.Text);
        Mostrar(r);
        if (!r.Ok) return;
        txtCliNombre.Clear();
        txtCliTel.Clear();
        await CargarClientes();
    }

    private async Task RegistrarBarbero()
    {
        var r = await _api.RegistrarBarbero(txtBarNombre.Text, txtBarTel.Text, txtBarEsp.Text);
        Mostrar(r);
        if (!r.Ok) return;
        txtBarNombre.Clear();
        txtBarTel.Clear();
        txtBarEsp.Clear();
        await CargarBarberos();
    }

    private async Task CrearReserva()
    {
        if (cmbResCliente.SelectedItem is not PersonaDto cliente ||
            cmbResBarbero.SelectedItem is not BarberoDto barbero ||
            cmbResServicio.SelectedItem is not ServicioDto servicio)
        {
            MessageBox.Show("Selecciona un cliente, un barbero y un servicio.", "Faltan datos");
            return;
        }

        var r = await _api.CrearReserva(cliente.Id, barbero.Id, servicio.Id, dtpResFecha.Value);
        Mostrar(r);
        if (!r.Ok) return;

        dtpDia.Value = dtpResFecha.Value.Date;   // muestra el día en la agenda
        await CargarAgenda();
    }

    private async Task CancelarReserva()
    {
        if (dgvReservas.CurrentRow?.DataBoundItem is not ReservaDto reserva)
        {
            MessageBox.Show("Selecciona una reserva de la lista.", "Cancelar reserva");
            return;
        }
        if (reserva.Estado == "Cancelada")
        {
            MessageBox.Show("Esa reserva ya está cancelada.", "Cancelar reserva");
            return;
        }

        var confirmar = MessageBox.Show($"¿Cancelar la reserva #{reserva.Id} de {reserva.Cliente}?",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirmar != DialogResult.Yes) return;

        Mostrar(await _api.CancelarReserva(reserva.Id));
        await CargarAgenda();
    }

    // =====================  AYUDAS  =====================

    // Ejecuta una acción y maneja el error de "servidor apagado"
    private async Task Ejecutar(Func<Task> accion)
    {
        try
        {
            UseWaitCursor = true;
            await accion();
        }
        catch (HttpRequestException)
        {
            lblEstado.Text = "Sin conexión con el servidor.";
            MessageBox.Show("No se pudo conectar con el servidor.\n¿Está corriendo la API?",
                "Sin conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void Mostrar(Resultado r)
    {
        lblEstado.Text = r.Mensaje;
        MessageBox.Show(r.Mensaje,
            r.Ok ? "Éxito" : "No se pudo completar",
            MessageBoxButtons.OK,
            r.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private Button Boton(string texto, int x, int y, int ancho, Func<Task> accion)
    {
        var b = new Button
        {
            Text = texto,
            Location = new Point(x, y),
            Size = new Size(ancho, 32),
            BackColor = Color.FromArgb(33, 37, 41),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        b.Click += async (_, _) => await Ejecutar(accion);
        return b;
    }

    private static Label Etiqueta(string texto, int x, int y) =>
        new() { Text = texto, Location = new Point(x, y), AutoSize = true };

    private static ComboBox CrearCombo() => new() { DropDownStyle = ComboBoxStyle.DropDownList };

    private static DataGridView CrearGrid() => new()
    {
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        MultiSelect = false,
        RowHeadersVisible = false,
        BackgroundColor = Color.White,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
    };

    private static void Columna(DataGridView dgv, string nombre, string? titulo = null, string? formato = null)
    {
        if (dgv.Columns[nombre] is not DataGridViewColumn c) return;
        if (titulo != null) c.HeaderText = titulo;
        if (formato != null) c.DefaultCellStyle.Format = formato;
    }
}