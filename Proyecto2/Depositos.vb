Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient
Public Class Depositos
    Private Sub ButtonCerrar_Click(sender As Object, e As EventArgs) Handles ButtonCerrar.Click
        Close()
    End Sub
    'Validar entrada de datos en el textbox
    Private Sub TextBoxMonto_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBoxMonto.KeyPress
        ' Bloquear espacios
        If e.KeyChar = " "c Then
            e.Handled = True
            Return
        End If
        ' Permitir teclas de control (borrar, retroceso, etc.)
        If Char.IsControl(e.KeyChar) Then
            Return
        End If
        ' Obtener el texto actual del TextBox
        Dim textoActual As String = TextBoxMonto.Text
        ' Validar punto decimal
        If e.KeyChar = "."c Then
            ' No permitir punto al inicio ni más de uno
            If textoActual.Length = 0 OrElse textoActual.Contains(".") Then
                e.Handled = True
            End If
            Return
        End If
        ' Permitir solo dígitos
        If Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
            Return
        End If
        ' Validar máximo 2 dígitos después del punto decimal
        If textoActual.Contains(".") Then
            Dim posicionPunto As Integer = textoActual.IndexOf(".")
            Dim digitosDespuesDelPunto As Integer = textoActual.Length - posicionPunto - 1
            ' Si el cursor está después del punto y ya hay 2 dígitos, bloquear
            If TextBoxMonto.SelectionStart > posicionPunto AndAlso digitosDespuesDelPunto >= 2 Then
                e.Handled = True
            End If
        End If
    End Sub
    'Registrar depósito en la base de datos
    Private Sub ButtonRegistrar_Click(sender As Object, e As EventArgs) Handles ButtonRegistrar.Click
        Try
            AbrirConexion()
            'Validar que los campos no estén vacíos
            If String.IsNullOrWhiteSpace(ComboBox1.Text) OrElse String.IsNullOrWhiteSpace(TextBoxMonto.Text) Then
                MsgBox("Por favor, complete todos los campos.")
                Return
            End If
            Dim consulta As New MySqlCommand("INSERT INTO deposito (tipo_deposito, fecha_deposito, monto) 
            VALUES (@tipo_deposito, @fecha_deposito, @monto)", conexion)
            consulta.Parameters.AddWithValue("@tipo_deposito", ComboBox1.SelectedItem.ToString())
            consulta.Parameters.AddWithValue("@fecha_deposito", DateTimePicker1.Value.ToString("yyyy-MM-dd"))
            consulta.Parameters.AddWithValue("@monto", TextBoxMonto.Text)
            consulta.ExecuteNonQuery()
            MsgBox("Depósito registrado con éxito")
            ' Limpiar textbox
            TextBoxMonto.Clear()
            ComboBox1.SelectedIndex = -1
            DateTimePicker1.Value = DateTime.Now
            ' Actualizar historial
            CargarHistorial()
        Catch ex As Exception
            MsgBox("Error al registrar depósito: " & ex.Message)
        Finally
            CerrarConexion()
        End Try
    End Sub
    ' Mostrar historial de depósitos 
    Private Sub CargarHistorial()
        Try
            AbrirConexion()
            Dim consulta As New MySqlCommand("SELECT num_deposito, tipo_deposito, fecha_deposito, monto FROM deposito order by fecha_deposito desc", conexion)
            Dim adaptador As New MySqlDataAdapter(consulta)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)
            DataGridView1.DataSource = tabla
            ' Renombrar columnas
            If DataGridView1.Columns.Count = 4 Then
                DataGridView1.Columns(0).HeaderText = "Id"
                DataGridView1.Columns(1).HeaderText = "Tipo"
                DataGridView1.Columns(2).HeaderText = "Fecha"
                DataGridView1.Columns(3).HeaderText = "Monto"
            End If
            ' Ajustar ancho de columnas para ocupar todo el DataGridView
            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Catch ex As Exception
            MsgBox("Error al cargar historial de depósitos: " & ex.Message)
        Finally
            CerrarConexion()
        End Try
    End Sub
    ' Llamar a CargarHistorial al cargar el formulario
    Private Sub Depositos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarHistorial()
    End Sub
End Class