Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient
Public Class Proveedores
    Private Sub ButtonCerrar_Click(sender As Object, e As EventArgs) Handles ButtonCerrar.Click
        Close()
    End Sub
    'Validar textbox codigo de proveedor   
    Private Sub TextBoxCodigo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBoxCodigo.KeyPress
        ' Bloquear espacios
        If e.KeyChar = " "c Then
            e.Handled = True
            Return
        End If
        ' Permitir teclas de control (borrar, retroceso, etc.)
        If Char.IsControl(e.KeyChar) Then
            Return
        End If
        ' Permitir solo dígitos
        If Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
            Return
        End If
    End Sub
    Private Sub ButtonRegistrar_Click(sender As Object, e As EventArgs) Handles ButtonRegistrar.Click
        Try
            AbrirConexion()
            'Validar que todos los campos no estén vacíos
            If String.IsNullOrWhiteSpace(TextBoxCodigo.Text) OrElse String.IsNullOrWhiteSpace(TextBoxNombre.Text) OrElse
               String.IsNullOrWhiteSpace(TextBoxRUC.Text) OrElse String.IsNullOrWhiteSpace(TextBoxDireccion.Text) Then
                MsgBox("Por favor, complete todos los campos.")
                Return
            End If
            Dim consulta As New MySqlCommand("INSERT INTO proveedores (codigo_proveedor, nombre, ruc, direccion) 
            VALUES (@codigo_proveedor, @nombre, @ruc, @direccion)", conexion)
            consulta.Parameters.AddWithValue("@codigo_proveedor", TextBoxCodigo.Text)
            consulta.Parameters.AddWithValue("@nombre", TextBoxNombre.Text)
            consulta.Parameters.AddWithValue("@ruc", TextBoxRUC.Text)
            consulta.Parameters.AddWithValue("@direccion", TextBoxDireccion.Text)
            consulta.ExecuteNonQuery()
            MsgBox("Depósito registrado con éxito")
            ' Limpiar textbox
            TextBoxCodigo.Clear()
            TextBoxNombre.Clear()
            TextBoxRUC.Clear()
            TextBoxDireccion.Clear()
            ' Actualizar historial
            CargarHistorial()
        Catch ex As Exception
            MsgBox("Error al registrar depósito: " & ex.Message)
        Finally
            CerrarConexion()
        End Try
    End Sub
    ' Mostrar proveedores
    Private Sub CargarHistorial()
        Try
            AbrirConexion()
            Dim consulta As New MySqlCommand("SELECT codigo_proveedor, nombre, ruc, direccion FROM proveedores", conexion)
            Dim adaptador As New MySqlDataAdapter(consulta)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)
            DataGridView1.DataSource = tabla
            ' Renombrar columnas
            If DataGridView1.Columns.Count = 4 Then
                DataGridView1.Columns(0).HeaderText = "codigo_proveedor"
                DataGridView1.Columns(1).HeaderText = "nombre"
                DataGridView1.Columns(2).HeaderText = "ruc"
                DataGridView1.Columns(3).HeaderText = "direccion"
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