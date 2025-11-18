Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient

Public Class ChequeAnulado

    Private Sub ButtonCerrar_Click(sender As Object, e As EventArgs) Handles ButtonCerrar.Click
        Close()
    End Sub

    Private Sub ChequeAnulado_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarProveedores()
    End Sub

    Private Sub CargarProveedores()
        Try
            AbrirConexion()

            Dim consulta As New MySqlCommand("SELECT codigo_proveedor FROM proveedores", conexion)
            Dim lector As MySqlDataReader = consulta.ExecuteReader()

            Proveedores.Items.Clear()

            While lector.Read()
                Proveedores.Items.Add(lector("codigo_proveedor").ToString())
            End While

            lector.Close()

        Catch ex As Exception
            MsgBox("Error al cargar los proveedores: " & ex.Message)
        Finally
            CerrarConexion()
        End Try
    End Sub

    Private Sub Anular_Click(sender As Object, e As EventArgs) Handles Anular.Click

        ' Validar que se haya seleccionado un proveedor
        If String.IsNullOrWhiteSpace(Proveedores.Text) Then
            MessageBox.Show("Debe seleccionar un proveedor.")
            Exit Sub
        End If

        Dim fechaSeleccionada As String = Fecha_Cheque.Value.ToString("yyyy-MM-dd")

        Try
            AbrirConexion()

            ' Ahora con los nombres correctos de columnas y tabla
            Dim query As String =
                "UPDATE cheque 
                 SET estado_cheque = 'ANULADO'
                 WHERE n_proveedor = @proveedor
                 AND DATE(fecha_cheque) = @fecha"

            Dim cmd As New MySqlCommand(query, conexion)
            cmd.Parameters.AddWithValue("@proveedor", Proveedores.Text)
            cmd.Parameters.AddWithValue("@fecha", fechaSeleccionada)

            Dim filas As Integer = cmd.ExecuteNonQuery()

            If filas > 0 Then
                MessageBox.Show("Cheque anulado correctamente.")
            Else
                MessageBox.Show("No se encontró un cheque con ese proveedor y fecha.")
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)

        Finally
            CerrarConexion()
        End Try

    End Sub
End Class
