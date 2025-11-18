Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Public Class InicioSesion
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Obtener los valores de los TextBox
        Dim usuario As String = TextBox1.Text
        Dim contrasena As String = TextBox2.Text
        ' Hashear solo la contraseña usando SHA256
        Dim hashIngresada As String = ""
        Using sha256 As Security.Cryptography.SHA256 = Security.Cryptography.SHA256.Create()
            Dim bytes As Byte() = System.Text.Encoding.UTF8.GetBytes(contrasena)
            Dim hashBytes As Byte() = sha256.ComputeHash(bytes)
            hashIngresada = BitConverter.ToString(hashBytes).Replace("-", "")
        End Using
        Try
            AbrirConexion()
            'Validar que los campos no estén vacíos
            If String.IsNullOrWhiteSpace(usuario) OrElse String.IsNullOrWhiteSpace(contrasena) Then
                MsgBox("Por favor, complete todos los campos.")
                Return
            End If
            Dim consulta As New MySqlCommand("SELECT contrasena FROM usuario WHERE usuario = @usuario", conexion)
            consulta.Parameters.AddWithValue("@usuario", usuario)
            Dim resultado As Object = consulta.ExecuteScalar()
            If resultado IsNot Nothing Then
                Dim hashAlmacenada As String = resultado.ToString()
                'Comparar los hashes
                If String.Equals(hashIngresada, hashAlmacenada, StringComparison.OrdinalIgnoreCase) Then
                    ' Limpiar textbox
                    TextBox1.Clear()
                    TextBox2.Clear()
                    'Abrir el formulario principal
                    Interfaz.Show()
                    Me.Hide()
                Else
                    MsgBox("Usuario o contraseña incorrectos")
                End If
            Else
                MsgBox("Usuario o contraseña incorrectos")
            End If
        Catch ex As Exception
            MsgBox("Error al iniciar sesión: " & ex.Message)
        Finally
            CerrarConexion()
        End Try
    End Sub
    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox1.KeyPress
        If TextBox1.Text.Length >= 16 AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox2.KeyPress
        If TextBox2.Text.Length >= 20 AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub Salir_Click(sender As Object, e As EventArgs) Handles Salir.Click
        Close()
    End Sub
End Class